var wenzhi = $('#Tcontent').text().replace(/\s+/g, '').replace(/[\u200B-\u200F\uFEFF\u00AD\u2060]/g, '');
var wln = wenzhi.length;
var typestart = 0;
var myspeed = 0;
var spendtime=0;
var rightsave = 0;
var check = 0;
var oldln = 0;
var lmm = 6; //限制一次性输入汉字的长度
var limitmsg = "你不可以一次输入超过" + lmm + "个汉字的长句子！";
//文章打字计时：0 表示不限时（打完即保存），>0 表示到达该秒数自动结束并保存成绩
var typeLimitSeconds = (typeof typeLimitSeconds !== 'undefined' && parseInt(typeLimitSeconds, 10) > 0) ? parseInt(typeLimitSeconds, 10) : 0;
var isSavingScore = 0;//防止重复保存


// 防作弊：连续相同标点计数
var lastChar = '';
var samePunctCount = 0;
// 定义标点符号集合（可自行扩展）
var punctuation = /[，。！？；：""''（）【】、~·！@#￥%……&*（）——+{}|：“”‘’《》？；‘’、…,.!?;:'"<>[\]\\/`~]/;

$('#InputText')[0].focus();
//初始化：显示第一个字的拼音提示
if (wln > 0 && typeof trans === 'function') {
    var firstword = wenzhi.substr(0, 1);
    $('#Textpy').val(trans(firstword));
}
//IME输入法兼容：跟踪组合状态和按键码
var isComposing = false;
var lastKeyCode = 0;
$('#InputText').on('compositionstart', function () {
    isComposing = true;
});
$('#InputText').on('compositionend', function () {
    isComposing = false;
    processInput(0); //输入法确认后处理，keyCode传0（非空格键语义）
});
$('#InputText').on('keydown', function (event) {
    lastKeyCode = event.which || event.keyCode;
});
//使用input事件替代keyup，确保IME输入法提交汉字后可靠触发
$('#InputText').on('input', function () {
    if (!isComposing) {
        processInput(lastKeyCode);
    }
});
function processInput(keyCode) {
    var strtxt = $('#InputText').val();
    strtxt = strtxt.replace(/[a-zA-Z\s]/g, '');
    //console.log(strtxt);
    var ln = strtxt.length;

  // ====================== 防作弊：连续相同标点检测 ======================
    if (ln > 0) {
        var currentChar = strtxt.slice(-1); // 获取最后输入的一个字符
        // 判断是否为标点
        if (punctuation.test(currentChar)) {
            if (currentChar === lastChar) {
                samePunctCount++;
            } else {
                samePunctCount = 1;
                lastChar = currentChar;
            }
            // 连续相同标点 ≥5 个，直接禁止输入
            if (samePunctCount >= 5) {
                $('#InputText').val(strtxt.substr(0, ln - 1)); // 移除最后一个违规字符
                $('#Labelmsg').html("不要长按标点符号！").css("color", "red");
                $('#InputText').blur(); // 失去焦点，无法继续输入
                return;
            }
        } else {
            // 输入的不是标点，重置计数
            samePunctCount = 0;
            lastChar = currentChar;
        }
    }
    // ====================================================================

    if (ln - oldln > lmm) {
        $('#InputText').val(strtxt.substr(0, oldln));
        $('#Labelmsg').html(limitmsg);
    }
    else {
        if (ln > 0) {
            if (ln < wln) {
                var nextword = wenzhi.substr(ln, 1);
                var pingyistr = typeof trans === 'function' ? trans(nextword) : '';
                //var wbstr = trans_wb(nextword);
                $('#Textpy').val(pingyistr);
                //$('#Textwb').val(wbstr);
            }
            typestart = 1;
            checktype(strtxt, keyCode);
            $('#Labelmsg').html("");
            //console.log(ln,wln);
            if (ln == wln ) {
                if(typestart == 1){
                    SaveMspd(); //打完就自动保存，并刷新页面
                }
            }

        }
    }
}

function checktype(s,key) {
    var ln = s.length;
    var right = 0;
    var wrong = 0;
    var colorword = "";
    for (var i = 0; i < ln; i++) {
        var inword = s.substr(i, 1);
        var tpword = wenzhi.substr(i, 1);
        if (inword == tpword) {
            colorword += "<span class='truechar'>" + tpword + "</span>";
            right++;
        }
        else{
            if(key == 32){
                colorword += "<span class='falsechar'>" + tpword + "</span>";
                wrong++;
            }
            else{
                colorword += "<span class='typechar'>" + tpword + "</span>";
            }
        }
    }
    oldln = ln;
    rightsave = right;
    check = right - wrong;
    $('#Text4').val(rightsave);
    var showhtml = colorword + wenzhi.substr(ln, wln - ln);
    $('#Tcontent').html(showhtml);
}
//倒计时显示
function updateCountdown() {
    var el = $('#Textcount');
    if (!el || el.length === 0) return;
    if (typeLimitSeconds <= 0) {
        el.val('不限');
        return;
    }
    var left = typeLimitSeconds - spendtime;
    if (left < 0) left = 0;
    el.val(left + '秒');
}
updateCountdown();
lefttime();
function lefttime() {
    if (typestart == 1) {
        spendtime++;
        myspeed = parseInt((check * 60) / spendtime);
        var speeder = myspeed + "字/分";
        if (rightsave > 2) {
            $('#Text6').val(speeder);
        }
        updateCountdown();
        //到达规定时长：自动结束打字、计算速度并保存成绩
        if (typeLimitSeconds > 0 && spendtime >= typeLimitSeconds) {
            if (rightsave > 0) {
                SaveMspd();
            }
            return;
        }
    }
    window.setTimeout("lefttime()", 1000);
}
//自动保存成绩
function SaveMspd() {
    if (isSavingScore == 1) {
        return;
    }
    isSavingScore = 1;
    typestart = 0;
    var Ptid = $('#LTid').html();
    // 防御性检查：确保 Ptid 有效
    if (!Ptid || Ptid == "undefined" || Ptid.trim() === "") {
        $('#Labelmsg').html("页面加载未完成，请稍后重试。");
        isSavingScore = 0;
        return;
    }
    if (check < -10) {
        alert("刷屏无效！");
        window.location.reload();
    }
    else {
        var Ts = myspeed;
        var docurl = window.location.href;
        var ipurl = docurl.substr(0, docurl.lastIndexOf("/"));
        var saveurl = ipurl + "/Savetype.ashx?Ptid=" + Ptid + "&Ts=" + Ts;        
        var formData = new FormData();
        formData.append('Ts', Ts);

        var msg = "你的打字速度为：" + getrecommend(Ts) + "自动保存成绩成功！";
        var error = "同班只能使用一个账号在本电脑上打字，本次成绩无效！";

        $.ajax({
            url: saveurl,
            type: 'POST',
            cache: false,
            data: formData,
            processData: false,
            contentType: false
        }).done(function (data) {
            var res = data.toString();
                switch (res) {
                    case "-1":
                        alert("保存失败！");
                        window.location.reload();
                        break;
                    case "-2":
                        alert(error);
                        window.location.reload();
                        break;
                    default:
                        alert(msg);
                        window.location.reload();
                        break;
                }
                $('#InputText').val("");
                rightsave = 0;
                oldright = 0;
                oldcolorword = "";
        });

        right = 0;
    }
}

// 页面加载时显示第一个字的拼音提示
if (wln > 0) {
    var firstword = wenzhi.substr(0, 1);
    var firstpy = trans(firstword);
    $('#Textpy').val(firstpy);
}

function getrecommend(spd) {
    var recommend = "";

    if (spd < 10) {
        recommend = "嫩芽1级，还要加油哦！";
    }
    if (spd > 10 && spd < 20) {
        recommend = "青虫2级，还要加油哦！";
    }
    if (spd > 20 && spd < 30) {
        recommend = "菜鸟3级，还要加油哦！";
    }
    if (spd > 30 && spd < 40) {
        recommend = "老鸟4级，继续努力！";
    }
    if (spd > 40 && spd < 60) {
        recommend = "大虾5级，很不错了！";
    }
    if (spd > 60 && spd < 80) {
        recommend = "名士6级，可以独步天下了！";
    }
    if (spd > 80 && spd < 100) {
        recommend = "大师7级，可以招徒授艺了！";
    }
    if (spd > 120 && spd < 160) {
        recommend = "宗师8级，可以开宗立派了！";
    }
    if (spd > 160) {
        recommend = "神人9级，宇宙无敌高高手！";
    }
    var rmsg = spd.toString() + "字/分 " + recommend;
    return rmsg;
}