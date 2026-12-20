var AntiCheatConfig = {
    minMinutes: 1,
    minLetters: 50,
    minAccuracy: 80,
    maxSpeed: 50
};

var wordKeyObj;
var oldwordKeyObj;
var downKeyWord;
var downKeyObj;
var picWord = "keycom2.gif";
var picKey = "keycom.gif";
var picErr = "";
var wordright = 0;
var letterright = 0;
var lettercount = 0;
var letterwrong = 0;
var lastsecond = 0;
var lastminute = 0;
var eposition = 0;
var eidold = 0;
var savecount = 1;
var oldmspd = 2;
var realsc = 0;
var pid = "0";
var pword = "";
var pmeaning = "";
var mspd = 0;
var mysnum = "1";
var ewords;
var emeanings;
var ecounts = 0;
var mcounts = 0;
var enext = 0;
var rnd = 0;
var order = 0;
var wordBankRound = false;
var wordBankFinished = false;
var TypeWord = "";
var TypeLengh = 0;
var docurl = document.URL;
var ipurl = docurl.substring(0, docurl.lastIndexOf("/"));
var victoryshow = 0;
var allminute = 0;
var sessintime = sessionStorage.getItem('fingertime');
if (sessintime != null && sessintime != "") {
    allminute = parseInt(sessintime);
    $('#msg').html("累计打字时间：" + allminute + "分钟");
}

var elevel = $('#levelselect').val();
NewWords();

var handshow = true;
if (handshow) {
    $('#keyhand').show();
    $('#keyboard').hide();
}
function nextword() {
    if (ewords != null) {
        if (wordBankRound) {
            if (wordBankFinished) return;
            if (enext >= ecounts) {
                finishWordBankRound();
                return;
            }
            pword = ewords[enext];
            pmeaning = emeanings[enext];
            if (typeof window.onWordBankProgress === 'function') {
                try { window.onWordBankProgress(enext, ecounts); } catch (e) { }
            }
        }
        else if (order == 0) {
            GetRandom(ecounts - 1);
            pword = ewords[rnd];
            pmeaning = emeanings[rnd];
        }
        else {
            if (enext == ecounts) {
                enext = 0;
            }
            pword = ewords[enext];
            pmeaning = emeanings[enext];
        }
        pword = pword.replace(/</g, "&lt;");
        $('#TextWord').html(pword);
        if (typeof autoPlay === 'function') {
            autoPlay(0, pword);
        }
        var changemeaning = GetMeaning(pmeaning);
        $('#Meanword').html(changemeaning);
        TypeWord = pword;
        TypeLengh = TypeWord.length;
        eposition = 0;
        var ktk = TypeWord.substr(eposition, 1);
        var dkObj = "key" + ktk.toUpperCase();
        showKey(dkObj);

    }
}

document.onkeydown = function (event) {
    e = event ? event : (window.event ? window.event : null);
    if (e.keyCode == 13) {
        return false;
    }
}
passsecond();

function changelevel() {
    if (window.__enBankMode === 'bank') return;
    lastsecond = 0;
    elevel = $('#levelselect').val();
    NewWords();
}

function finishWordBankRound() {
    wordBankFinished = true;
    TypeWord = "";
    TypeLengh = 0;
    eposition = 0;
    $('#TextWord').html('');
    $('#Meanword').html('');
    if (typeof window.onWordBankRoundComplete === 'function') {
        try { window.onWordBankRoundComplete(); } catch (e) { }
    }
}

// 词库跟打：按词表顺序逐词出题，一轮结束由页面显示「再来一轮」
window.startWordBankRound = function (words, meanings) {
    if (!words || !words.length) return;
    wordBankRound = true;
    wordBankFinished = false;
    order = 1;
    enext = 0;
    ewords = words.slice(0);
    emeanings = (meanings || []).slice(0);
    while (emeanings.length < ewords.length) emeanings.push("");
    ecounts = ewords.length;
    $('#InputWord').prop('disabled', false).val('').focus();
    nextword();
};

window.stopWordBankRound = function () {
    wordBankRound = false;
    wordBankFinished = false;
    order = 0;
    ewords = null;
    emeanings = null;
    ecounts = 0;
    enext = 0;
    TypeWord = "";
    TypeLengh = 0;
    eposition = 0;
    $('#TextWord').html('');
    $('#Meanword').html('');
};

function passsecond() {
    if (victoryshow < 0)
        $('#victory').hide();
    else
        victoryshow--;
    lastsecond++;
    $('#lspd').html("字母速度：" + (letterright / lastsecond).toFixed(2) + "个/秒");
    $('#lsec').html("流失时间：" + lastsecond + "秒");
    lastminute = lastsecond / 60;

    var progressMsg = "累计打字时间：" + allminute + "分钟";
    if (allminute < AntiCheatConfig.minMinutes && lettercount < AntiCheatConfig.minLetters) {
        progressMsg += "（需至少" + AntiCheatConfig.minMinutes + "分钟或" + AntiCheatConfig.minLetters + "个字才可保存）";
    }
    $('#timemsg').html(progressMsg);

    if (lastminute / savecount == 1) {
        savecount++;
        mspd = (wordright / lastminute).toFixed(2);
        $('#wspd').html("单词速度：" + mspd + "个/分");
        mysnum = $('#snum').html();

        if (mspd > oldmspd) {
            realsc++;
            oldmspd = mspd;
            SaveMspd();
            $('#victory').show();
            victoryshow = 3;
        }
        else {
            var hintMsg = "比刚才的速度低!<br/>系统不自动保存";
            if (allminute < AntiCheatConfig.minMinutes && lettercount < AntiCheatConfig.minLetters) {
                hintMsg = "未达到保存要求，请继续练习！";
            }
            $('#msg').html(hintMsg);
        }
        if (wordright > 3) {
            allminute++;
            sessionStorage.setItem('fingertime', allminute);
        }
    }
    if (lettercount == 0)
        lastsecond = 0;
    var remainSecond = savecount * 60 - lastsecond;
    if (remainSecond < 0) remainSecond = 0;
    $('#tbCountdown').text(remainSecond + " 秒");
    $('#tbRecordTip').html("记录规则：满 " + AntiCheatConfig.minMinutes + " 分钟或累计 " + AntiCheatConfig.minLetters
        + " 个字母、正确率 ≥" + AntiCheatConfig.minAccuracy + "% 才会记录成绩（每满 1 分钟结算一次）；当前已打 <b>"
        + lettercount + "</b> 个字母。");
    window.setTimeout(passsecond, 1000);
}

