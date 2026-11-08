/* ============================================================
 * host-bridge.js —— 「硬件模拟」与 LearnSite 平台之间的宿主桥
 *
 * 运行环境有两种：
 *   1) 直接访问 /mmake/index.html（帮助中心静态入口）—— 无 __MMAKE_CFG，功能全开；
 *   2) 由 student/mmake.aspx、teacher/newhwshow.aspx 等薄壳页注入 __MMAKE_CFG，
 *      页面内资源通过 <base href="../mmake/"> 解析。
 *
 * 本桥只做「宿主相关」的事，不改动 Mmake 自身的积木、仿真与舞台逻辑：
 *   · 顶部「在线保存 / 返回学案 / 查看学案」按钮
 *   · 载入本课已有工程（mxml）与拓展设备
 *   · 每 N 秒自动保存（默认 60 秒）
 *   · 按配置隐藏「连接设备 / 上传到硬件 / AI 设置」等入口
 *   · 只读模式（作品展示）遮挡积木编辑区
 *
 * 本文件基于 Mmake（MIT，https://github.com/Ixinlin/mmake-block-studio）改造。
 * ============================================================ */
(function (global) {
  'use strict';

  var CFG = global.__MMAKE_CFG || {};
  var ZKB = global.ZKB;
  var ws = null;
  var dirty = true;
  var saving = false;
  var autoTimer = 0;
  var lastStatus = '';

  function $(id) { return document.getElementById(id); }
  function cfg(key, dft) {
    return CFG[key] === undefined || CFG[key] === null ? dft : CFG[key];
  }
  function toast(msg) {
    if (ZKB && ZKB.toast) ZKB.toast(msg);
    else if (global.console) console.log(msg);
  }
  function log(msg, cls) {
    if (ZKB && ZKB.log) ZKB.log(msg, cls || 'log-info');
  }

  /* ---------------- 启动 ---------------- */
  function boot() {
    if (!ZKB) return;

    /* app.js 在 DOMContentLoaded 里注入 Blockly，这里排到它之后 */
    if (document.readyState === 'loading') {
      document.addEventListener('DOMContentLoaded', function () { setTimeout(start, 0); });
    } else {
      setTimeout(start, 0);
    }
  }

  function start() {
    ws = getWorkspace();
    if (!ws) {
      log('硬件模拟初始化失败：未找到积木工作区', 'log-err');
      return;
    }

    applyTitle();
    buildHostBar();
    applyPermissions();
    applyHostStatus();
    applyCapabilities();
    injectTeacherExample();
    bindDirty();
    bindAutosave();
    loadInitialProject();

    if (cfg('readonly', false)) applyReadonly();
  }

  function getWorkspace() {
    try {
      if (global.Blockly && typeof global.Blockly.getMainWorkspace === 'function') {
        return global.Blockly.getMainWorkspace();
      }
    } catch (e) { }
    return null;
  }

  /* 嵌入平台页面（学生学案、预览）时隐藏右下角版权；独立工作台 /mmake/index.html 保留 */
  function applyHostStatus() {
    if (!global.__MMAKE_CFG) return;
    var right = $('status-right');
    if (right) right.style.display = 'none';
  }

  function applyTitle() {
    var t = cfg('title', '');
    if (t) document.title = t + ' · 硬件模拟';
  }

  /* ---------------- 顶部宿主按钮 ---------------- */
  function buildHostBar() {
    var bar = $('topbar');
    if (!bar || $('mmake-host-bar')) return;
    var group = bar.querySelector('.tb-group');
    if (!group) return;

    if (cfg('saveUrl', '') && !cfg('readonly', false)) {
      var btnSave = el('button', 'tb-btn primary', '💾 在线保存');
      btnSave.id = 'mmake-save';
      btnSave.title = '把积木工程与工作区截图保存到本课作品库';
      btnSave.addEventListener('click', function () { save('manual'); });
      group.appendChild(btnSave);
    }

    if (cfg('caseHtml', '')) {
      var btnCase = el('button', 'tb-btn', '📋 查看学案');
      btnCase.id = 'mmake-case';
      btnCase.addEventListener('click', showCase);
      group.appendChild(btnCase);
    }

    if (cfg('galleryUrl', '')) {
      var btnGallery = el('button', 'tb-btn', '👀 同学作品');
      btnGallery.id = 'mmake-gallery';
      btnGallery.title = '看本班同学在同一环节保存的硬件模拟作品';
      btnGallery.addEventListener('click', function () {
        flush(true);
        location.href = cfg('galleryUrl', '');
      });
      group.appendChild(btnGallery);
    }

    if (cfg('backUrl', '')) {
      var btnBack = el('button', 'tb-btn', '← 返回学案');
      btnBack.id = 'mmake-back';
      btnBack.addEventListener('click', function () {
        flush(true);
        location.href = cfg('backUrl', '');
      });
      group.appendChild(btnBack);
    }

    /* 右上角保存状态 */
    var spacer = bar.querySelector('.tb-spacer');
    if (spacer) {
      var st = el('span', 'mmake-save-state', '');
      st.id = 'mmake-save-state';
      spacer.parentNode.insertBefore(st, spacer);
    }
  }

  function el(tag, cls, text) {
    var n = document.createElement(tag);
    if (cls) n.className = cls;
    if (text) n.textContent = text;
    return n;
  }

  /* ---------------- 权限 / 入口控制 ---------------- */
  function applyPermissions() {
    if (!cfg('allowDevice', true)) {
      hide('btn-connect');
      hide('btn-upload');
    }
    /* allowAI      —— 能力总开关：关闭时 AI 积木退回模拟演示
       allowAIConfig —— 是否显示「⚙ AI 设置」（默认跟随 allowAI）
       学生端把凭据交给服务端注入，因此 allowAI:true + allowAIConfig:false：
       AI 能用，但学生看不到、也改不了 Key。 */
    var allowAI = cfg('allowAI', false);
    var allowAIConfig = cfg('allowAIConfig', allowAI);
    if (!allowAI || !allowAIConfig) {
      hide('btn-ai-cfg');
      hide('ai-cfg-mask');
    }
    if (!cfg('allowExamples', true)) {
      hide('btn-examples');
      hide('btn-textbook');
    }
    if (!cfg('allowOpenFile', true)) {
      hide('btn-open');
    }
    if (!cfg('allowSaveFile', true)) {
      hide('btn-save');
    }
  }

  function hide(id) {
    var n = $(id);
    if (n) n.style.display = 'none';
  }

  /* ---------------- 能力自检 ---------------- */
  /* 教材示例：宿主关闭 allowExamples 或有数据时才放出入口，否则保持 .tb-off */
  function applyCapabilities() {
    var tbBtn = $('btn-textbook');
    var tbWrap = tbBtn ? tbBtn.parentNode : null;
    if (tbWrap && tbWrap.classList) {
      var groups = ZKB.TEXTBOOK_GROUPS;
      var allowed = cfg('allowExamples', true);
      if (allowed && groups && groups.length) tbWrap.classList.remove('tb-off');
      else tbWrap.classList.add('tb-off');
    }

    /* WebSerial 只在安全上下文可用：https 或 localhost，且仅 Chromium 系浏览器 */
    if (cfg('allowDevice', true) && !(navigator && navigator.serial)) {
      var why = (ZKB.SerialLink && ZKB.SerialLink.unsupportedReason)
        ? ZKB.SerialLink.unsupportedReason()
        : '当前浏览器不支持串口，请用 Chrome / Edge，并通过 https 或 localhost 访问。';
      log(why + '（虚拟仿真和舞台不受影响）', 'log-warn');
    }
  }

  /* ---------------- 教师上传的示例工程 ---------------- */
  /* 把 Mission.Mexample 挂到顶部「示例」菜单，学生可一键打开（对应教师端
     「示例工程文件」里写的“学生可从「示例」里打开”） */
  function injectTeacherExample() {
    var xml = cfg('exampleXml', '');
    if (!xml || cfg('readonly', false) || !cfg('allowExamples', true)) return;

    var item = {
      name: '📌 ' + (cfg('exampleName', '') || '本课示例'),
      desc: '老师为本课上传的示例工程',
      xml: xml
    };
    try {
      if (ZKB.Project && ZKB.Project.parse) {
        var parsed = ZKB.Project.parse(xml, 'example.mxml');
        var pure = parsed && parsed.xml ? parsed.xml : xml;
        item.xml = ZKB.Project.remapTypes ? ZKB.Project.remapTypes(pure) : pure;
        if (parsed && parsed.devices) item.devices = parsed.devices;
      }
    } catch (e) { }

    if (!ZKB.EXAMPLES) ZKB.EXAMPLES = [];
    for (var i = 0; i < ZKB.EXAMPLES.length; i++) {
      if (ZKB.EXAMPLES[i].name === item.name) return; /* 已注入过 */
    }
    ZKB.EXAMPLES.unshift(item);
    renderExampleMenu();
  }

  /* 与 app.js 初始化时的菜单模板保持一致；点击仍由容器上的监听按 data-i 取 ZKB.EXAMPLES */
  function renderExampleMenu() {
    var menu = $('examples-menu');
    if (!menu || !ZKB.EXAMPLES) return;
    menu.innerHTML = ZKB.EXAMPLES.map(function (ex, i) {
      return '<button type="button" class="menu-item" data-i="' + i + '" title="' + esc(ex.desc || '') + '">' + esc(ex.name || '') + '</button>';
    }).join('') + '<div class="menu-sep"></div>' +
      '<div class="menu-item" style="color:#6b7280;cursor:default">示例会载入所需拓展设备</div>';
  }

  function esc(s) {
    return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
  }

  function applyReadonly() {
    var pane = $('center-pane');
    if (!pane) return;
    var mask = el('div', 'mmake-readonly-mask', '只读作品 · 积木不可编辑');
    mask.id = 'mmake-readonly-mask';
    pane.appendChild(mask);
    hide('btn-new');
    hide('btn-open');
    hide('btn-save');
    hide('btn-run');
    hide('btn-stop');
    hide('btn-upload');
    hide('btn-connect');
  }

  /* 任务说明弹窗 */
  function showCase() {
    var mask = $('mmake-case-mask');
    if (!mask) {
      mask = el('div', 'mmake-mask');
      mask.id = 'mmake-case-mask';
      var box = el('div', 'mmake-case-box');
      var head = el('div', 'mmake-case-head');
      head.appendChild(el('strong', null, cfg('caseTitle', '任务说明')));
      var close = el('button', 'mmake-case-close', '×');
      close.addEventListener('click', function () { mask.classList.add('hidden'); });
      head.appendChild(close);
      var body = el('div', 'mmake-case-body');
      body.innerHTML = cfg('caseHtml', '');
      box.appendChild(head);
      box.appendChild(body);
      mask.appendChild(box);
      mask.addEventListener('click', function (e) {
        if (e.target === mask) mask.classList.add('hidden');
      });
      document.body.appendChild(mask);
    }
    mask.classList.remove('hidden');
  }

  /* ---------------- 工程载入 / 保存 ---------------- */
  function bindDirty() {
    try {
      ws.addChangeListener(function (e) {
        if (e.isUiEvent) return;
        dirty = true;
      });
    } catch (err) { }
  }

  function bindAutosave() {
    var sec = cfg('autosaveSeconds', 60);
    if (!cfg('saveUrl', '') || cfg('readonly', false) || !sec || sec <= 0) return;
    autoTimer = setInterval(function () { save('auto'); }, sec * 1000);
  }

  function loadInitialProject() {
    var xml = cfg('xml', '');
    if (!xml) {
      log('本课还没有保存过硬件模拟作品，开始一个新工程', 'log-info');
      if (cfg('mode', '') === 'student' && !cfg('readonly', false)) showEmptyHint();
      return;
    }
    try {
      ws.clear();
      /* mxml 里带 <!--mPythonType--> 标记与 zkbmeta 注释，先经 Project.parse 去掉 */
      var parsed = ZKB.Project && ZKB.Project.parse ? ZKB.Project.parse(xml, 'workspace.mxml') : null;
      var pure = parsed && parsed.xml ? parsed.xml : xml;
      var mapped = ZKB.Project && ZKB.Project.remapTypes ? ZKB.Project.remapTypes(pure) : pure;
      global.Blockly.Xml.domToWorkspace(global.Blockly.utils.xml.textToDom(mapped), ws);
      var devices = CFG.devices ? CFG.devices : ((parsed && parsed.devices) || []);
      if (ZKB.SimBoard && ZKB.SimBoard.setDevices) ZKB.SimBoard.setDevices(devices || []);
      connectDevices();
      if (ZKB.autoAddDevices) ZKB.autoAddDevices();
      /* 第六十轮：还原平台存档里的舞台情景（背景 / 角色 / 画笔轨迹） */
      if (parsed && parsed.extra && parsed.extra.stage && ZKB.Stage && ZKB.Stage.restore) {
        try {
          ZKB.Stage.restore(parsed.extra.stage);
        } catch (eStage) {
          log('舞台情景还原失败：' + eStage.message, 'log-err');
        }
      }
      log('已载入你上次保存的硬件模拟作品', 'log-ok');
    } catch (e) {
      log('载入作品失败：' + e.message, 'log-err');
    }
  }

  /* 空白新工程：在画布中央显示轻量引导，学生放下第一块积木后自动消失 */
  function showEmptyHint() {
    var pane = $('center-pane');
    if (!pane || $('mmake-empty-hint')) return;
    var hint = el('div', 'mmake-empty-hint');
    hint.id = 'mmake-empty-hint';
    hint.innerHTML = '<strong>从左侧拖入积木开始搭建</strong>' +
      '<span>先点「查看学案」了解本课任务，完成后点「在线保存」</span>';
    pane.appendChild(hint);

    var off = ws.addChangeListener(function () {
      if (ws.getTopBlocks(false).length > 0) {
        if (hint.parentNode) hint.parentNode.removeChild(hint);
        ws.removeChangeListener(off);
      }
    });
  }

  function connectDevices() {
    if (!ZKB.WireLib || !ZKB.WireLib.autoConnectAll) return;
    setTimeout(function () { ZKB.WireLib.autoConnectAll(); }, 60);
  }

  /* 汇总当前工程：mxml + MicroPython 代码 + 工作区截图 */
  function collect() {
    var xml = '';
    var code = '';
    var svg = '';
    try {
      xml = ZKB.Project.toMxml(ws, ZKB.SimBoard.getDevices(), {
        mode: 'mpython',
        /* 第六十轮：舞台情景（角色 / 背景 / 画笔轨迹）随工程一起保存 */
        stage: ZKB.Stage && ZKB.Stage.serialize ? ZKB.Stage.serialize() : null
      });
    } catch (e) { }
    try {
      code = ZKB.genPython ? ZKB.genPython(ws) : '';
    } catch (e) { }
    try {
      svg = workspaceSvg();
    } catch (e) { }
    return {
      xml: xml,
      code: code,
      svg: svg,
      devices: ZKB.SimBoard.getDevices ? ZKB.SimBoard.getDevices() : []
    };
  }

  /* 工作区 SVG 截图：克隆 Blockly 主画布，按当前视口尺寸导出 */
  function workspaceSvg() {
    var host = $('blockly-workspace');
    if (!host) return '';
    var svg = host.querySelector('svg.blocklySvg');
    if (!svg) return '';
    var w = Math.max(1, Math.round(svg.clientWidth || host.clientWidth));
    var h = Math.max(1, Math.round(svg.clientHeight || host.clientHeight));
    var clone = svg.cloneNode(true);
    clone.setAttribute('xmlns', 'http://www.w3.org/2000/svg');
    clone.setAttribute('width', w);
    clone.setAttribute('height', h);
    clone.setAttribute('viewBox', '0 0 ' + w + ' ' + h);
    var style = document.createElementNS('http://www.w3.org/2000/svg', 'style');
    style.textContent = '.blocklyText{font-family:"Microsoft YaHei",Arial,sans-serif;font-size:11pt;}' +
      '.blocklyHtmlInput{font-family:"Microsoft YaHei",Arial,sans-serif;}';
    clone.insertBefore(style, clone.firstChild);
    return '<?xml version="1.0" encoding="UTF-8"?>' + new XMLSerializer().serializeToString(clone);
  }

  /* SVG → PNG（缩略图），失败时返回空串 */
  function svgToPng(svgText, maxWidth) {
    return new Promise(function (resolve) {
      if (!svgText) return resolve('');
      var img = new Image();
      var url = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(svgText);
      img.onload = function () {
        try {
          var scale = Math.min(1, (maxWidth || 480) / Math.max(1, img.width));
          var c = document.createElement('canvas');
          c.width = Math.max(1, Math.round(img.width * scale));
          c.height = Math.max(1, Math.round(img.height * scale));
          var ctx = c.getContext('2d');
          ctx.fillStyle = '#ffffff';
          ctx.fillRect(0, 0, c.width, c.height);
          ctx.drawImage(img, 0, 0, c.width, c.height);
          resolve(c.toDataURL('image/png'));
        } catch (e) { resolve(''); }
      };
      img.onerror = function () { resolve(''); };
      img.src = url;
    });
  }

  function save(kind) {
    var url = cfg('saveUrl', '');
    if (!url) { toast('未配置保存地址'); return Promise.resolve(false); }
    if (cfg('readonly', false)) { toast('只读模式不能保存'); return Promise.resolve(false); }
    if (saving) return Promise.resolve(false);
    if (kind === 'auto' && !dirty) return Promise.resolve(false);
    saving = true;

    var data = collect();
    return svgToPng(data.svg, 480).then(function (png) {
      var payload = {
        xml: data.xml,
        code: data.code,
        png: png,
        svg: data.svg,
        devices: data.devices,
        auto: kind === 'auto'
      };
      return postJson(url, payload);
    }).then(function (ok) {
      saving = false;
      dirty = !ok;
      setStatus(ok ? (kind === 'auto' ? '已自动保存' : '已保存到平台') : '保存失败');
      if (ok) {
        toast(kind === 'auto' ? '已自动保存到平台' : '作品已保存到平台');
        log('作品已' + (kind === 'auto' ? '自动' : '') + '保存', 'log-ok');
      } else {
        toast('保存失败，请稍后再试');
        log('保存失败：服务端没有返回成功', 'log-err');
      }
      return ok;
    }).catch(function (e) {
      saving = false;
      dirty = true;
      setStatus('保存失败');
      toast('保存失败：' + (e && e.message ? e.message : '网络异常'));
      return false;
    });
  }

  function postJson(url, payload) {
    return fetch(url, {
      method: 'POST',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json;charset=UTF-8' },
      body: JSON.stringify(payload)
    }).then(function (r) {
      return r.text().then(function (t) {
        if (!r.ok) return false;
        if (t === 'OK' || t === 'ok' || t === '保存成功！' || t === '保存成功') return true;
        try {
          var j = JSON.parse(t);
          return j && (j.ok === true || j.success === true);
        } catch (e) { return false; }
      });
    });
  }

  function flush(sync) {
    if (sync && !dirty) return;
    if (sync) {
      var beaconUrl = cfg('saveUrl', '');
      if (!beaconUrl || cfg('readonly', false)) return;
      /* 页面即将离开：用同步信标尽力保存一次 */
      var data = collect();
      try {
        var body = JSON.stringify({ xml: data.xml, code: data.code, svg: data.svg, devices: data.devices, auto: true });
        if (navigator.sendBeacon) navigator.sendBeacon(beaconUrl, new Blob([body], { type: 'application/json' }));
      } catch (e) { }
    } else {
      save('auto');
    }
  }

  function setStatus(text) {
    lastStatus = text;
    var n = $('mmake-save-state');
    if (n) n.textContent = text;
  }

  /* 对外接口：便于后续展示页 / 测试调用 */
  global.Mmake = {
    cfg: CFG,
    workspace: function () { return ws; },
    collect: collect,
    save: function () { return save('manual'); },
    isDirty: function () { return dirty; },
    svgToPng: svgToPng
  };

  boot();
})(window);
