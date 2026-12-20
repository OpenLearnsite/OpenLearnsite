var wordKeyObj; //当前要打的字符键对象
var oldwordKeyObj; //上次字符键对象
var downKeyWord; //按下键值转成的字符
var downKeyObj; //按下的键对像
var picWord = "keycom2.gif"; //要打键的图
var picKey = "keycom.gif"; //键正常状态图
var picErr = ""; //键错误图
var pos = 0;        //初始化当前位置为0 
var apples = 0; //苹果数
var chinaright = 0; //输入的正确字数
var wordright = 0; //输入的正确词语数
var currspeed = 0; //当前速度（字/分）
var wordslist = new Array(); //定义数组
var currentwords = "";
var wordscount = 0;
var lastsecond = 1;
var nidsave = 0;
var keycount = 0; //获取词语拼音时的击键次数，根据击键次数跟词语长度的对比，判断是否使用了自定义短语
var pendingAdvance = false; // 输入正确但keycount不足时，允许回车补救

$(document).ready(function () {
    // ⚠️ 不能写死 #ctl00_Cphs_Lbnid：母版嵌套层级变了就取空，
    // 会退化成 ChineseHandler 的「随机一条」，词库下拉形同虚设。按后缀取才稳。
    var elNid = document.querySelector ? document.querySelector('[id$="Lbnid"]') : null;
    var nid = elNid ? (elNid.textContent || elNid.innerText || '') : $('#ctl00_Cphs_Lbnid').text();
    nid = $.trim(nid);
    GetWords(nid); //读取拼音词语
    $('#InputWord').focus();
    $('#InputWord').on('compositionstart', function () { mirComposing = true; renderMirror(true); });
    $('#InputWord').on('compositionend', function () { mirComposing = false; typingwords(); });
    $('#InputWord').keyup(function (e) {
        if (e.keyCode == 13) {
            var iword = $.trim($('#InputWord').val());
            if (pendingAdvance || (iword.length > 0 && iword == currentwords)) {
                advanceWord();
                pendingAdvance = false;
            }
            return;
        }
        pendingAdvance = false;
        presskey();
        typingwords(); //打字检测
    });
});

passsecond(); //读秒

document.onkeydown = function (event) {
    e = event ? event : (window.event ? window.event : null);
    if (e.keyCode == 13) {
        return false;
    }
}

function presskey() {
    var e = window.event || arguments.callee.caller.arguments[0];
    var k = e.keyCode || e.which;

    downKeyWord = String.fromCharCode(k);
    if (downKeyWord != "") {
        var keytokey = downKeyWord;  //downKeyWord;
        downKeyObj = "key" + keytokey.toUpperCase();
        showKey(downKeyObj);
        keycount++;
    }
}

function showKey(wordKeyObj) {
    var ww = document.getElementById(oldwordKeyObj);
    if (ww != null) {
        ww.style.backgroundImage = "url(../images/fingering/" + picKey + ")";
    }
    var aa = document.getElementById(wordKeyObj);
    if (aa != null) {
        aa.style.backgroundImage = "url(../images/fingering/" + picWord + ")";
    }
    oldwordKeyObj = wordKeyObj;
}


//读取拼音词语列表
function GetWords(nid) {
    nidsave = nid;
    var geturl = "ChineseHandler.ashx?Nid=" + nid;
    $.ajax({
        type: "Get",
        url: geturl,
        dataType: "html",
        success: function (data) {
            if (data != "") {
                var chinesewords = data;
                wordslist = chinesewords.split("|");
                wordscount = wordslist.length;
                if (wordscount > 0) {
                    $('#InputWord')[0].focus();
                    pos = 0;
                    var ckname = 'reliveType' + nidsave + 'Cn';
                    var reliveCookie = $.cookie(ckname);
                    if (reliveCookie != null) {
                        pos = reliveCookie;
                    }
                    $('#totalapples').html("");
                    currentwords = wordslist[pos];
                    showwords();
                    // 恢复到上次打到的词（cookie 续打）时，本课进度条同步到该位置
                    if (window.TC && window.TC.lesson) {
                        try { window.TC.lesson(pos, wordscount); } catch (e) { }
                    }
                    // 服务端进度（换机器来的）优先：词表就绪后再接一次
                    if (window.TC && window.TC.pendingSeek) {
                        try { window.TC.pendingSeek(); } catch (e) { }
                    }
                }
            }
        }
    });
}

// 跳到本课的第 n 个词（服务端记的进度，用于跨机器续打；typecourse.js 调用）
function seekWord(n) {
    n = parseInt(n, 10);
    if (isNaN(n) || n < 0 || n >= wordscount) { return; }
    pos = n;
    $('#InputWord').val('');
    $('#InputMirror').html('');
    currentwords = wordslist[pos];
    showwords();
    if (window.TC && window.TC.lesson) {
        try { window.TC.lesson(pos, wordscount); } catch (e) { }
    }
}

// 跳到下一个词语
function advanceWord() {
    if (mirAdvanceTimer) { clearTimeout(mirAdvanceTimer); mirAdvanceTimer = null; }
    var doneword = currentwords;
    chinaright = parseInt(chinaright) + parseInt(currentwords.length);
    wordright++;
    updateChineseStats();
    pos++;
    // 本课逐词记账（typecourse.js：本课进度条 + 「我的进度」）
    if (window.TC && window.TC.wordDone) {
        try { window.TC.wordDone(doneword, pos, wordscount); } catch (e) { }
    }
    $('#InputWord').val('');
    $('#InputMirror').html('');
    if (pos >= wordscount) {
        // 整课打完 → 本课通过、自动进下一课；没有下一课时照旧在本课循环
        if (window.TC && window.TC.courseEnd) {
            var moved = false;
            try { moved = window.TC.courseEnd(); } catch (e) { moved = false; }
            if (moved) {
                try { $.cookie('reliveType' + nidsave + 'Cn', null); } catch (e) { } // 清掉续打位置
                return;
            }
        }
        pos = 0;
    }
    currentwords = wordslist[pos];
    showwords();
    $('#msg').html('');
    var relive = pos;
    var ckname = 'reliveType' + nidsave + 'Cn';
    $.cookie(ckname, relive, { expires: 1 });
    keycount = 0;
}

