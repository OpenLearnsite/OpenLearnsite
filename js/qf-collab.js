/*!
 * qf-collab.js —— 数据收集网页「小组协作」注入层（ES5、无依赖）
 *
 * 仅在服务端注入 window.QF_COLLAB === true 时启动：
 *   · 自动识别页面上的原生 input / textarea / select / contenteditable 填空框；
 *   · 全组共用一份共享草稿（服务端 QfGroupDraft，WS 实时同步）；
 *   · 字段级暂时占用：聚焦某空时申请占用，失焦/断线/15 秒无续锁自动释放；
 *   · 实时同步字段值，提交状态与批阅只读广播；
 *   · 未分组学生回退个人模式；模板无需编写协作代码。
 */
(function (window, document) {
  "use strict";

  if (window.QF_COLLAB !== true) {
    return;
  }

  var QF_ID = parseInt(window.QF_ID, 10) || 0;
  var QF_API = window.QF_API || "/student/qfc.ashx";
  var GROUP = parseInt(window.QF_COLLAB_GROUP, 10) || 0;
  var ME = window.QF_ME || null;
  var meSnum = "";
  if (ME && ME.snum !== undefined && ME.snum !== null) {
    meSnum = String(ME.snum);
  }

  if (!QF_ID) {
    return;
  }

  // ---- 协作状态 ----
  var ws = null;
  var token = "";
  var joined = false;
  var connecting = false;
  var destroyed = false;
  var reconnectTimer = null;
  var readonly = false;
  var readonlyMsg = "";
  var submitted = false;
  var submittedBySnum = "";
  var submittedByName = "";
  var submittedAt = "";
  var members = [];

  // remoteFields：本地认知的最新值（含本地乐观编辑）；confirmedFields：服务端已确认值
  var remoteFields = {};
  var confirmedFields = {};
  var baseline = {};
  var locks = {};        // field -> {snum, sname}
  var owners = {};       // field -> {snum, sname} 动态添加字段的创建者
  var allowOtherEdit = false; // 是否允许他人修改/删除自己先添加的内容（由服务端 collabjoin state 下发）
  var lockAt = {};       // field -> timestamp(ms)
  var localLocks = {};   // field -> true（本人正在占用）
  var pendingTimers = {}; // field -> timeout id
  var pendingValues = {}; // field -> 待发送值
  var applyingRemote = false;

  // ---- 字段描述 ----
  var descriptors = {};  // field -> desc
  var allDescs = [];
  var fallbackCounter = 0;
  var initialKeys = {};   // 首次扫描时页面已有的字段（模板原有字段，不登记创建者）
  var initialScanDone = false;
  var claimedFields = {}; // 已发送过归属登记的动态字段

  // ---- 浮层 UI ----
  var card = null;
  var cardDot = null;
  var cardTitle = null;
  var cardMembers = null;
  var cardLocks = null;
  var cardStatus = null;
  var cardMsg = null;
  var msgTimer = null;
  var toastAt = 0;
  var reapplyTimers = [];
  var lastRenewAt = 0;
  var sweepTimer = null;
  var hookTimer = null;
  var scanTimer = null;
  var observer = null;
  var hasJoinedOnce = false;
  var seeded = false;

  function hasOwn(obj, key) {
    return Object.prototype.hasOwnProperty.call(obj, key);
  }

  function trimStr(s) {
    return String(s === null || s === undefined ? "" : s).replace(/^\s+|\s+$/g, "");
  }

  // ============================================================
  //  浮层 UI
  // ============================================================

  function ensureStyle() {
    if (document.getElementById("qf-collab-style")) {
      return;
    }
    var style = document.createElement("style");
    style.id = "qf-collab-style";
    style.type = "text/css";
    style.textContent =
      "#qf-collab-card{position:fixed;right:14px;bottom:14px;z-index:2147483000;max-width:252px;" +
      "padding:10px 12px;background:rgba(255,255,255,.96);border:1px solid #dbe4ee;border-radius:10px;" +
      "box-shadow:0 4px 16px rgba(15,23,42,.12);font:12px/1.55 -apple-system,'Microsoft YaHei',sans-serif;" +
      "color:#334155;text-align:left;pointer-events:none;user-select:none;}" +
      "#qf-collab-card .qfc-head{display:flex;align-items:center;font-weight:700;color:#0f172a;margin-bottom:4px;}" +
      "#qf-collab-card .qfc-dot{display:inline-block;width:8px;height:8px;border-radius:50%;margin-right:6px;" +
      "background:#94a3b8;flex:0 0 auto;}" +
      "#qf-collab-card .qfc-dot--on{background:#22c55e;}" +
      "#qf-collab-card .qfc-dot--off{background:#f59e0b;}" +
      "#qf-collab-card .qfc-dot--locked{background:#ef4444;}" +
      "#qf-collab-card .qfc-line{overflow-wrap:break-word;word-break:break-all;}" +
      "#qf-collab-card .qfc-members{color:#475569;}" +
      "#qf-collab-card .qfc-status{color:#0f766e;}" +
      "#qf-collab-card .qfc-locks{color:#b45309;}" +
      "#qf-collab-card .qfc-msg{color:#dc2626;display:none;}" +
      "#qf-collab-card .qfc-msg.qfc-show{display:block;}" +
      ".qf-collab-locked{background-color:#f1f5f9 !important;cursor:not-allowed !important;}" +
      "@media print{#qf-collab-card{display:none !important;}}";
    (document.head || document.documentElement).appendChild(style);
  }

  function ensureCard() {
    if (card) {
      return;
    }
    var el = document.createElement("div");
    el.id = "qf-collab-card";
    el.setAttribute("data-qf-ignore", "1");

    var head = document.createElement("div");
    head.className = "qfc-head";
    cardDot = document.createElement("span");
    cardDot.className = "qfc-dot";
    cardTitle = document.createElement("span");
    cardTitle.className = "qfc-title";
    cardTitle.textContent = "小组协作 · 第" + GROUP + "组";
    head.appendChild(cardDot);
    head.appendChild(cardTitle);

    cardMembers = document.createElement("div");
    cardMembers.className = "qfc-line qfc-members";
    cardLocks = document.createElement("div");
    cardLocks.className = "qfc-line qfc-locks";
    cardLocks.style.display = "none";
    cardStatus = document.createElement("div");
    cardStatus.className = "qfc-line qfc-status";
    cardMsg = document.createElement("div");
    cardMsg.className = "qfc-line qfc-msg";

    el.appendChild(head);
    el.appendChild(cardMembers);
    el.appendChild(cardLocks);
    el.appendChild(cardStatus);
    el.appendChild(cardMsg);
    if (window.QF_GRADED === true) {
      el.style.bottom = "52px";
    }
    document.body.appendChild(el);
    card = el;
  }

  function showFallbackCard(text) {
    try {
      ensureStyle();
      ensureCard();
      cardMembers.textContent = "";
      cardLocks.style.display = "none";
      cardStatus.textContent = text;
      cardDot.className = "qfc-dot qfc-dot--off";
      cardTitle.textContent = "数据收集";
    } catch (e) {
    }
  }

  function showToast(text) {
    if (!text || !cardMsg) {
      return;
    }
    var now = new Date().getTime();
    if (now - toastAt < 800) {
      return;
    }
    toastAt = now;
    cardMsg.textContent = text;
    cardMsg.className = "qfc-line qfc-msg qfc-show";
    if (msgTimer) {
      clearTimeout(msgTimer);
    }
    msgTimer = setTimeout(function () {
      msgTimer = null;
      if (cardMsg) {
        cardMsg.className = "qfc-line qfc-msg";
        cardMsg.textContent = "";
      }
    }, 3200);
  }

  function renderCard() {
    if (!card) {
      return;
    }
    // 在线成员
    var names = [];
    for (var i = 0; i < members.length; i++) {
      var m = members[i];
      if (!m || !m.snum) {
        continue;
      }
      var nm = m.sname || m.snum;
      if (meSnum && String(m.snum) === meSnum) {
        nm += "（我）";
      }
      names.push(nm);
    }
    cardMembers.textContent = names.length ? "在线：" + names.join("、") : "在线：暂无";

    // 他人占用的字段
    var lockTexts = [];
    for (var field in locks) {
      if (!hasOwn(locks, field)) {
        continue;
      }
      var o = locks[field];
      if (!o) {
        continue;
      }
      if (meSnum && String(o.snum) === meSnum) {
        continue;
      }
      lockTexts.push((o.sname || "同学") + " 正在填写：" + labelFor(field));
    }
    if (lockTexts.length) {
      cardLocks.textContent = lockTexts.join("；");
      cardLocks.style.display = "";
    } else {
      cardLocks.textContent = "";
      cardLocks.style.display = "none";
    }

    // 状态与圆点
    var st = "";
    var dot = "qfc-dot";
    if (readonly) {
      st = readonlyMsg || "已锁定，无法编辑";
      dot += " qfc-dot--locked";
    } else if (ws && ws.readyState === 1 && joined) {
      dot += " qfc-dot--on";
      if (submitted) {
        st = "全组已提交";
        if (submittedByName) {
          st += "（" + submittedByName + (submittedAt ? " " + submittedAt : "") + "）";
        }
        st += "，可继续修改";
      } else {
        st = "协作编辑中";
      }
    } else if (connecting) {
      st = "正在连接协作服务…";
      dot += " qfc-dot--off";
    } else {
      st = "已断开，正在重连…";
      dot += " qfc-dot--off";
    }
    cardStatus.textContent = st;
    cardDot.className = dot;
  }

  // ============================================================
  //  字段发现与读写
  // ============================================================

  function textOf(el) {
    if (!el) {
      return "";
    }
    var t = typeof el.innerText === "string" ? el.innerText : (el.textContent || "");
    return String(t).replace(/\u00a0/g, " ");
  }

  function isExcludedInput(el) {
    var t = (el.getAttribute("type") || "").toLowerCase();
    return t === "hidden" || t === "submit" || t === "button" || t === "reset" ||
      t === "image" || t === "file" || t === "password";
  }

  function hasContentEditableAncestor(el) {
    var p = el.parentElement;
    while (p) {
      var attr = p.getAttribute ? p.getAttribute("contenteditable") : null;
      if (attr !== null && attr !== undefined && String(attr).toLowerCase() !== "false") {
        return true;
      }
      p = p.parentElement;
    }
    return false;
  }

  function kindOf(el) {
    if (el.__qfBlockedBy === true && el.__qfKind) {
      return el.__qfKind;
    }
    var tag = el.tagName ? el.tagName.toLowerCase() : "";
    if (tag === "input") {
      if (isExcludedInput(el)) {
        return null;
      }
      var t = (el.getAttribute("type") || "text").toLowerCase();
      if (t === "radio") {
        return "radio";
      }
      if (t === "checkbox") {
        return "checkbox";
      }
      return "text";
    }
    if (tag === "textarea") {
      return "textarea";
    }
    if (tag === "select") {
      return "select";
    }
    if (el.getAttribute && el.getAttribute("contenteditable") !== null) {
      var ce = String(el.getAttribute("contenteditable") || "").toLowerCase();
      if (ce === "false") {
        return null;
      }
      if (hasContentEditableAncestor(el)) {
        return null;
      }
      return "ce";
    }
    return null;
  }

  function keyOf(el, kind) {
    if (el.__qfKey) {
      return el.__qfKey;
    }
    var base = el.getAttribute("data-qf-field") || el.getAttribute("name") || el.getAttribute("id") || "";
    if (!base) {
      fallbackCounter++;
      base = "f_" + kind + "_" + fallbackCounter;
    }
    var key = base;
    if (kind === "checkbox") {
      var val = el.getAttribute("value");
      if (val === null || val === "") {
        val = "on";
      }
      key = base + "::" + val;
    }
    el.__qfKey = key;
    return key;
  }

  function isInsideCard(el) {
    var p = el;
    while (p) {
      if (p.id === "qf-collab-card") {
        return true;
      }
      p = p.parentElement;
    }
    return false;
  }

  function scanFields() {
    descriptors = {};
    allDescs = [];
    if (!document.body) {
      return;
    }
    var nodes = document.querySelectorAll("input,textarea,select,[contenteditable]");
    for (var i = 0; i < nodes.length; i++) {
      var el = nodes[i];
      if (isInsideCard(el)) {
        continue;
      }
      if (el.getAttribute && el.getAttribute("data-qf-ignore") !== null) {
        continue;
      }
      var kind = kindOf(el);
      if (!kind) {
        continue;
      }
      var key = keyOf(el, kind);
      el.__qfKind = kind;
      var desc = descriptors[key];
      if (!desc) {
        desc = { key: key, kind: kind, els: [], label: "" };
        descriptors[key] = desc;
        allDescs.push(desc);
      }
      if (desc.els.indexOf(el) < 0) {
        desc.els.push(el);
      }
      if (!hasOwn(baseline, key)) {
        try {
          baseline[key] = getValue(desc);
        } catch (e) {
          baseline[key] = "";
        }
      }
    }
    claimNewFields();
  }

  // 页面动态新增的字段：首次发现时向服务端登记为“本人先添加”，供「允许他人编辑」开关控制归属
  function claimNewFields() {
    if (!initialScanDone || !joined || readonly || applyingRemote) {
      return;
    }
    for (var i = 0; i < allDescs.length; i++) {
      var field = allDescs[i].key;
      if (hasOwn(initialKeys, field) || claimedFields[field]) {
        continue;
      }
      if (hasOwn(owners, field)) {
        claimedFields[field] = true;
        continue;
      }
      claimedFields[field] = true;
      sendWs({ scope: "qf", action: "qf_claim", field: field });
    }
  }

  function getValue(desc) {
    if (!desc || !desc.els || !desc.els.length) {
      return "";
    }
    if (desc.kind === "radio") {
      for (var i = 0; i < desc.els.length; i++) {
        if (desc.els[i].checked) {
          return String(desc.els[i].value === undefined ? "on" : desc.els[i].value);
        }
      }
      return "";
    }
    if (desc.kind === "checkbox") {
      return desc.els[0].checked ? "1" : "";
    }
    if (desc.kind === "ce") {
      return textOf(desc.els[0]);
    }
    if (desc.kind === "select") {
      var sel = desc.els[0];
      if (sel.multiple) {
        var vals = [];
        for (var s = 0; s < sel.options.length; s++) {
          if (sel.options[s].selected) {
            vals.push(sel.options[s].value);
          }
        }
        return vals.join(",");
      }
      return String(sel.value === undefined ? "" : sel.value);
    }
    var el = desc.els[0];
    return String(el.value === undefined || el.value === null ? "" : el.value);
  }

  function dispatchEventOn(el, type) {
    if (!el) {
      return;
    }
    try {
      var ev;
      if (window.Event) {
        ev = new window.Event(type, { bubbles: true, cancelable: true });
      } else {
        ev = document.createEvent("Event");
        ev.initEvent(type, true, true);
      }
      el.dispatchEvent(ev);
    } catch (e) {
    }
  }

  function setValue(desc, value) {
    if (!desc || !desc.els || !desc.els.length) {
      return;
    }
    var v = value === null || value === undefined ? "" : String(value);
    if (desc.kind === "radio") {
      var checkedOne = null;
      for (var i = 0; i < desc.els.length; i++) {
        var r = desc.els[i];
        var rv = String(r.value === undefined ? "on" : r.value);
        var should = (rv === v && v !== "");
        if (r.checked !== should) {
          r.checked = should;
          if (should) {
            checkedOne = r;
          }
        } else if (should) {
          checkedOne = r;
        }
      }
      if (checkedOne) {
        dispatchEventOn(checkedOne, "input");
        dispatchEventOn(checkedOne, "change");
      }
      return;
    }
    if (desc.kind === "checkbox") {
      var cb = desc.els[0];
      var want = (v === "1" || v === "true");
      if (cb.checked !== want) {
        cb.checked = want;
        dispatchEventOn(cb, "input");
        dispatchEventOn(cb, "change");
      }
      return;
    }
    if (desc.kind === "ce") {
      var ce = desc.els[0];
      if (textOf(ce) !== v) {
        try {
          ce.innerText = v;
        } catch (e) {
          ce.textContent = v;
        }
        dispatchEventOn(ce, "input");
      }
      return;
    }
    if (desc.kind === "select") {
      var sel = desc.els[0];
      if (sel.multiple) {
        var wanted = v === "" ? [] : v.split(",");
        var changed = false;
        for (var s = 0; s < sel.options.length; s++) {
          var opt = sel.options[s];
          var on = wanted.indexOf(opt.value) >= 0;
          if (opt.selected !== on) {
            opt.selected = on;
            changed = true;
          }
        }
        if (changed) {
          dispatchEventOn(sel, "input");
          dispatchEventOn(sel, "change");
        }
        return;
      }
      if (String(sel.value) !== v) {
        sel.value = v;
        dispatchEventOn(sel, "input");
        dispatchEventOn(sel, "change");
      }
      return;
    }
    // text / textarea
    var el = desc.els[0];
    if (String(el.value === undefined || el.value === null ? "" : el.value) !== v) {
      el.value = v;
      dispatchEventOn(el, "input");
      if (document.activeElement !== el) {
        dispatchEventOn(el, "change");
      }
    }
  }

  function isActiveInDesc(desc) {
    if (!desc || !desc.els) {
      return false;
    }
    var active = document.activeElement;
    if (!active) {
      return false;
    }
    for (var i = 0; i < desc.els.length; i++) {
      var el = desc.els[i];
      if (el === active) {
        return true;
      }
      if (desc.kind === "ce" && el.contains && el.contains(active)) {
        return true;
      }
    }
    return false;
  }

  function isLocalEditing(field) {
    if (localLocks[field]) {
      return true;
    }
    if (pendingTimers[field]) {
      return true;
    }
    var desc = descriptors[field];
    return desc ? isActiveInDesc(desc) : false;
  }

  function applyRemoteField(field, value) {
    var desc = descriptors[field];
    if (!desc) {
      return;
    }
    if (isLocalEditing(field)) {
      return;
    }
    var v = value === null || value === undefined ? "" : String(value);
    applyingRemote = true;
    try {
      setValue(desc, v);
      baseline[field] = v;
    } finally {
      applyingRemote = false;
    }
  }

  function reapplyKnown(skipFocused) {
    if (!document.body) {
      return;
    }
    for (var field in remoteFields) {
      if (!hasOwn(remoteFields, field)) {
        continue;
      }
      if (pendingTimers[field] || localLocks[field]) {
        continue;
      }
      if (skipFocused && isLocalEditing(field)) {
        continue;
      }
      var desc = descriptors[field];
      if (!desc) {
        continue;
      }
      var want = remoteFields[field] === null || remoteFields[field] === undefined ? "" : String(remoteFields[field]);
      var cur = getValue(desc);
      if (cur !== want) {
        applyRemoteField(field, want);
      }
    }
  }

  // ---- 标签文本（提示“某某正在填写”用） ----
  var labelCache = {};
  function labelFor(field) {
    if (labelCache[field]) {
      return labelCache[field];
    }
    var desc = descriptors[field];
    var label = "";
    if (desc && desc.els && desc.els.length) {
      var el = desc.els[0];
      label = el.getAttribute("data-qf-label") || "";
      if (!label && el.id) {
        try {
          var escId = (window.CSS && window.CSS.escape) ? window.CSS.escape(el.id) : el.id.replace(/["\\]/g, "\\$&");
          var lab = document.querySelector('label[for="' + escId + '"]');
          if (lab) {
            label = textOf(lab);
          }
        } catch (e) {
        }
      }
      if (!label && el.closest) {
        var wrap = el.closest("label");
        if (wrap) {
          label = textOf(wrap);
        }
      }
      if (!label) {
        var prev = el.previousElementSibling;
        if (prev && /^(label|span|div|p|td|th|b|strong)$/i.test(prev.tagName || "")) {
          var t = trimStr(textOf(prev));
          if (t && t.length <= 24) {
            label = t;
          }
        }
      }
      if (!label) {
        var parent = el.parentElement;
        if (parent) {
          var first = parent.firstElementChild;
          if (first && first !== el && /^(label|span|b|strong|p|div)$/i.test(first.tagName || "")) {
            var t2 = trimStr(textOf(first));
            if (t2 && t2.length <= 24 && !first.querySelector("input,textarea,select")) {
              label = t2;
            }
          }
        }
      }
      if (!label) {
        var ph = el.getAttribute("placeholder") || "";
        if (ph) {
          label = ph;
        }
      }
    }
    label = trimStr(label || field).replace(/\s+/g, " ");
    if (label.length > 12) {
      label = label.substring(0, 12) + "…";
    }
    labelCache[field] = label;
    return label;
  }

  // ============================================================
  //  占用锁：控件只读/禁用视觉
  // ============================================================

  function isLockedByOther(field) {
    var o = locks[field];
    if (!o || !o.snum) {
      return false;
    }
    return !(meSnum && String(o.snum) === meSnum);
  }

  function ownerOf(field) {
    return owners[field] || null;
  }

  // 自己先添加的内容：未开启「允许他人编辑」时，其他组员不能修改或删除
  function isOwnedByOther(field) {
    if (allowOtherEdit) {
      return false;
    }
    var o = owners[field];
    if (!o || !o.snum) {
      return false;
    }
    return !(meSnum && String(o.snum) === meSnum);
  }

  function ownerBlockTip(field) {
    var o = owners[field];
    return (o && o.sname ? o.sname : "其他同学") + " 添加的内容，不允许修改或删除";
  }

  function setControlBlocked(el, kind, blocked, owner, customTip) {
    if (!el) {
      return;
    }
    if (blocked) {
      if (el.__qfBlockedBy !== true) {
        el.__qfBlockedBy = true;
        el.__qfKind = kind;
        el.__qfOrigReadOnly = !!el.readOnly;
        el.__qfOrigPE = el.style && el.style.pointerEvents ? el.style.pointerEvents : "";
        el.__qfOrigTitle = el.title || "";
        el.__qfOrigCE = el.getAttribute ? el.getAttribute("contenteditable") : null;
      }
      if (kind === "text" || kind === "textarea") {
        if (!el.readOnly) {
          el.readOnly = true;
        }
      } else if (kind === "ce") {
        if (el.getAttribute("contenteditable") !== "false") {
          el.setAttribute("contenteditable", "false");
        }
        if (el.style && !el.style.pointerEvents) {
          el.style.pointerEvents = "none";
        }
      } else {
        if (el.style) {
          el.style.pointerEvents = "none";
        }
      }
      try {
        if (el.classList) {
          el.classList.add("qf-collab-locked");
        }
      } catch (e) {
      }
      var tip = customTip ? customTip : (owner ? ((owner.sname || "同学") + "正在填写") : (readonly ? (readonlyMsg || "当前已锁定") : ""));
      if (tip) {
        el.title = tip;
      }
    } else {
      if (el.__qfBlockedBy === true) {
        if (kind === "text" || kind === "textarea") {
          el.readOnly = !!el.__qfOrigReadOnly;
        } else if (kind === "ce") {
          if (el.__qfOrigCE === null || el.__qfOrigCE === undefined) {
            el.removeAttribute("contenteditable");
          } else {
            el.setAttribute("contenteditable", el.__qfOrigCE);
          }
        }
        if (el.style) {
          el.style.pointerEvents = el.__qfOrigPE || "";
        }
        el.title = el.__qfOrigTitle || "";
        try {
          delete el.__qfBlockedBy;
          delete el.__qfOrigReadOnly;
          delete el.__qfOrigPE;
          delete el.__qfOrigTitle;
          delete el.__qfOrigCE;
        } catch (e) {
        }
      }
      try {
        if (el.classList) {
          el.classList.remove("qf-collab-locked");
        }
      } catch (e2) {
      }
    }
  }

  function applyLockUI() {
    for (var i = 0; i < allDescs.length; i++) {
      var desc = allDescs[i];
      var field = desc.key;
      var owner = locks[field] || null;
      var other = isLockedByOther(field);
      var ownedByOther = isOwnedByOther(field);
      var blocked = readonly || other || ownedByOther;
      var customTip = ownedByOther ? ownerBlockTip(field) : "";
      for (var j = 0; j < desc.els.length; j++) {
        setControlBlocked(desc.els[j], desc.kind, blocked, other ? owner : null, customTip);
      }
    }
  }

  function setReadonly(flag, message) {
    readonly = !!flag;
    readonlyMsg = message || "";
    if (readonly) {
      // 锁定后放弃未发出的本地编辑与占用
      for (var t in pendingTimers) {
        if (hasOwn(pendingTimers, t)) {
          clearTimeout(pendingTimers[t]);
        }
      }
      pendingTimers = {};
      pendingValues = {};
      localLocks = {};
      locks = {};
      lockAt = {};
    }
    try {
      if (window.QF) {
        window.QF.graded = readonly;
        if (readonly && readonlyMsg) {
          window.QF.gradedMsg = readonlyMsg;
        }
      }
    } catch (e) {
    }
    labelCache = {};
    applyLockUI();
    renderCard();
  }

  // ============================================================
  //  WebSocket 发送与恢复
  // ============================================================

  function sendWs(payload) {
    if (!ws || ws.readyState !== 1 || !joined) {
      return false;
    }
    try {
      ws.send(JSON.stringify(payload));
      return true;
    } catch (e) {
      return false;
    }
  }

  function sendLock(field) {
    sendWs({ scope: "qf", action: "qf_lock", field: field });
  }

  function sendUnlock(field) {
    sendWs({ scope: "qf", action: "qf_unlock", field: field });
  }

  function scheduleEdit(field, value) {
    remoteFields[field] = value;
    pendingValues[field] = value;
    if (pendingTimers[field]) {
      clearTimeout(pendingTimers[field]);
    }
    pendingTimers[field] = setTimeout(function () {
      delete pendingTimers[field];
      flushField(field);
    }, 80);
  }

  function flushField(field) {
    if (pendingTimers[field]) {
      clearTimeout(pendingTimers[field]);
      delete pendingTimers[field];
    }
    if (!hasOwn(pendingValues, field)) {
      return;
    }
    var val = pendingValues[field];
    if (sendWs({ scope: "qf", action: "qf_edit", field: field, value: val })) {
      delete pendingValues[field];
      confirmedFields[field] = val;
    }
  }

  function sendEditNow(field, value) {
    remoteFields[field] = value;
    pendingValues[field] = value;
    flushField(field);
  }

  function flushAllPending() {
    for (var field in pendingValues) {
      if (hasOwn(pendingValues, field)) {
        flushField(field);
      }
    }
  }

  function flushPendingAfterJoin() {
    if (!ws || ws.readyState !== 1) {
      return;
    }
    for (var field in pendingValues) {
      if (!hasOwn(pendingValues, field)) {
        continue;
      }
      var val = pendingValues[field];
      if (sendWs({ scope: "qf", action: "qf_edit", field: field, value: val })) {
        delete pendingValues[field];
        confirmedFields[field] = val;
      }
    }
  }

  // ============================================================
  //  服务端消息处理
  // ============================================================

  function handleMessage(raw) {
    var msg;
    try {
      msg = JSON.parse(raw);
    } catch (e) {
      return;
    }
    if (!msg || msg.scope !== "qf") {
      return;
    }
    var action = msg.action || "";
    if (action === "qf_state") {
      joined = true;
      applyState(msg, null);
      flushPendingAfterJoin();
      if (!hasJoinedOnce) {
        hasJoinedOnce = true;
        // 首次加入后，把模板自行恢复（本机草稿/默认值）但共享草稿里还没有的空登记为共享草稿
        setTimeout(seedMissingFields, 900);
      }
      setTimeout(claimNewFields, 200);
    } else if (action === "qf_members") {
      members = msg.members || [];
      renderCard();
    } else if (action === "qf_lock_state") {
      handleLockState(msg);
    } else if (action === "qf_lock_denied") {
      handleLockDenied(msg);
    } else if (action === "qf_owner") {
      handleOwnerState(msg);
    } else if (action === "qf_owner_denied") {
      handleOwnerDenied(msg);
    } else if (action === "qf_change") {
      handleChange(msg);
    } else if (action === "qf_submitted") {
      submitted = true;
      submittedBySnum = msg.snum || "";
      submittedByName = msg.sname || "";
      submittedAt = msg.time || "";
      renderCard();
    } else if (action === "qf_readonly") {
      setReadonly(!!msg.readonly, msg.msg || "");
    } else if (action === "qf_error") {
      handleError(msg);
    }
  }

  function applyState(msg, draftData) {
    var incoming = msg.fields && typeof msg.fields === "object" ? msg.fields : {};
    var newRemote = {};
    var newConfirmed = {};
    var k;
    for (k in incoming) {
      if (!hasOwn(incoming, k)) {
        continue;
      }
      var v = incoming[k] === null || incoming[k] === undefined ? "" : String(incoming[k]);
      newRemote[k] = v;
      newConfirmed[k] = v;
    }
    // 断线期间尚未发出的本地编辑优先保留，待 joined 后补发
    for (k in pendingValues) {
      if (hasOwn(pendingValues, k)) {
        newRemote[k] = pendingValues[k];
        newConfirmed[k] = pendingValues[k];
      }
    }
    remoteFields = newRemote;
    confirmedFields = newConfirmed;

    locks = {};
    lockAt = {};
    var incomingLocks = msg.locks && typeof msg.locks === "object" ? msg.locks : {};
    for (k in incomingLocks) {
      if (!hasOwn(incomingLocks, k)) {
        continue;
      }
      var owner = incomingLocks[k];
      if (!owner || !owner.snum) {
        continue;
      }
      locks[k] = { snum: String(owner.snum), sname: owner.sname || "" };
      lockAt[k] = new Date().getTime();
      if (!(meSnum && String(owner.snum) === meSnum)) {
        delete localLocks[k];
      }
    }

    // 「允许他人编辑」开关与动态添加字段归属
    allowOtherEdit = (msg.allowEdit === true);
    owners = {};
    var incomingOwners = msg.owners && typeof msg.owners === "object" ? msg.owners : {};
    for (k in incomingOwners) {
      if (!hasOwn(incomingOwners, k)) {
        continue;
      }
      var fieldOwner = incomingOwners[k];
      if (!fieldOwner || !fieldOwner.snum) {
        continue;
      }
      owners[k] = { snum: String(fieldOwner.snum), sname: fieldOwner.sname || "" };
    }
    labelCache = {};

    members = msg.members || [];
    submitted = !!msg.submitted;
    submittedBySnum = msg.submittedBySnum || "";
    submittedByName = msg.submittedByName || "";
    submittedAt = msg.submittedAt || "";

    setReadonly(!!msg.readonly, msg.readonlyMsg || "");

    applyingRemote = true;
    try {
      for (k in remoteFields) {
        if (!hasOwn(remoteFields, k)) {
          continue;
        }
        if (localLocks[k] || pendingTimers[k]) {
          continue;
        }
        var desc = descriptors[k];
        if (!desc) {
          continue;
        }
        setValue(desc, remoteFields[k]);
        baseline[k] = remoteFields[k];
      }
      // 兼容历史提交：共享提交数据里的扁平字段未被实时快照覆盖时也回填
      if (draftData && typeof draftData === "object") {
        for (k in draftData) {
          if (!hasOwn(draftData, k)) {
            continue;
          }
          if (hasOwn(remoteFields, k)) {
            continue;
          }
          var dv = draftData[k];
          if (dv === null || typeof dv === "object" || typeof dv === "undefined") {
            continue;
          }
          if (localLocks[k]) {
            continue;
          }
          var ddesc = descriptors[k];
          if (!ddesc) {
            continue;
          }
          var sv = String(dv);
          remoteFields[k] = sv;
          confirmedFields[k] = sv;
          setValue(ddesc, sv);
          baseline[k] = sv;
        }
      }
    } finally {
      applyingRemote = false;
    }

    applyLockUI();
    scheduleReapply();
    renderCard();
  }

  function scheduleReapply() {
    for (var i = 0; i < reapplyTimers.length; i++) {
      clearTimeout(reapplyTimers[i]);
    }
    reapplyTimers = [];
    var delays = [250, 900, 2000];
    for (var j = 0; j < delays.length; j++) {
      (function (ms) {
        reapplyTimers.push(setTimeout(function () {
          if (destroyed) {
            return;
          }
          reapplyKnown(true);
        }, ms));
      })(delays[j]);
    }
  }

  function handleLockState(msg) {
    var field = msg.field || "";
    if (!field) {
      return;
    }
    var owner = msg.owner;
    if (!owner || !owner.snum) {
      delete locks[field];
      delete lockAt[field];
    } else {
      locks[field] = { snum: String(owner.snum), sname: owner.sname || "" };
      lockAt[field] = new Date().getTime();
      if (!(meSnum && String(owner.snum) === meSnum)) {
        delete localLocks[field];
        labelCache[field] = "";
        var desc = descriptors[field];
        if (desc && isActiveInDesc(desc)) {
          // 本页焦点仍在被他人占用的空上：回退到服务端已确认值并移走焦点
          revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
        }
      }
    }
    applyLockUI();
    renderCard();
  }

  function handleLockDenied(msg) {
    var field = msg.field || "";
    if (!field) {
      return;
    }
    delete localLocks[field];
    if (pendingTimers[field]) {
      clearTimeout(pendingTimers[field]);
      delete pendingTimers[field];
    }
    delete pendingValues[field];
    var owner = msg.owner || { snum: "", sname: "" };
    if (owner && owner.snum) {
      locks[field] = { snum: String(owner.snum), sname: owner.sname || "" };
      lockAt[field] = new Date().getTime();
    }
    // 服务端随拒绝消息带回字段当前值，用于准确回退本页刚输入的未生效内容
    var authoritative = (typeof msg.value !== "undefined" && msg.value !== null) ? String(msg.value)
      : (confirmedFields[field] === undefined ? "" : confirmedFields[field]);
    confirmedFields[field] = authoritative;
    remoteFields[field] = authoritative;
    revertField(field, authoritative);
    var desc = descriptors[field];
    if (desc) {
      for (var i = 0; i < desc.els.length; i++) {
        try {
          if (desc.els[i].blur) {
            desc.els[i].blur();
          }
        } catch (e) {
        }
      }
    }
    applyLockUI();
    showToast((owner.sname || "其他同学") + "正在填写「" + labelFor(field) + "」，请稍后再试");
    renderCard();
  }

  function handleOwnerState(msg) {
    var field = msg.field || "";
    if (!field) {
      return;
    }
    var owner = msg.owner;
    if (!owner || !owner.snum) {
      delete owners[field];
    } else {
      owners[field] = { snum: String(owner.snum), sname: owner.sname || "" };
    }
    labelCache[field] = "";
    // 自己刚登记创建者时，可能存在本地正在编辑的值
    if (isOwnedByOther(field)) {
      var desc = descriptors[field];
      if (desc) {
        for (var i = 0; i < desc.els.length; i++) {
          try { if (desc.els[i].blur) desc.els[i].blur(); } catch (e) { }
        }
      }
    }
    applyLockUI();
    renderCard();
  }

  function handleOwnerDenied(msg) {
    var field = msg.field || "";
    if (!field) {
      return;
    }
    var owner = msg.owner || { snum: "", sname: "" };
    if (owner && owner.snum) {
      owners[field] = { snum: String(owner.snum), sname: owner.sname || "" };
    }
    delete localLocks[field];
    if (pendingTimers[field]) {
      clearTimeout(pendingTimers[field]);
      delete pendingTimers[field];
    }
    delete pendingValues[field];
    var authoritative = (typeof msg.value !== "undefined" && msg.value !== null) ? String(msg.value)
      : (confirmedFields[field] === undefined ? "" : confirmedFields[field]);
    confirmedFields[field] = authoritative;
    remoteFields[field] = authoritative;
    revertField(field, authoritative);
    var desc = descriptors[field];
    if (desc) {
      for (var i = 0; i < desc.els.length; i++) {
        try { if (desc.els[i].blur) desc.els[i].blur(); } catch (e) { }
      }
    }
    applyLockUI();
    showToast(ownerBlockTip(field));
    renderCard();
  }

  function revertField(field, value) {
    var desc = descriptors[field];
    if (!desc) {
      return;
    }
    applyingRemote = true;
    try {
      setValue(desc, value === null || value === undefined ? "" : String(value));
      baseline[field] = value === null || value === undefined ? "" : String(value);
    } finally {
      applyingRemote = false;
    }
  }

  function handleChange(msg) {
    var field = msg.field || "";
    if (!field) {
      return;
    }
    var value = msg.value === null || msg.value === undefined ? "" : String(msg.value);
    confirmedFields[field] = value;
    // 本地正在编辑（持有占用/焦点）时不直接打断；其余实时回填
    if (!isLocalEditing(field)) {
      remoteFields[field] = value;
      applyRemoteField(field, value);
    } else if (!localLocks[field]) {
      remoteFields[field] = value;
      applyRemoteField(field, value);
    }
    if (!descriptors[field]) {
      remoteFields[field] = value;
    }
  }

  function handleError(msg) {
    var code = msg.code || "";
    if (code === "session_expired" || code === "not_joined" || code === "no_room") {
      closeSocket();
      scheduleReconnect(400);
      return;
    }
    showToast(msg.msg || "协作异常，请稍后重试");
  }

  // ============================================================
  //  本地 DOM 事件
  // ============================================================

  function resolveTarget(target) {
    var el = target;
    while (el && el !== document) {
      if (el.nodeType === 1 && el.__qfKey && descriptors[el.__qfKey]) {
        return { el: el, field: el.__qfKey, desc: descriptors[el.__qfKey] };
      }
      el = el.parentNode;
    }
    return null;
  }

  // 查找点击删除/移除按钮后是否会删除他人先添加的字段（向上找到最近的包含字段的容器）
  function findOwnedDeleteBlock(target) {
    if (allowOtherEdit || !target || target.nodeType !== 1 || isInsideCard(target)) {
      return null;
    }
    var clickEl = target;
    if (clickEl.closest) {
      clickEl = clickEl.closest('button,a,[role="button"],input[type="button"],input[type="submit"],input[type="reset"],[onclick]') || target;
    }
    var meta = " " + (clickEl.textContent || "") + " " + (clickEl.value || "") + " " +
      (clickEl.className || "") + " " + (clickEl.id || "") + " " +
      (clickEl.getAttribute ? (clickEl.getAttribute("title") || "") : "") + " " +
      (clickEl.getAttribute ? (clickEl.getAttribute("aria-label") || "") : "") + " " +
      (clickEl.getAttribute ? (clickEl.getAttribute("data-action") || "") : "") + " " +
      (clickEl.getAttribute ? (clickEl.getAttribute("onclick") || "") : "") + " ";
    if (!/(删除|移除|清除|清空|删|delete|remove|clear|reset|trash|\bdel\b|✕|✖|×|❌|🗑)/i.test(meta)) {
      return null;
    }
    var p = clickEl.parentElement;
    while (p && p !== document.body && p !== document.documentElement) {
      var fields = p.querySelectorAll ? p.querySelectorAll("input,textarea,select,[contenteditable]") : [];
      if (fields.length > 0) {
        for (var i = 0; i < fields.length; i++) {
          var k = fields[i].__qfKey;
          if (k && isOwnedByOther(k)) {
            return { owner: owners[k], field: k };
          }
        }
        return null;
      }
      p = p.parentElement;
    }
    return null;
  }

  function blockIfLocked(e) {
    if (!e.isTrusted || applyingRemote) {
      return;
    }
    if ((e.type === "click" || e.type === "mousedown") && !allowOtherEdit) {
      var delBlock = findOwnedDeleteBlock(e.target);
      if (delBlock) {
        e.preventDefault();
        if (e.stopImmediatePropagation) {
          e.stopImmediatePropagation();
        } else {
          e.stopPropagation();
        }
        showToast((delBlock.owner && delBlock.owner.sname ? delBlock.owner.sname : "其他同学") + " 添加的内容，不允许修改或删除");
        return;
      }
    }
    var info = resolveTarget(e.target);
    if (!info) {
      return;
    }
    var field = info.field;
    if (readonly) {
      e.preventDefault();
      if (e.stopImmediatePropagation) {
        e.stopImmediatePropagation();
      } else {
        e.stopPropagation();
      }
      if (info.el && info.el.blur && info.desc.kind !== "ce") {
        try {
          info.el.blur();
        } catch (err) {
        }
      }
      showToast(readonlyMsg || "当前已锁定，无法编辑");
      return;
    }
    if (isOwnedByOther(field)) {
      e.preventDefault();
      if (e.stopImmediatePropagation) {
        e.stopImmediatePropagation();
      } else {
        e.stopPropagation();
      }
      if (e.type === "input" || e.type === "change") {
        revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      }
      if (info.el && info.el.blur && info.desc.kind !== "ce") {
        try {
          info.el.blur();
        } catch (errOwner) {
        }
      }
      showToast(ownerBlockTip(field));
      return;
    }
    if (isLockedByOther(field)) {
      e.preventDefault();
      if (e.stopImmediatePropagation) {
        e.stopImmediatePropagation();
      } else {
        e.stopPropagation();
      }
      if (e.type === "input" || e.type === "change") {
        revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      }
      if (info.el && info.el.blur && info.desc.kind !== "ce") {
        try {
          info.el.blur();
        } catch (err2) {
        }
      }
      showToast((locks[field].sname || "其他同学") + "正在填写「" + labelFor(field) + "」");
      return;
    }
  }

  function onFocusIn(e) {
    if (!e.isTrusted || applyingRemote || readonly) {
      return;
    }
    var info = resolveTarget(e.target);
    if (!info) {
      return;
    }
    var field = info.field;
    if (isOwnedByOther(field)) {
      try {
        info.el.blur();
      } catch (errOwner) {
      }
      showToast(ownerBlockTip(field));
      return;
    }
    if (isLockedByOther(field)) {
      try {
        info.el.blur();
      } catch (err) {
      }
      showToast((locks[field].sname || "其他同学") + "正在填写「" + labelFor(field) + "」");
      return;
    }
    var kind = info.desc.kind;
    if (kind === "text" || kind === "textarea" || kind === "select" || kind === "ce") {
      if (!localLocks[field]) {
        localLocks[field] = true;
        sendLock(field);
        lastRenewAt = new Date().getTime();
      }
    }
  }

  function onFocusOut(e) {
    if (!e.isTrusted) {
      return;
    }
    var info = resolveTarget(e.target);
    if (!info) {
      return;
    }
    var field = info.field;
    var next = e.relatedTarget;
    if (next) {
      var ninfo = resolveTarget(next);
      if (ninfo && ninfo.field === field) {
        return;
      }
    }
    if (localLocks[field]) {
      flushField(field);
      delete localLocks[field];
      sendUnlock(field);
    }
  }

  function onInputEvent(e) {
    if (!e.isTrusted || applyingRemote || readonly) {
      return;
    }
    var info = resolveTarget(e.target);
    if (!info) {
      return;
    }
    var field = info.field;
    if (isOwnedByOther(field)) {
      revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      showToast(ownerBlockTip(field));
      return;
    }
    if (isLockedByOther(field)) {
      revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      return;
    }
    var kind = info.desc.kind;
    if (kind === "text" || kind === "textarea" || kind === "ce") {
      if (!localLocks[field]) {
        localLocks[field] = true;
        sendLock(field);
      }
      var val = getValue(info.desc);
      scheduleEdit(field, val);
    }
  }

  function onChangeEvent(e) {
    if (!e.isTrusted || applyingRemote || readonly) {
      return;
    }
    var info = resolveTarget(e.target);
    if (!info) {
      return;
    }
    var field = info.field;
    if (isOwnedByOther(field)) {
      revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      showToast(ownerBlockTip(field));
      return;
    }
    if (isLockedByOther(field)) {
      revertField(field, confirmedFields[field] === undefined ? "" : confirmedFields[field]);
      return;
    }
    var kind = info.desc.kind;
    var val = getValue(info.desc);
    if (kind === "select" || kind === "radio" || kind === "checkbox") {
      sendEditNow(field, val);
      scheduleSyncDerived();
    } else {
      sendEditNow(field, val);
    }
  }

  var derivedTimer = null;
  function scheduleSyncDerived() {
    if (derivedTimer) {
      clearTimeout(derivedTimer);
    }
    derivedTimer = setTimeout(function () {
      derivedTimer = null;
      syncDerivedFields();
    }, 120);
  }

  // 首次加入后补登记：模板从本机草稿/默认值恢复出的非空控件，若共享草稿尚无该字段则纳入共享
  function seedMissingFields() {
    if (seeded || destroyed || readonly || applyingRemote || !document.body) {
      return;
    }
    seeded = true;
    for (var i = 0; i < allDescs.length; i++) {
      var desc = allDescs[i];
      var field = desc.key;
      if (hasOwn(remoteFields, field)) {
        continue;
      }
      if (isLockedByOther(field) || isOwnedByOther(field)) {
        continue;
      }
      var cur = getValue(desc);
      if (cur === "") {
        continue;
      }
      sendEditNow(field, cur);
    }
  }

  // 模板可能因用户操作联动更新其它控件（非人工触发），这里兜底把联动后的值同步给全组
  function syncDerivedFields() {
    if (readonly || applyingRemote || !document.body) {
      return;
    }
    for (var i = 0; i < allDescs.length; i++) {
      var desc = allDescs[i];
      var field = desc.key;
      if (localLocks[field]) {
        continue;
      }
      if (isLockedByOther(field) || isOwnedByOther(field)) {
        continue;
      }
      var cur = getValue(desc);
      var known = hasOwn(remoteFields, field);
      var baseVal;
      if (known) {
        baseVal = remoteFields[field] === null || remoteFields[field] === undefined ? "" : String(remoteFields[field]);
      } else if (hasOwn(baseline, field)) {
        baseVal = baseline[field];
      } else {
        baseline[field] = cur;
        baseVal = cur;
      }
      if (cur !== baseVal) {
        sendEditNow(field, cur);
      }
    }
  }

  function bindDomEvents() {
    document.addEventListener("mousedown", blockIfLocked, true);
    document.addEventListener("click", blockIfLocked, true);
    document.addEventListener("keydown", blockIfLocked, true);
    document.addEventListener("focusin", blockIfLocked, true);
    document.addEventListener("input", blockIfLocked, true);
    document.addEventListener("change", blockIfLocked, true);

    document.addEventListener("focusin", onFocusIn, true);
    document.addEventListener("focusout", onFocusOut, true);
    document.addEventListener("input", onInputEvent, true);
    document.addEventListener("change", onChangeEvent, true);
  }

  // ============================================================
  //  动态内容观察与扫描
  // ============================================================

  function scheduleScan() {
    if (destroyed || scanTimer) {
      return;
    }
    scanTimer = setTimeout(function () {
      scanTimer = null;
      if (destroyed || !document.body) {
        return;
      }
      scanFields();
      applyLockUI();
      reapplyKnown(true);
    }, 150);
  }

  function observeDom() {
    if (!window.MutationObserver || !document.body) {
      return;
    }
    try {
      observer = new window.MutationObserver(function () {
        if (!applyingRemote) {
          scheduleScan();
        }
      });
      observer.observe(document.body, { childList: true, subtree: true });
    } catch (e) {
    }
  }

  // ============================================================
  //  定时：占用续锁与过期清理
  // ============================================================

  function sweepAndRenew() {
    if (destroyed) {
      return;
    }
    var now = new Date().getTime();
    var changed = false;
    for (var field in locks) {
      if (!hasOwn(locks, field)) {
        continue;
      }
      var at = lockAt[field] || 0;
      if (now - at > 16000) {
        delete locks[field];
        delete lockAt[field];
        changed = true;
      }
    }
    if (changed) {
      applyLockUI();
    }
    // 本人占用续锁（服务端 15 秒无续锁自动释放，5 秒续一次）
    if (!readonly && ws && ws.readyState === 1 && joined && now - lastRenewAt >= 4500) {
      lastRenewAt = now;
      var any = false;
      for (var lf in localLocks) {
        if (hasOwn(localLocks, lf)) {
          sendLock(lf);
          any = true;
        }
      }
      if (any) {
        // 续锁后不额外刷新 UI
      }
    }
    if (changed) {
      renderCard();
    }
  }

  // ============================================================
  //  WebSocket 连接与重连
  // ============================================================

  function closeSocket() {
    if (!ws) {
      return;
    }
    var old = ws;
    ws = null;
    joined = false;
    // 断线即视为释放本地占用（服务端连接断开时也会释放），重连后由输入/聚焦重新申请
    localLocks = {};
    try {
      old.onopen = null;
      old.onmessage = null;
      old.onclose = null;
      old.onerror = null;
      old.close();
    } catch (e) {
    }
  }

  function openSocket(tok) {
    closeSocket();
    var proto = window.location.protocol === "https:" ? "wss://" : "ws://";
    var host = window.location.hostname || "localhost";
    var url = proto + host + ":8188/";
    var sock;
    try {
      sock = new WebSocket(url);
    } catch (e) {
      showToast("无法连接协作服务，正在重试…");
      scheduleReconnect(2000);
      return;
    }
    ws = sock;
    sock.onopen = function () {
      if (ws !== sock) {
        return;
      }
      joined = false;
      try {
        sock.send(JSON.stringify({ scope: "qf", action: "qf_join", token: tok }));
      } catch (e) {
      }
      renderCard();
    };
    sock.onmessage = function (ev) {
      if (ws !== sock) {
        return;
      }
      handleMessage(ev.data);
    };
    sock.onclose = function () {
      if (ws !== sock) {
        return;
      }
      ws = null;
      joined = false;
      localLocks = {};
      renderCard();
      if (!destroyed) {
        scheduleReconnect(1500);
      }
    };
    sock.onerror = function () {
      try {
        sock.close();
      } catch (e) {
      }
    };
  }

  function scheduleReconnect(delay) {
    if (destroyed || reconnectTimer) {
      return;
    }
    renderCard();
    reconnectTimer = setTimeout(function () {
      reconnectTimer = null;
      joinCollab();
    }, delay || 1500);
  }

  function joinCollab() {
    if (destroyed || connecting) {
      return;
    }
    connecting = true;
    renderCard();
    var url = QF_API + (QF_API.indexOf("?") >= 0 ? "&" : "?") +
      "qid=" + encodeURIComponent(QF_ID) +
      "&action=collabjoin&t=" + (new Date().getTime());
    var xhr;
    try {
      xhr = new XMLHttpRequest();
    } catch (e) {
      connecting = false;
      showToast("浏览器不支持协作请求");
      return;
    }
    xhr.open("GET", url, true);
    xhr.onreadystatechange = function () {
      if (xhr.readyState !== 4) {
        return;
      }
      connecting = false;
      var res = null;
      try {
        res = JSON.parse(xhr.responseText || "");
      } catch (parseErr) {
        res = null;
      }
      if (xhr.status >= 200 && xhr.status < 300 && res && res.success === true) {
        token = res.token || "";
        if (res.me) {
          ME = res.me;
          if (ME.snum !== undefined && ME.snum !== null) {
            meSnum = String(ME.snum);
          }
        }
        if (res.state) {
          applyState(res.state, res.data || null);
        }
        openSocket(token);
        renderCard();
        return;
      }
      if (res && res.code === "no_group") {
        destroyed = true;
        showFallbackCard(res.msg || "你还没有被分配小组，当前按个人方式填写。");
        return;
      }
      if (res && res.code === "collab_off") {
        destroyed = true;
        showFallbackCard("该收集表未开启小组协作，当前按个人方式填写。");
        return;
      }
      if (res && res.code === "unauthorized") {
        showToast(res.msg || "请先登录学生账号");
        scheduleReconnect(4000);
        return;
      }
      showToast((res && res.msg) || "协作服务连接失败，正在重试…");
      scheduleReconnect(3000);
    };
    xhr.onerror = function () {
      connecting = false;
      renderCard();
      showToast("协作服务连接失败，正在重试…");
      scheduleReconnect(3000);
    };
    try {
      xhr.send(null);
    } catch (sendErr) {
      connecting = false;
      scheduleReconnect(3000);
    }
  }

  // ============================================================
  //  提交钩子：让本页提交成功后同步“全组已提交”状态
  // ============================================================

  function handleLocalSubmitted(res) {
    submitted = true;
    submittedBySnum = meSnum;
    submittedByName = (ME && ME.sname) ? String(ME.sname) : "";
    submittedAt = (res && res.time) ? String(res.time) : "";
    renderCard();
  }

  function hookQf() {
    if (!window.QF) {
      return false;
    }
    if (window.QF.__qfCollabHooked) {
      return true;
    }
    var orig = window.QF.post;
    if (typeof orig !== "function") {
      return false;
    }
    window.QF.post = function (data, cb) {
      flushAllPending();
      var wrapped = function (err, res) {
        if (!err && res && res.success) {
          handleLocalSubmitted(res);
        }
        if (typeof cb === "function") {
          cb(err, res);
        }
      };
      return orig.call(window.QF, data, wrapped);
    };
    window.QF.__qfCollabHooked = true;
    if (readonly) {
      try {
        window.QF.graded = true;
        if (readonlyMsg) {
          window.QF.gradedMsg = readonlyMsg;
        }
      } catch (e) {
      }
    }
    return true;
  }

  function startHookPolling() {
    if (hookQf()) {
      return;
    }
    hookTimer = setInterval(function () {
      if (hookQf()) {
        clearInterval(hookTimer);
        hookTimer = null;
      }
    }, 100);
    setTimeout(function () {
      if (hookTimer) {
        clearInterval(hookTimer);
        hookTimer = null;
      }
    }, 15000);
  }

  // ============================================================
  //  初始化
  // ============================================================

  function onBeforeUnload() {
    destroyed = true;
    if (reconnectTimer) {
      clearTimeout(reconnectTimer);
      reconnectTimer = null;
    }
    if (scanTimer) {
      clearTimeout(scanTimer);
      scanTimer = null;
    }
    if (derivedTimer) {
      clearTimeout(derivedTimer);
      derivedTimer = null;
    }
    if (sweepTimer) {
      clearInterval(sweepTimer);
      sweepTimer = null;
    }
    if (hookTimer) {
      clearInterval(hookTimer);
      hookTimer = null;
    }
    if (observer) {
      try {
        observer.disconnect();
      } catch (e) {
      }
    }
    flushAllPending();
    var old = ws;
    ws = null;
    joined = false;
    if (old) {
      try {
        old.close();
      } catch (e2) {
      }
    }
  }

  function init() {
    ensureStyle();
    if (GROUP <= 0) {
      showFallbackCard("你还没有被分配小组，当前按个人方式填写。");
      return;
    }
    ensureCard();
    scanFields();
    for (var initKey in descriptors) {
      if (hasOwn(descriptors, initKey)) {
        initialKeys[initKey] = true;
      }
    }
    initialScanDone = true;
    bindDomEvents();
    startHookPolling();
    observeDom();
    renderCard();
    joinCollab();
    sweepTimer = setInterval(sweepAndRenew, 3000);
    window.addEventListener("beforeunload", onBeforeUnload, false);
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})(window, document);
