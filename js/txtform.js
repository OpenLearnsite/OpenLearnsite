var snum = window.__txtformConfig.snum;
var sname = window.__txtformConfig.sname;
var sgroup = window.__txtformConfig.sgroup;
var isopen = true;
var collabo = window.__txtformConfig.collabo;
var serverip = window.__txtformConfig.serverIp;
var lid = window.__txtformConfig.lid;

// 协作房间键：按「活动(lid) + 小组」隔离，避免跨活动/跨班/与聊天互相干扰
var roomKey = "txtform-" + lid + "-g" + sgroup;

var LOCK_HEARTBEAT = 5000;   // 续锁间隔（毫秒）
var LOCK_TIMEOUT = 15000;    // 锁超时（毫秒），防止断线死锁
var cellLocks = {};          // cellId -> { snum, name, time }
var myEditingCell = null;
var isconnect = false;

if (collabo == "false") {
    $("#connected").hide();
    isopen = false;
}

$("#connected").click(function () {
    if (isopen) {
        isopen = false;
        $(this).css("filter", "hue-rotate(200deg)");
        $(this).attr("title", "不接收小组协作内容");
    }
    else {
        isopen = true;
        $(this).css("filter", "");
        $(this).attr("title", "接收小组协作内容");
    }
});

function tableshow() {
    var table = $("div.coursecontent table");
    table.css("table-layout", "auto");
    var tds = [];
    var idx = 0;
    table.find("tr").each(function () {
        $(this).find("td").each(function () {
            $(this).attr("id", "cell" + idx);
            idx += 1;
            var cellContent = $(this).text();
            cellContent = jQuery.trim(cellContent);
            var cellCan = $(this).attr("contenteditable");
            var cellId = $(this).attr("id");
            if (cellCan) {
                tds.push(cellContent);
                $(this).text(cellContent);
            }
        });
    });
    return tds;
}

// 发送协作消息：[cellId, text, snum, sname, type, roomKey, time]
// type: txtform(内容) / txtform-lock(申请续锁) / txtform-unlock(释放锁) / txtform-leave(离开)
function sendCollab(type, cellId, text) {
    if (!isconnect || !isopen || !window.ws) return;
    var talktime = new Date().toLocaleString();
    var dic = [
        cellId || "",
        text || "",
        snum,
        sname,
        type,
        roomKey,
        talktime
    ];
    window.ws.send(JSON.stringify(dic));
}

function restoreCellEditable(cellId) {
    var el = document.getElementById(cellId);
    if (el) {
        el.setAttribute("contenteditable", "true");
        el.classList.remove("cell-locked");
    }
}

function showNameBox(cellId, text) {
    var el = document.getElementById(cellId);
    if (!el) return;
    $(".namebox").text(text);
    $(".namebox").show();
    var p = $(el).offset();
    if (p) {
        p.left = p.left + 20;
        $(".namebox").offset(p);
    }
}

// 显示别人正在编辑某格：该格转只读并加锁样式
function lockCellVisual(cellId, name) {
    var el = document.getElementById(cellId);
    if (el && cellId !== myEditingCell) {
        el.setAttribute("contenteditable", "false");
        el.classList.add("cell-locked");
    }
    showNameBox(cellId, name + "正在编辑...");
}

// 释放锁（notify=true 时通知同组）
function releaseCell(cellId, notify) {
    if (!cellId) return;
    delete cellLocks[cellId];
    restoreCellEditable(cellId);
    if (notify) sendCollab("txtform-unlock", cellId, "");
}

// 应用远端内容（本机正在编辑同一格时忽略，避免互相覆盖）
function applyRemoteText(cellId, text) {
    if (cellId === myEditingCell) return;
    var el = document.getElementById(cellId);
    if (el) el.textContent = text;
}

// 学号比较（尽量按数值，否则按字符串）：a 是否小于 b
function snumLess(a, b) {
    var na = parseInt(a, 10), nb = parseInt(b, 10);
    if (!isNaN(na) && !isNaN(nb)) return na < nb;
    return String(a) < String(b);
}