//输入词语响应
var mirComposing = false; // 输入法组词中（拼音未上屏）
var mirAdvanceTimer = null; // 输对后延时切词的定时器（0.5 秒，让学生看清结果）
function renderMirror(pinyinMode) {
    var iword = $.trim($('#InputWord').val());
    var html = '';
    for (var j = 0; j < iword.length; j++) {
        var ch = iword.substr(j, 1);
        if (pinyinMode || !/[\u4e00-\u9fff]/.test(ch)) {
            // 拼音字母（未上屏）：灰色
            html += '<span style="color:#94a3b8">' + ch + '</span>';
        } else if (ch == currentwords.substr(j, 1)) {
            html += '<span style="color:#16a34a">' + ch + '</span>';   // 对：绿
        } else {
            html += '<span style="color:#dc2626">' + ch + '</span>';   // 错：红
        }
    }
    $('#InputMirror').html(html);
}

//输入词语响应
function typingwords() {
    if (mirComposing) { renderMirror(true); return; }   // 组词中不打断，只渲染
    var iword = $.trim($('#InputWord').val());
    var ln = iword.length;
    var crln = currentwords.length;
    var right = 0;

    if (ln > 0) {
        for (var j = 0; j < ln; j++) {
            var chword = iword.substr(j, 1);
            var crword = currentwords.substr(j, 1);
            if (chword == crword)
                right++;
        }
        // 输入与词语完全一致 → 先渲染结果（对绿错红），等 0.5 秒让学生看清再切下一个词。
        // 原 keycount>right 门槛（防未用输入法）在真实输入法下统计不准（组词按键不触发
        // 输入框 keyup），经常拦住已输对的词；粘贴/拖入已被页面禁用，故移除该门槛。
        // mirAdvanceTimer 防止 keyup/compositionend 连续触发导致重复调度。
        if (right == crln) {
            keycount = 0;
            renderMirror(false);
            showapple(); //显示苹果
            if (!mirAdvanceTimer) {
                mirAdvanceTimer = setTimeout(function () {
                    mirAdvanceTimer = null;
                    advanceWord();
                }, 200);
            }
            return;
        }
        renderMirror(false);
        showapple(); //显示苹果
    } else {
        renderMirror(false);
    }
}

//显示要打的词语
function showwords() {
    $('#Typechinese').html(currentwords); //显示词语
    var tip = trans(currentwords);

    $('#Typepingyin').html(tip); //显示拼音
    $('#InputWord').html("");
}
//显示苹果数
function showapple() {
    var appleone = "<img alt='' src='../images/apple.gif' />";
    var applehtm = "";
    if (chinaright > 0) {
        for (var k = 0; k < chinaright; k++) {
            applehtm = applehtm + appleone;
        }
    }
    $('#apples').html(applehtm);
}

//刷新顶部「正确（词）」「速度」及旧版成绩元素
function updateChineseStats() {
    if (chinaright > 0 && lastsecond > 0) {
        currspeed = Math.round(parseInt(chinaright) * 60 / lastsecond);
    }
    $('#oldspd').text(currspeed);
    $('#tbRightStat').text(wordright);
    $('#tbSpeedStat').text(currspeed);
}

//自动保存成绩
function SaveMspd() {
    if (chinaright > 0) {
        var rightnow = chinaright;
        chinaright = 0; //自动保存后，清空获得得苹果数
        var wordspeed = parseInt(rightnow) * 60 / lastsecond;
        lastsecond = 0; //读秒清零
        apples = parseInt(apples) + parseInt(rightnow);
        var saveurl = "SaveChinese.ashx?Apples=" + parseInt(rightnow) + "&Speed=" + parseInt(wordspeed);

        $.ajax({
            type: "Get",
            url: saveurl,
            dataType: "html",
            success: function (data) {
                var total = parseInt(data);
                if (total > 0) {
                    $('#totalapples').html("🍎 累计：" + total + " 个");
                }
                $('#apples').html("");
            }
        });
    }
}

function passsecond() {
    lastsecond++; //秒计时
    if (chinaright > 0 && lastsecond > 20) {
        SaveMspd(); //如果收集到苹果且打字时间大于20秒，才自动保存；
    }
    if (lastsecond > 20)
        lastsecond = 0;
    updateChineseStats();
    window.setTimeout("passsecond()", 1000); //秒定时
}

//页面关闭或跳转前强制保存未保存的数据
$(window).on('beforeunload', function () {
    if (chinaright > 0 && lastsecond > 3) {
        var rightnow = chinaright;
        var wordspeed = parseInt(rightnow) * 60 / lastsecond;
        apples = parseInt(apples) + parseInt(rightnow);
        var saveurl = "SaveChinese.ashx?Apples=" + parseInt(rightnow) + "&Speed=" + parseInt(wordspeed);
        $.ajax({
            type: "Get",
            url: saveurl,
            dataType: "html",
            async: false //同步请求，确保在页面关闭前发送完成
        });
        chinaright = 0;
    }
});