function voice() {
}

$('#InputWord').keyup(function () {
    var iword = $(this).val();
    var il = iword.length;
    var tl = TypeWord.length;
    eposition = il;
    if (il > tl) {
        $(this).val(iword.substring(0, il - 1));
    }
    else {
        if (TypeWord == iword) {
            wordright++;
            enext++;
            lettercount = lettercount + il;
            letterright = lettercount - letterwrong;
            var rightrank = 0;
            if (lettercount > 0)
                rightrank = letterright * 100 / lettercount;
            $('#lrpe').html("正确率：" + rightrank.toFixed(2) + "%");
            $('#lnum').html("字母数：" + lettercount);
            $('#lrig').html("正确数：" + letterright);
            $('#lwrg').html("错误数：" + letterwrong);
            $('#wnum').html("单词数：" + wordright);
            nextword();
            $(this).val("");
            voice();
            if (handshow) {
                $('#keyhand').hide();
                $('#keyboard').show();
            }
            handshow = false;
        }
        else {
            var redword = "";
            var iright = 0;
            for (var i = 0; i < il; i++) {
                var twd = TypeWord.substr(i, 1);
                var shtwd = twd;

                if (iword.substr(i, 1) == twd) {
                    iright = i;
                    redword = redword + shtwd;
                }
                else {
                    letterwrong++;
                    redword = redword + '<span class=\"wrongchar\">' + shtwd + '</span>';
                }
            }
            $('#TextWord').html(redword + TypeWord.substr(il, TypeLengh));
        }
        presskey();
    }
});

function presskey() {
    var e = window.event || arguments.callee.caller.arguments[0];
    if (!e) return;
    var k = e.keyCode || e.which;

    downKeyWord = String.fromCharCode(k);
    if (downKeyWord != "") {
        var keytokey = TypeWord.substr(eposition, 1);
        downKeyObj = "key" + keytokey.toUpperCase();
        showKey(downKeyObj);
    }
}

function showKey(wordKeyObj) {
    if (!wordKeyObj) return;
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

function NewWords() {
    var geturl = ipurl + "/FingerHandler.ashx?MyElevel=" + elevel;
    $.ajax({
        type: "Get",
        url: geturl,
        dataType: "html",
        success: function (data) {
            if (window.__enBankMode === 'bank') return;
            if (data != "") {
                var strwd = data.split("==");
                var ew = strwd[0];
                var em = strwd[1];
                ewords = ew.split("|");
                emeanings = em.split("|");
                ecounts = ewords.length;
                mcounts = emeanings.length;
                if (ecounts > 0) {
                    $('#weid').html("单词数" + ecounts + " 意义数" + mcounts);
                    $('#timemsg').html("每过1分钟自动保存<br/>达到最低要求的成绩!");
                    $('#InputWord')[0].focus();
                    enext = 0;
                    nextword();
                }
                else {
                    $('#Meanword').html("找不到该级别单词！");
                }
            }
        },
        error: function (xhr, status, error) {
            $('#Meanword').html("加载单词失败：" + error);
        }
    });
}

function SaveMspd() {
    var saveurl = ipurl + "/SaveHandler.ashx";
    var formData = new FormData();
    formData.append('mspd', mspd);
    formData.append('lettercount', lettercount);
    formData.append('letterright', letterright);
    formData.append('lastminute', lastminute.toFixed(2));
    formData.append('allminute', allminute);
    $.ajax({
        url: saveurl,
        type: 'POST',
        cache: false,
        data: formData,
        processData: false,
        contentType: false,
        success: function (res) {
            if (res > 0) {
                $('#msg').html("我的最快速度：" + mspd + "个/分<br/>" + "自动保存：" + realsc + "次");
            }
            else if (res == -1) {
                $('#msg').html("未达到保存要求！（需至少1分钟或50个字）");
            }
            else if (res == -2) {
                $('#msg').html("正确率过低，不保存！（需至少80%）");
            }
            else if (res == -3) {
                $('#msg').html("正确率过低，不保存！（需至少80%）");
            }
            else {
                if (mysnum != "")
                    $('#msg').html("自动保存无效，成绩比原来低！");
            }
        },
        error: function (xhr, status, error) {
            $('#msg').html("保存失败：" + error);
        }
    });
}

function GetRandom(n) {
    rnd = Math.floor(Math.random() * (n + 1));
}

function GetMeaning(meaning) {
    $('#tempdiv').html(meaning);
    return $('#tempdiv').text();
}