var start = function () {
    tableshow();

    var hostip = location.host;
    if (serverip != "") hostip = serverip;
    console.log(hostip, "正在连接协作服务...");

    window.ws = new WebSocket("ws://" + hostip + ":8188/");

    ws.onmessage = function (evt) {
        var msg = JSON.parse(evt.data);
        if (!msg || msg.length < 6) return;

        var cellId = msg[0];
        var text = msg[1];
        var snumstr = msg[2];
        var namestr = msg[3];
        var type = msg[4];
        var room = msg[5];

        // 仅处理本房间，且接收开关开启
        if (room != roomKey || !isopen) return;

        if (type == "txtform-lock") {
            if (snumstr == snum) return;
            var existing = cellLocks[cellId];
            // 同格抢占：snum 小者优先，大者让出
            if (existing && existing.snum == snum && myEditingCell === cellId) {
                if (snumLess(snumstr, snum)) {
                    // 对方优先，本机让出：记录对方锁并显示只读/锁定样式
                    releaseCell(cellId, false);
                    myEditingCell = null;
                    cellLocks[cellId] = { snum: snumstr, name: namestr, time: Date.now() };
                    lockCellVisual(cellId, namestr);
                } else {
                    sendCollab("txtform-lock", cellId, ""); // 我优先，重申锁
                }
                return;
            }
            cellLocks[cellId] = { snum: snumstr, name: namestr, time: Date.now() };
            lockCellVisual(cellId, namestr);
        }
        else if (type == "txtform-unlock") {
            if (cellLocks[cellId] && cellLocks[cellId].snum == snumstr) {
                delete cellLocks[cellId];
                if (myEditingCell !== cellId) restoreCellEditable(cellId);
            }
        }
        else if (type == "txtform-leave") {
            // 某成员离开：释放其持有的所有锁
            for (var cid in cellLocks) {
                if (cellLocks[cid].snum == snumstr) {
                    delete cellLocks[cid];
                    if (myEditingCell !== cid) restoreCellEditable(cid);
                }
            }
            $(".namebox").hide();
        }
        else if (type == "txtform") {
            var lock = cellLocks[cellId];
            if (!lock || lock.snum != snum) {
                applyRemoteText(cellId, text);
                if (lock && lock.snum != snum) {
                    showNameBox(cellId, namestr + "正在编辑...");
                }
            }
        }
    };

    ws.onopen = function () {
        console.log(".. 已连接");
        isconnect = true;
        if (collabo == "true") {
            $("#connected").show();
        }
    };

    ws.onclose = function () {
        console.log(".. 已断开");
        isconnect = false;
        $(".namebox").hide();
    };

    ws.onerror = function () {
        console.log("发送失败!");
        $("#connected").hide();
    };

    // 进入可编辑单元格时申请锁（切换单元格先释放旧锁）
    $(document).on("focusin", "td[contenteditable='true'], td[contenteditable='']", function () {
        var cellId = this.id;
        if (!cellId) return;
        var lock = cellLocks[cellId];
        if (lock && lock.snum != snum) {
            // 已被别人锁定，转为只读
            this.setAttribute("contenteditable", "false");
            return;
        }
        if (myEditingCell && myEditingCell !== cellId) {
            releaseCell(myEditingCell, true);
        }
        myEditingCell = cellId;
        cellLocks[cellId] = { snum: snum, name: sname, time: Date.now() };
        sendCollab("txtform-lock", cellId, "");
    });

    // 离开单元格时释放锁
    $(document).on("focusout", "td", function () {
        var cellId = this.id;
        if (cellId && myEditingCell === cellId) {
            releaseCell(cellId, true);
            myEditingCell = null;
        }
    });

    // 仅持锁者发送内容
    $(document).on("keyup", "td", function (e) {
        var cellId = this.id;
        if (!cellId) return;
        var lock = cellLocks[cellId];
        if (lock && lock.snum != snum) return; // 别人持锁，不发送
        if (!lock || lock.snum != snum) {
            cellLocks[cellId] = { snum: snum, name: sname, time: Date.now() };
            sendCollab("txtform-lock", cellId, "");
        } else {
            cellLocks[cellId].time = Date.now();
        }
        sendCollab("txtform", cellId, $(this).text());
    });
};

if (collabo == "false") {
    console.log("独立模式");
}
else {
    window.addEventListener('load', start);
    console.log("协作模式");
}

// 心跳续锁 + 超时释放（防止持锁者断线导致死锁）
setInterval(function () {
    var now = Date.now();
    if (myEditingCell && isconnect && isopen) {
        sendCollab("txtform-lock", myEditingCell, "");
        if (cellLocks[myEditingCell]) cellLocks[myEditingCell].time = now;
    }
    for (var cid in cellLocks) {
        if (cellLocks[cid].snum != snum && now - cellLocks[cid].time > LOCK_TIMEOUT) {
            delete cellLocks[cid];
            if (myEditingCell !== cid) restoreCellEditable(cid);
        }
    }
}, LOCK_HEARTBEAT);

function SaveForm() {
    var saveurl = "saveform.ashx?lid=" + window.__txtformConfig.lid;
    var contentstr = $("div.coursecontent").html();
    var wordstr = "";
    $(function () {
        $("div.coursecontent table").each(function (index, element) {
            var htmlstr = $(element).prop('outerHTML') + "<br>";
            wordstr = wordstr + htmlstr;
        })
    })
    var formData = new FormData();
    formData.append('Word', wordstr);
    formData.append('Content', contentstr);
    $.ajax({
        url: saveurl,
        type: 'POST',
        cache: false,
        data: formData,
        processData: false,
        contentType: false
    }).done(function (res) {
        $("#sucessed").show();
        if (window.LearnStatus && typeof window.LearnStatus.submitted === "function") {
            window.LearnStatus.submitted();
        }
        alert("提交成功！");
        location.reload();
    }).fail(function (res) {
        console.log(res)
    });
}

var isdone = window.__txtformConfig.done;
if (isdone == "true") {
    $("#sucessed").show();
}
else {
    $("#sucessed").hide();
}

function HTMLDecode(text) {
    var temp = document.createElement("div");
    temp.innerHTML = text;
    var output = temp.innerText || temp.textContent;
    temp = null;
    return output;
}
