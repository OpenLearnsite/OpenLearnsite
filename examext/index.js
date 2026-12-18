// JavaScript source code
$(function () {
    var $examquarr = new Array(); //习题数组，全局
    var $exammode = "legacy"; //在线测试取题来源：legacy=旧xztquesdb，bank=平台题库ExamQuestion
    var $examsubmitted = false; //在线测试是否已交卷（交卷后禁止修改）
    var $anamode = "legacy"; //试卷分析取题来源：legacy=旧xztquesdb，bank=平台题库ExamQuestion
    var $examscores = {}; //当前打开试卷的逐题分值 {"题号":分值}
    var $examqutotal = 0; //当前打开试卷的题数（未设置分值的题不计分，可用「全部均分」批量设置）
    var $runmsg = "";
    $('[data-toggle="tooltip"]').tooltip();    //$("[data-toggle='popover']").popover();

    //========================================================================================
    //模块1，初始菜单-自主复习点击事件
    $(document).on("click", "#stmodefx", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stfree/stfreeloadall.ashx", type: "Post", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $runmsg = "读取习题库出错：" + jqXHR.status;
                $("#runarea").html($runmsg); proruntip($runmsg); return false;
            },
            success: function (data) {
                var $tjson = $.parseJSON(data);
                switch ($tjson.Stat) {
                    case "ok":
                        if ($tjson.results == "zero") {
                            $runmsg = "当前习题库暂无可用习题，请联系任课老师确认！";
                            $("#runarea").html($runmsg);
                            proruntip($runmsg); return false;
                        }
                        if ($examquarr.length > 0) { $examquarr.splice(0, $examquarr.length); }
                        var $qulen = $tjson.results.length;
                        for (i = 0; i < $qulen; i++) {
                            var $qo = $.parseJSON($tjson.results[i].qo);
                            var $qm = "" + $tjson.results[i].qm;
                            var $item = {
                                id: "" + $tjson.results[i].id, type: $qm,
                                diff: "" + $tjson.results[i].qd, qu: $tjson.results[i].qu,
                                opts: [], blanks: [], drag: null,
                                blankCount: parseInt($tjson.results[i].qb, 10), ans: ""
                            };
                            if (isNaN($item.blankCount)) { $item.blankCount = 0; }
                            if ($qm == "9") { $item.blanks = ($qo && $qo.Blanks) ? $qo.Blanks : []; }
                            else if ($qm == "15") { $item.drag = $qo || { TargetImage: "", Items: [], Hotspots: [] }; }
                            else { $item.opts = $qo || []; }
                            $examquarr[i] = $item;
                        }
                        loadtestarea();
                        break;
                    case "dberror": $runmsg = "读取习题库出错！"; proruntip($runmsg); break;
                    case "Error": $runmsg = "读取习题库发生错误！"; proruntip($runmsg); break;
                    default: $runmsg = "读取习题库发生异常！"; proruntip($runmsg); break;
                }
            }
        })
    })

    //加载选择题操作界面
    function loadtestarea() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stfree/stfreetestui.htm", type: "get", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<div style='text-algin:center;margin:30px auto;font-size:20px;'>加载自主复习界面出错："
                    + jqXHR.status + "-" + errorThrown + "</div>");
            },
            success: function (data) {
                $("#runarea").html(data);
                var $htmstr =
                    ["<div class='btn-group'>",
                        "<button type='button' class='btn btn-primary dropdown-toggle' data-toggle='dropdown'>自主模式选择</button>",
                        "<div class='dropdown-menu'>",
                        "<button type='button' id='qxview' class='dropdown-item'>题库浏览复习</button>",
                        "<div class='dropdown-divider'></div>",
                        "<button type='button' id='qxall' class='dropdown-item'>题库遍历练习</button>",
                        "<div class='dropdown-divider'></div>",
                        "<button type='button' id='qxrand' class='dropdown-item'>题库随机测试</button>",
                        "<div class='dropdown-divider'></div>",
                        "<button type='button' id='quittohome' class='dropdown-item'>返回主菜单</button>",
                        "</div></div>"].join("");
                $(".xztprimenu button").css({ "visibility": "hidden" }).attr("disabled", true);
                $(".xztsecmenu").html($htmstr);
                $(".btn-fx,#freeansw input").attr("disabled", true); //习题未加载，禁用操作菜单
            }
        })
    }

    //返回主菜单 点击事件（离线、在线、教师）
    $(document).on("click", "#quittohome", function () {
        $(".xztprimenu button").css({ "visibility": "" }).attr("disabled", false);
        $(".xztsecmenu").html("请选择运行模式！");
        $("#runarea").html("");
    })

    //模块1，自主复习，题库浏览复习，点击事件，题号顺序，选项按录入顺序
    $(document).on("click", "#qxview", function () {
        var $freelist = "";
        for (var i = 1; i <= $examquarr.length; i++) {
            $freelist += "<div class='answ'>" + i + "</div>";
        }
        $("#freelist").html($freelist);
        $(".answ").each(function (i) {
            $(".answ").eq(i).attr("data-xz", "").attr("data-qn", i).attr("data-sn", 1234);
        });

        setofflineui(); //环境设置
        $("#qusumit").attr("data-mode", "V").attr("disabled", true) //浏览复习模式无须提交批改。
        $("#freemode").html($(this).text());
        //浏览复习模式需展示正确答案，按题号向服务端取答案（不判分、不记录）
        var $ids = [];
        for (var j = 0; j < $examquarr.length; j++) { $ids.push($examquarr[j].id); }
        $.ajax({
            url: "xexpand/stfree/stfreesubmit.ashx", type: "Post", data: { mode: "view", ids: $ids.join(",") },
            success: function (data) {
                var $r = $.parseJSON(data);
                if ($r.Stat == "ok") {
                    for (var k = 0; k < $r.results.length && k < $examquarr.length; k++) {
                        $examquarr[k].ans = $r.results[k].ans;
                    }
                }
                setnowq();  //定位首题
            },
            error: function () { setnowq(); }
        });
    })

    //模块1，自主复习，遍历练习，点击事件，随机乱序
    $(document).on("click", "#qxall", function () {
        var $freelist = "";
        for (var i = 1; i <= $examquarr.length; i++) { $freelist += "<div class='answ'>" + i + "</div>"; }
        $("#freelist").html($freelist);
        //随机乱序
        var $arrqx = new Array($examquarr.length);
        for (var i = 0; i < $examquarr.length; i++) {
            $arrqx[i] = new Array(3); $arrqx[i][0] = i; $arrqx[i][1] = Math.random(); $arrqx[i][2] = randsel();
        }
        $arrqx.sort(function (x, y) { return x[1] - y[1] });

        $(".answ").each(function (i) {
            $(".answ").eq(i).attr("data-xz", "").attr("data-qn", $arrqx[i][0]).attr("data-sn", $arrqx[i][2]);
        });

        //环境设置，定位首题
        setofflineui();
        $("#qusumit").attr("data-mode", "A").show(); //提交模式，A=all,R=random      
        $("#freemode").html($(this).text());
        setnowq();
    })

    //模块1，自主复习，随机X题 点击事件，乱序
    $(document).on("click", "#qxrand", function () {
        var $testset = 20; //默认随机数量
        if ($examquarr.length < $testset) {
            alert("当前题库数量未满足随机复习要求！！"); return false;//$testset = $examquarr.length;  //防题库数量不足。
        }
        var $testtime = 600; //默认练习倒计时时间，秒，值=数量*30
        //习题前台题号显示、后台实际编号
        var $freelist = "";
        for (var i = 1; i <= $testset; i++) {
            $freelist += "<div class='answ' data-xz='' data-qn='0' data-sn='-1'>" + i + "</div>";
        }
        $("#freelist").html($freelist);

        //乱序   所有习题数据
        var $arrqx = new Array($examquarr.length);
        for (var i = 0; i < $examquarr.length; i++) {
            $arrqx[i] = new Array(3); $arrqx[i][0] = i; $arrqx[i][1] = Math.random(); $arrqx[i][2] = randsel();
        }
        $arrqx.sort(function (x, y) { return x[1] - y[1] });

        //抽取默认随机数量
        $(".answ").each(function (i) {
            $(".answ").eq(i).attr("data-xz", "").attr("data-qn", $arrqx[i][0]).attr("data-sn", $arrqx[i][2]);
        });

        //环境设置，定位首题
        setofflineui();
        $("#qusumit").attr("data-mode", "R"); //提交模式，A=all,R=random
        $("#freemode").html($(this).text());
        setnowq();
        timeclock($testtime); //练习倒计时时间，秒
    })

    //环境设置
    function setofflineui() {
        $(".xztsecmenu button").attr("disabled", true).css("pointer-events", "none");
        $(".btn-fx,#freeansw, input").attr("disabled", false).css("pointer-events", "");
        $("#freecj").html("&nbsp;");
        $(".answ").eq(0).addClass("answin");
    }

    //批改点击事件，随机R须全部完成，所有习题A为全部或10整数倍
    //R:随机，否则为A:全部习题，V:复习浏览时禁用批改。
    $(document).on("click", "#qusumit", function () {
        if ($(".answok").length == 0) { $("#freecj").html("请认真完成练习后提交批改！！"); return false; }
        var $dmode = $(this).attr("data-mode");
        if ($dmode == "R") {
            if ($(".answok").length != $(".answ").length) { $("#freecj").html("还有未完成的习题！"); return false; };
        }
        else {
            if ($(".answok").length == $(".answ").length || ($(".answok").length % 10) == 0) { ; }
            else { $("#freecj").html("已完成：" + $(".answok").length); return false; }
        }
        submittest(); //批改递交
    })

    //批改递交，点击提交或计时结束自动提交（提交到服务端判分）
    function submittest() {
        clearTimeout(clockid);//停止倒计时
        $("#qutime").html("00:00");
        var $els = []; var $arr = [];
        $(".answok").each(function () {
            var $ti = parseInt($(this).attr("data-qn"), 10);
            if (!$examquarr[$ti]) { return; }
            $els.push(this);
            $arr.push({ id: $examquarr[$ti].id, a: "" + $(this).attr("data-xz") });
        })
        if ($arr.length == 0) { $("#freecj").html("请认真完成练习后提交批改！！"); return false; }
        $("#freecj").html("批改中，请稍候...");
        $.ajax({
            url: "xexpand/stfree/stfreesubmit.ashx", type: "Post", data: { ans: JSON.stringify($arr) },
            error: function () { $("#freecj").html("批改出错，请稍后重试！"); },
            success: function (data) {
                var $r = $.parseJSON(data);
                if ($r.Stat != "ok") { $("#freecj").html("批改发生异常！"); return false; }
                $(".answyn").removeClass("answyn");
                for (var i = 0; i < $r.results.length && i < $els.length; i++) {
                    var $ti2 = parseInt($($els[i]).attr("data-qn"), 10);
                    if ($examquarr[$ti2]) { $examquarr[$ti2].ans = $r.results[i].ans; }
                    if ($r.results[i].ok) { $($els[i]).addClass("answyn"); }
                }
                var $bfs = 100 * $(".answyn").length / $(".answ").length;
                $("#freecj").html("总题数：" + $(".answ").length
                    + "&nbsp;&nbsp;答题：" + $(".answok").length + "&nbsp;&nbsp;正确：" + $(".answyn").length
                    + "&nbsp;&nbsp;正确率(所有习题)：" + $bfs.toFixed(1) + " % &nbsp;&nbsp;");
                var $dmode = $("#qusumit").attr("data-mode");
                if ($dmode == "R") {
                    $("#qusumit").attr("disabled", true).css("pointer-events", "none");//随机R仅允许一次批改
                    if ($bfs < 60) { $("#freecj").append("<span class='testtip'> 错误率较高，请认真复习！</span>"); }
                }
                setnowq(); //批改后回显当前题的对错与参考答案
            }
        });
    }

    //题目列表单击点击事件，切换试题
    //列表选择
    $(document).on("click", ".answ", function () {
        if ($(this).hasClass("answin")) { return false; };
        $(this).addClass("answin").siblings().removeClass("answin");
        setnowq();
    })
    //上一题、下一题 点击事件
    $(document).on("click", "#quprev", function () {
        if ($(".answin").text() == 1) { return false; };
        $(".answin").removeClass("answin").prev().addClass("answin");
        setnowq();
    })
    $(document).on("click", "#qunext", function () {
        if ($(".answin").text() == $(".answ").length) { return false; };
        $(".answin").removeClass("answin").next().addClass("answin");
        setnowq();
    })

    //加载选中试题（按题型动态渲染作答区，判分由服务端 stfreesubmit.ashx 完成）
    function setnowq() {
        var $ti = parseInt($(".answin").attr("data-qn"), 10);
        var $t = $examquarr[$ti];
        $(".answtip").removeClass("answtip");
        $("#freeansw .answtip").remove();
        if (!$t) { return false; }
        $("#freequs").html($t.qu);
        $("#freeansw").html(renderAnswerArea($t));
        restoreAnswer($t, $(".answin").attr("data-xz"), "#freeansw");
        $("#freecj").html($(".answok").length + " / " + $(".answ").length);
        showanswtip($t, "#freeansw");
        if ($t.type == "15") { initDragAnswers("#freeansw", $t, "free"); }
    }

    //按题型生成作答区HTML：1单选 2多选 3判断 4填空 9多项填空 10下拉选择
    function renderAnswerArea(t) {
        var h = "";
        if (t.type == "1" || t.type == "2") {
            var $it = (t.type == "1") ? "radio" : "checkbox";
            for (var i = 0; i < t.opts.length; i++) {
                var o = t.opts[i];
                h += "<div class='alert-primary fopt' data-label='" + escattr(o.Label) + "'>"
                    + "<label><input type='" + $it + "' name='tbtn' value='" + escattr(o.Label) + "' /><span>"
                    + escattr(o.Label) + "： " + (o.Content == null ? "" : o.Content) + "</span></label></div>";
            }
            if (t.opts.length == 0) { h = "<div class='alert-warning'>该题暂无选项数据。</div>"; }
        } else if (t.type == "3") {
            h = "<div class='alert-primary fopt' data-label='对'><label><input type='radio' name='tbtn' value='对' /><span>对</span></label></div>"
              + "<div class='alert-primary fopt' data-label='错'><label><input type='radio' name='tbtn' value='错' /><span>错</span></label></div>";
        } else if (t.type == "10") {
            h = "<div class='alert-primary fopt'><select class='form-control'><option value=''>请选择...</option>";
            for (var j = 0; j < t.opts.length; j++) {
                var o2 = t.opts[j];
                h += "<option value='" + escattr(o2.Label) + "'>" + escattr(o2.Label) + "： " + (o2.Content == null ? "" : o2.Content) + "</option>";
            }
            h += "</select></div>";
        } else if (t.type == "4") {
            var n = t.blankCount; if (n < 1) { n = 1; }
            for (var k = 1; k <= n; k++) {
                h += "<div class='form-inline' style='margin:5px 0;'><label>空" + k + "：</label>"
                    + " <input type='text' class='form-control' style='width:240px;' /></div>";
            }
        } else if (t.type == "9") {
            for (var m = 0; m < t.blanks.length; m++) {
                var b = t.blanks[m];
                var lb = b.Label ? b.Label : ("空" + (m + 1));
                var ph = b.Placeholder ? b.Placeholder : "";
                h += "<div class='form-inline' style='margin:5px 0;'><label>" + escattr(lb) + "：</label>"
                    + " <input type='text' class='form-control' style='width:240px;' placeholder='" + escattr(ph) + "' /></div>";
            }
            if (t.blanks.length == 0) { h = "<div class='alert-warning'>该题暂无填空配置。</div>"; }
        } else if (t.type == "15") {
            h = renderDragArea(t);
        } else {
            h = "<div class='alert-warning'>该题型暂不支持自主复习。</div>";
        }
        return h;
    }

    //返回拖拽题素材图片地址（完整URL或站内绝对路径原样返回，否则按 uploads 目录补全）
    function qdragImgUrl(v) {
        if (!v) { return ""; }
        if (/^(https?:)?\/\//i.test(v) || v.charAt(0) === "/") { return v; }
        return "../webform/uploads/" + v;
    }

    //拖拽题文本转义（属性与内容共用）
    function qdragEsc(s) {
        return (s == null ? "" : ("" + s))
            .replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;").replace(/'/g, "&#39;");
    }

    //向上查找最近的指定 class 元素（拖拽题事件委托用）
    function qdragClosest(el, cls) {
        while (el && el !== document) {
            if (el.classList && el.classList.contains(cls)) { return el; }
            el = el.parentNode;
        }
        return null;
    }

    //渲染拖拽题作答区：背景图 + 热区 + 可拖拽素材池（答案不下发，仅渲染素材与热区）
    function renderDragArea(t) {
        var d = t.drag || {};
        var items = d.Items || [];
        var spots = d.Hotspots || [];
        var h = "<div class='drag-play'>";
        if (d.TargetImage) {
            h += "<div class='drag-play-zoom'>"
                + "<span>图片大小</span>"
                + "<button type='button' class='drag-play-zoom-btn' data-drag-zoom='-1' title='缩小'>−</button>"
                + "<span class='drag-play-zoom-val'>100%</span>"
                + "<button type='button' class='drag-play-zoom-btn' data-drag-zoom='1' title='放大'>＋</button>"
                + "<button type='button' class='drag-play-zoom-btn' data-drag-zoom='fit'>适应宽度</button>"
                + "<button type='button' class='drag-play-zoom-btn' data-drag-zoom='reset'>原图大小</button>"
                + "</div>";
        }
        //教师端设置了背景图显示比例（TargetScale）时，以此为初始缩放；未设置则由 qdragApplyZoom 按适应宽度自适应
        var scaleAttr = (typeof d.TargetScale === "number") ? " data-zoom='" + d.TargetScale + "'" : "";
        h += "<div class='drag-play-stage'><div class='drag-play-canvas'" + scaleAttr + ">";
        if (d.TargetImage) {
            h += "<img class='drag-play-img' src='" + qdragEsc(qdragImgUrl(d.TargetImage)) + "' alt='目标图' />";
            for (var k = 0; k < spots.length; k++) {
                var s = spots[k];
                h += "<div class='drag-play-hotspot' data-hotspot-idx='" + k + "'"
                    + " style='left:" + s.X + "%;top:" + s.Y + "%;width:" + s.W + "%;height:" + s.H + "%;'>"
                    + "<span class='drag-play-num'>" + (k + 1) + "</span>"
                    + "<div class='drag-play-drop'></div></div>";
            }
        } else {
            h += "<div class='alert-warning' style='margin:10px;'>该题暂无背景图数据。</div>";
        }
        h += "</div></div>";
        //素材显示顺序：按配置打乱，data-idx 保留原始下标以保证答案语义稳定
        var order = [];
        for (var i = 0; i < items.length; i++) { order.push(i); }
        if (d.RandomOrder !== false) { order.sort(function () { return Math.random() - 0.5; }); }
        h += "<div class='drag-play-pool'>";
        for (var j = 0; j < order.length; j++) {
            var idx = order[j]; var it = items[idx] || {};
            h += "<div class='drag-play-item' draggable='true' data-idx='" + idx + "'>"
                + (it.Type === "image"
                    ? "<img src='" + qdragEsc(qdragImgUrl(it.Value)) + "' alt='素材' />"
                    : "<span>" + qdragEsc(it.Value) + "</span>")
                + "</div>";
        }
        h += "</div>";
        h += "<div class='drag-play-hint'>请将下方素材拖到图上对应的位置，点击已放置的素材可退回</div>";
        h += "</div>";
        return h;
    }

    //拖拽作答后同步作答状态与计数（mode=bank 题库试卷 / 其它 自主复习）
    function qdragSync(t, box, winSel, okClass, mode) {
        var a = collectAnswer(t, box);
        var $w = $(winSel);
        if (a !== "") { $w.attr("data-xz", a).addClass(okClass); }
        else { $w.attr("data-xz", "").removeClass(okClass); }
        if (mode === "bank") { chlikthis(); }
        else { $("#freecj").html($(".answok").length + " / " + $(".answ").length); }
        if (t.ans) { showanswtip(t, box); }
    }

    //读取当前生效的缩放比例（data-zoom 为空或 fit 时按适应宽度换算）
    function qdragCurrentScale(area) {
        var canvas = area.querySelector(".drag-play-canvas");
        var stage = area.querySelector(".drag-play-stage");
        var img = canvas ? canvas.querySelector(".drag-play-img") : null;
        if (!canvas || !stage || !img || !img.naturalWidth) { return 1; }
        var raw = canvas.getAttribute("data-zoom");
        if (raw && raw !== "fit") {
            var v = parseFloat(raw);
            if (!isNaN(v)) { return v; }
        }
        var avail = stage.clientWidth;
        //小图保持 1:1（原图大小），大图缩到容器宽度
        return avail > 0 ? Math.min(1, avail / img.naturalWidth) : 1;
    }

    //按原图比例设置背景图显示宽度；热区为百分比定位，缩放后自动对齐
    function qdragApplyZoom(area) {
        if (!area) { return; }
        var canvas = area.querySelector(".drag-play-canvas");
        var stage = area.querySelector(".drag-play-stage");
        var img = canvas ? canvas.querySelector(".drag-play-img") : null;
        if (!canvas || !stage || !img) { return; }
        if (!img.complete || !img.naturalWidth) {
            //图片尚未解码完成，等加载后再算一次
            img.onload = function () { qdragApplyZoom(area); };
            return;
        }
        var scale = qdragCurrentScale(area);
        //向下取整，避免取整后比容器宽 1px 而出现多余滚动条
        canvas.style.width = Math.floor(img.naturalWidth * scale) + "px";
        var val = area.querySelector(".drag-play-zoom-val");
        if (val) { val.innerHTML = Math.round(scale * 100) + "%"; }
    }

    //绑定背景图缩放工具条（按钮走事件委托）
    function initDragZoom(area) {
        if (!area.querySelector(".drag-play-canvas .drag-play-img")) { return; }
        qdragApplyZoom(area);
        area.addEventListener("click", function (e) {
            var btn = qdragClosest(e.target, "drag-play-zoom-btn");
            if (!btn) { return; }
            e.preventDefault();
            var canvas = area.querySelector(".drag-play-canvas");
            var act = btn.getAttribute("data-drag-zoom");
            if (act === "fit") {
                canvas.removeAttribute("data-zoom"); //适应宽度：回到自动计算
            } else if (act === "reset") {
                canvas.setAttribute("data-zoom", "1"); //原图大小
            } else {
                var step = (act === "1") ? 0.1 : -0.1;
                var next = qdragCurrentScale(area) + step;
                canvas.setAttribute("data-zoom", String(Math.round(Math.max(0.1, Math.min(3, next)) * 100) / 100));
            }
            qdragApplyZoom(area);
        });
    }

    //窗口尺寸变化时，只重算处于「适应宽度」状态的作答区
    window.addEventListener("resize", function () {
        var areas = document.querySelectorAll(".drag-play");
        for (var i = 0; i < areas.length; i++) {
            var c = areas[i].querySelector(".drag-play-canvas");
            if (c && !c.getAttribute("data-zoom")) { qdragApplyZoom(areas[i]); }
        }
    });

    //初始化拖拽题作答交互（HTML5 拖放；一个热区只放一个素材，点击已放置素材退回素材池）
    function initDragAnswers(boxSel, t, mode) {
        var area = $(boxSel + " .drag-play")[0];
        if (!area || area.getAttribute("data-drag-ready") === "1") { return; }
        area.setAttribute("data-drag-ready", "1");
        if (mode === "bank" && $examsubmitted) { area.setAttribute("data-drag-locked", "1"); }
        var pool = area.querySelector(".drag-play-pool");
        var winSel = (mode === "bank") ? ".eanswin" : ".answin";
        var okClass = (mode === "bank") ? "eanswok" : "answok";
        var dragging = null;
        var hots = area.querySelectorAll(".drag-play-hotspot");

        area.addEventListener("dragstart", function (e) {
            var item = qdragClosest(e.target, "drag-play-item");
            if (!item || area.getAttribute("data-drag-locked") === "1") { return; }
            dragging = item;
            if (e.dataTransfer) {
                e.dataTransfer.effectAllowed = "move";
                e.dataTransfer.setData("text/plain", item.getAttribute("data-idx") || "");
            }
            item.classList.add("dragging");
        });

        area.addEventListener("dragend", function (e) {
            var item = qdragClosest(e.target, "drag-play-item");
            if (item) { item.classList.remove("dragging"); }
            dragging = null;
        });

        for (var i = 0; i < hots.length; i++) {
            (function (hs) {
                hs.addEventListener("dragover", function (e) {
                    e.preventDefault();
                    if (e.dataTransfer) { e.dataTransfer.dropEffect = "move"; }
                    hs.classList.add("over");
                });
                hs.addEventListener("dragleave", function () { hs.classList.remove("over"); });
                hs.addEventListener("drop", function (e) {
                    e.preventDefault(); hs.classList.remove("over");
                    if (!dragging || area.getAttribute("data-drag-locked") === "1") { return; }
                    var drop = hs.querySelector(".drag-play-drop");
                    if (!drop) { return; }
                    var existing = drop.querySelector(".drag-play-item");
                    if (existing && pool) { pool.appendChild(existing); }
                    drop.appendChild(dragging); dragging = null;
                    qdragSync(t, boxSel, winSel, okClass, mode);
                });
            })(hots[i]);
        }

        //点击已放置的素材退回素材池
        area.addEventListener("click", function (e) {
            if (area.getAttribute("data-drag-locked") === "1") { return; }
            var item = qdragClosest(e.target, "drag-play-item");
            if (!item || !pool || item.parentElement === pool) { return; }
            pool.appendChild(item);
            qdragSync(t, boxSel, winSel, okClass, mode);
        });

        //背景图按原图比例显示，并提供缩放按钮
        initDragZoom(area);
    }

    function escattr(s) { return (s == null ? "" : ("" + s)).replace(/"/g, "&quot;"); }

    //回收当前作答区答案（多选 A,C；填空/多项填空 值1|值2），box=作答区容器选择器
    function collectAnswer(t, box) {
        if (t.type == "1" || t.type == "3") {
            var v = $(box + " input[type=radio]:checked").val(); return v ? v : "";
        }
        if (t.type == "2") {
            var arr = [];
            $(box + " input[type=checkbox]:checked").each(function () { arr.push($(this).val()); });
            return arr.join(",");
        }
        if (t.type == "10") { var s = $(box + " select").val(); return s ? s : ""; }
        if (t.type == "4" || t.type == "9") {
            var arr2 = []; var has = false;
            $(box + " input[type=text]").each(function () {
                var v2 = $.trim($(this).val()); if (v2 !== "") { has = true; } arr2.push(v2);
            });
            return has ? arr2.join("|") : "";
        }
        if (t.type == "15") {
            //拖拽题：热区序号:素材下标;... （热区 1-based，素材下标对应下发 Items 的 0-based 下标）
            var pairs = [];
            $(box + " .drag-play-hotspot").each(function () {
                var hi = parseInt($(this).attr("data-hotspot-idx"), 10) + 1;
                var ii = parseInt($(this).find(".drag-play-drop .drag-play-item").first().attr("data-idx"), 10);
                if (!isNaN(ii)) { pairs.push(hi + ":" + ii); }
            });
            return pairs.length ? pairs.join(";") : "";
        }
        return "";
    }

    //回填已保存作答
    function restoreAnswer(t, xz, box) {
        if (!xz) { return; }
        if (t.type == "1" || t.type == "3") {
            $(box + " input[type=radio]").each(function () { if ($(this).val() == xz) { $(this).prop("checked", true); } });
        } else if (t.type == "2") {
            var parts = ("" + xz).split(",");
            $(box + " input[type=checkbox]").each(function () { if ($.inArray($(this).val(), parts) >= 0) { $(this).prop("checked", true); } });
        } else if (t.type == "10") { $(box + " select").val(xz); }
        else if (t.type == "4" || t.type == "9") {
            var b = ("" + xz).split("|");
            $(box + " input[type=text]").each(function (i) { $(this).val(b[i] == undefined ? "" : b[i]); });
        } else if (t.type == "15") {
            //按“热区序号:素材下标”回填素材到对应热区
            var pairs = ("" + xz).split(";");
            for (var p = 0; p < pairs.length; p++) {
                if (pairs[p] === "") { continue; }
                var kv = pairs[p].split(":");
                if (kv.length != 2) { continue; }
                var hi = parseInt(kv[0], 10); var ii = parseInt(kv[1], 10);
                if (isNaN(hi) || isNaN(ii)) { continue; }
                var $hs = $(box + " .drag-play-hotspot").eq(hi - 1);
                var $dp = $hs.find(".drag-play-drop");
                var $it = $hs.closest(".drag-play").find(".drag-play-item").filter(function () {
                    return parseInt($(this).attr("data-idx"), 10) === ii;
                }).first();
                if ($dp.length && $it.length) { $dp.append($it); }
            }
        }
    }

    //展示参考答案（浏览复习模式或批改后），选择题高亮正确项，其他题型回显答案文本
    function showanswtip(t, box) {
        $(box + " .fopt").removeClass("answtip");
        $(box + " .answtip").remove();
        if (!t || !t.ans) { return; }
        if (t.type == "1" || t.type == "2") {
            var parts = ("" + t.ans).split(",");
            $(box + " .fopt").each(function () {
                if ($.inArray($(this).attr("data-label"), parts) >= 0) { $(this).addClass("answtip"); }
            });
        } else {
            $(box).append("<div class='answtip'>参考答案：" + t.ans + "</div>");
        }
    }

    //作答区变更事件：同步当前题作答状态
    $(document).on("change", "#freeansw :input", function () {
        var $ti = parseInt($(".answin").attr("data-qn"), 10); var $t = $examquarr[$ti];
        if (!$t) { return false; }
        var $a = collectAnswer($t, "#freeansw");
        if ($a !== "") { $(".answin").attr("data-xz", $a).addClass("answok"); }
        else { $(".answin").attr("data-xz", "").removeClass("answok"); }
        $("#freecj").html($(".answok").length + " / " + $(".answ").length);
        if ($t.ans) { showanswtip($t, "#freeansw"); }
    })

    //选项双击处理 点击事件，自动切换下一题==单击+下一题
    $(document).on("dblclick", "#freeansw input[type=radio]", function () {
        $("#qunext").click();
    })

    //退出练习询问，共用模态窗口，confirm会中断计时器倒计时。
    $(document).on("click", "#quexit", function () {
        var $titile = "退出练习？"; var $okmode = 201;
        var $bodytxt = "确定退出练习？退出前请注意提交批改并了解练习正确率！";
        funxztmodal($titile, $bodytxt, $okmode);
    })

    //=================================================================================
    //模块2，初始菜单，学生在线==================================================================================
    $(document).on("click", "#stmodecs", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/loginck.ashx", type: "POST", data: { mode: "cs", r: $rnt }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("查询学生LearnSite平台登录状态出错：" + jqXHR.status + " ， " + errorThrown);
                $("#runarea").html("<p class='bg-warning perr'>查询学生LearnSite平台登录状态出错：" + jqXHR.status + " ， " + errorThrown);
                return false;
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                switch (tmpdata.Stat) {
                    case "slogin":
                        $("#logininfo").html(tmpdata.Snum + " " + tmpdata.Sname); funloadstmenu(); break;
                    case "nlogin":
                        var $titile = "用户未登录"; var $okmode = 101;
                        var $bodytxt = "学生在线学习要求登录LearnSite平台！";
                        $("#logininfo").html($titile); $(".xztsecmenu").html($bodytxt).show();
                        funxztmodal($titile, $bodytxt, $okmode);
                        break;
                    default: proruntip("ERROR:查询学生LearnSite平台登录状态出现异常！"); break;
                }
            }
        })
    })

    //模块2，学生在线菜单加载
    function funloadstmenu() {
        var $htmstr =
            ["<div class='btn-group'>",
                "<button type='button' class='btn btn-primary dropdown-toggle' data-toggle='dropdown'>学生在线学习</button>",
                "<div class='dropdown-menu'>",
                "<button type='button' id='stexamtest' class='dropdown-item'>在线测试</button>",
                "<div class='dropdown-divider'></div>",
                "<button type='button' id='stexamrand' class='dropdown-item'>随机练习</button>",
                "<div class='dropdown-divider'></div>",
                "<button type='button' id='stexamscore' class='dropdown-item'>数据浏览</button>",
                "<button type='button' id='stexamanalyse' class='dropdown-item'>单元分析</button>",
                "<div class='dropdown-divider'></div>",
                "<button type='button' id='quittohome' class='dropdown-item'>返回主菜单</button>",
                "</div></div>"].join("");
        $(".xztprimenu button").css({ "visibility": "hidden" }).attr("disabled", true);
        $(".xztsecmenu").html($htmstr);
        $("#runarea").html("");
    }

    //模块2，学生在线 在线测试 点击事件，读取可使用试卷信息
    $(document).on("click", "#stexamtest", function () {
        $("#runarea").html("<p class='perr'>请选择菜单操作").show();
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamloadlist.ashx", type: "POST", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载在线测试试卷列表出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "zero": proruntip("当前没有可练习试卷，请联系任课老师确认！"); break;
                    case "ok": //处理数据
                        var $appModal = ['<div><div id="examModal" class="modal fade">',
                            '<div class="modal-dialog" style="max-width:640px;"><div class="modal-content"><div class="modal-header">',
                            '<h5 class="modal-title">选择试卷</h5><button type="button" class="close" data-dismiss="modal">&times;</button></div>',
                            '<div class="modal-body">&nbsp;</div><div class="modal-footer"></div></div></div></div></div>'].join("");
                        $("#runarea").html($appModal);
                        var $tmpdb = ['<div style="width:580px; margin:10px auto;padding:10px; text-align:center;border: 1px #17A2B8 solid;">',
                            '<div style="min-height:50vh;margin-top:10px;text-align:left;font-size:12px; max-height:80vh;overflow-y:scroll;">',
                            '<table class=" table-hover table-condensed table" id="examlistul"><thead> <tr> <th>序</th><th>试卷标题</th>',
                            '<th style="width:80px;">单元</th><th>成绩</th><th>打开</th></tr></thead><tbody></tbody></table></div></div>'].join("");
                        $(".modal-body").html($tmpdb);
                        var $dataarr = $tmpdata.examdata.split("|");
                        for (var i = 0; i < $dataarr.length; i++) {
                            var $tmparr = $dataarr[i].split(","); // id, title, unit, re, cj |next 
                            var $examtxt = $tmparr[1];
                            var $examunit = $tmparr[2] == "0" ? "综合复习" : "第" + $tmparr[2] + "单元";
                            var $examrun = '<img class="stexamopenthis" title="打开/重刷" style="cursor:pointer;" data-eid="' + $tmparr[0] + '" src="css/open.png"/>'
                            if ($tmparr[4] * 1 > 0) {
                                $examrun = $tmparr[3] == "1" ? $examrun : String.fromCodePoint('0x2714');
                                if ($tmparr[5] == "2") $examrun = String.fromCodePoint('0x1F501');// 重做成绩
                            }
                            var $addinfo = ['<tr><td>' + (i + 1) + '</td><td>' + $examtxt + '</td>',
                            '<td>' + $examunit + '</td>', '<td >' + $tmparr[4] + '</td>',
                            '<td style="font-size:18px;">' + $examrun + '</td></tr>'].join("");
                            //允许回看答卷且有提交记录：标题后显示「看答题」
                            if ($tmparr[6] == "1" && $tmparr[5] * 1 > 0) {
                                $addinfo = $addinfo.replace($examtxt, $examtxt + " <a href='javascript:;' class='stexamreviewhis' data-eid='" + $tmparr[0] + "'>看答题</a>");
                            }
                            $("#examlistul").append($addinfo);
                        }
                        $("#examModal").modal({ backdrop: "static" });
                        break;
                    case "dberror": proruntip("读取试卷列表失败！"); break;
                    case "stlogin": alert("在线测试必须保持学生登录！"); location.reload(); break;
                    default: proruntip("读取在线测试试卷列表发生异常！！"); break;
                }
            }
        })
    })

    //模块2，学生在线 在线测试 点击事件 模态窗口试卷列表点击事件
    $(document).on("click", ".stexamopenthis", function () {
        stexamopen($(this).attr("data-eid"), $(this).attr("data-review") == "1");
    })

    //打开试卷（答题与回看共用）：$review=true 时加载完成后回填已保存作答与答案
    function stexamopen($openid, $review) {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamloadthis.ashx", type: "POST", data: { id: $openid, r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("读取试卷内容出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        //exsource：1=题库试卷（服务端判分），0=旧试卷（前端对照混淆答案）
                        $exammode = ($tmpdata.exsource == "1") ? "bank" : "legacy";
                        $examsubmitted = false;
                        $.ajax({
                            url: "xexpand/stexam/stexamrunui.htm", type: "GET", data: { r: $rnt }, async: false,
                            error: function (jqXHR, textStatus, errorThrown) {
                                proruntip("：加载在线测试界面文件出错：" + jqXHR.status + " ， " + errorThrown); return true;
                            },
                            success: function (data) {
                                $("#examModal").modal("hide");
                                $("body").removeClass("modal-open");//清理强制销毁模态窗口留下的问题 
                                $(".modal-backdrop").remove();
                                $("#runarea").html(['<div id="RunexamModal" class="modal fade">',
                                    '<div class="modal-dialog" style="max-width:1100px;">',
                                    '<div class="modal-content"><div class="modal-body">&nbsp;</div></div></div></div>'].join(""));
                                $("#RunexamModal .modal-body").html(data);//模态窗口加载考试框架
                                $("#RunexamModal").modal({ backdrop: "static" });
                                $("#stexamtitle").html("<div class='examuititle'>【" + $("#logininfo").html() + "】</div> "
                                    + "<div class='bg-info'>【" + $tmpdata.title + "】</div>").attr({
                                        "data-sum": $tmpdata.mysum, "data-id": $openid,
                                        "data-extime": $tmpdata.extime, "data-expro": $tmpdata.exminrpo,
                                        "data-showmode": (typeof $tmpdata.showmode == "undefined" ? "0" : ("" + $tmpdata.showmode)),
                                        "data-showanswer": (typeof $tmpdata.showanswer == "undefined" ? "1" : ("" + $tmpdata.showanswer)),
                                        "data-review": (typeof $tmpdata.review == "undefined" ? "0" : ("" + $tmpdata.review))
                                    });//examid=$openid

                                //试题列表
                                var $listarr = $tmpdata.examdata.split("|");
                                $("#stexamlist").html("");
                                //随机乱序
                                if ($listarr.length > 1) {
                                    var $arrqx = new Array($listarr.length);
                                    for (var i = 0; i < $listarr.length; i++) {
                                        $arrqx[i] = new Array(3); $arrqx[i][0] = $listarr[i];
                                        $arrqx[i][1] = ($tmpdata.exsort == 1 ? Math.random() : i); //随机比较值
                                        $arrqx[i][2] = ($tmpdata.exoption == 1 ? randsel() : 1234); //是否乱序
                                    }
                                    $arrqx.sort(function (x, y) { return x[1] - y[1] });
                                    for (var i = 0; i < $listarr.length; i++) {
                                        tmparr = $arrqx[i][0].split(":"); //$numlist += tmparr[0] + ",";
                                        $tmphtml = ['<span class="eansw" data-qn="' + tmparr[0]
                                            , '" data-sort="' + $arrqx[i][2],
                                            , '" data-xz="0',
                                            , '" id="tli' + tmparr[0] + '">' + (i + 1),
                                            '</span>'].join("");
                                        $("#stexamlist").append($tmphtml);
                                    }
                                }
                                else { proruntip("当前试卷未发现习题，请询任课老师！"); return false; }

                                //试卷试题
                                if ($tmpdata.results == "zero") {
                                    proruntip("当前试卷习题内容丢失，请询任课老师！"); return false;
                                }
                                if ($examquarr.length > 0) { $examquarr.splice(0, $examquarr.length); }
                                var $dejm = 0; var $thean = 0;
                                for (i = 0; i < $tmpdata.results.length; i++) {
                                    if ($exammode == "bank") {
                                        //题库试卷：按题型渲染，答案不下发，交卷由服务端判分
                                        var $qo = $.parseJSON($tmpdata.results[i].qo);
                                        var $qm = "" + $tmpdata.results[i].qm;
                                        var $item = {
                                            id: "" + $tmpdata.results[i].id, type: $qm,
                                            qu: $tmpdata.results[i].qu, opts: [], blanks: [], drag: null,
                                            blankCount: parseInt($tmpdata.results[i].qb, 10), ans: ""
                                        };
                                        if (isNaN($item.blankCount)) { $item.blankCount = 0; }
                                        if ($qm == "9") { $item.blanks = ($qo && $qo.Blanks) ? $qo.Blanks : []; }
                                        else if ($qm == "15") { $item.drag = $qo || { TargetImage: "", Items: [], Hotspots: [] }; }
                                        else { $item.opts = $qo || []; }
                                        $examquarr[i] = $item;
                                    }
                                    else {
                                        $examquarr[i] = new Array();
                                        $examquarr[i][0] = $tmpdata.results[i].qu;
                                        $examquarr[i][1] = $tmpdata.results[i].qa;
                                        $examquarr[i][2] = $tmpdata.results[i].qb;
                                        $examquarr[i][3] = $tmpdata.results[i].qc;
                                        $examquarr[i][4] = $tmpdata.results[i].qd;
                                        $thean = $tmpdata.results[i].qz * 1; $dejm = $thean % 10;
                                        $thean = (($thean - $dejm) / 10 - 67) / $dejm;
                                        $examquarr[i][5] = $thean;
                                        $examquarr[i][6] = $tmpdata.results[i].id;
                                        $examquarr[i][7] = $tmpdata.results[i].qm;
                                    }
                                }
                                $("#stexammsg").html("进度：0 / " + $(".eansw").length);
                                $("#divstexamansw :radio,#stexamprev,#stexamnext").attr("disabled", false);

                                var $testtime = $tmpdata.extime * 1; var $newtime = 0;
                                if ($testtime == 0) { $newtime = $(".eansw").length * 45; }
                                else if ($testtime / $(".eansw").length < 10) { $newtime = $(".eansw").length * 5; }
                                else if ($testtime / $(".eansw").length > 90) { $newtime = $(".eansw").length * 90; }
                                if ($newtime > 0) { $("#stexamtitle").attr("data-extime", $newtime); }
                                extimeclock($("#stexamtitle").attr("data-extime"));
                                $("#divstexambox").show();
                                $(".eansw").eq(0).click();
                                //回看答卷：按已保存的作答与答案标记，禁止再作答
                                if ($review) { stexamreviewload($openid); }
                            }
                        })
                        break;
                    case "Zero": proruntip("试卷数据不存在，请询老师！"); break;
                    case "stlogin": alert("在线测试必须学生登录！"); location.reload(); break
                }
            }
        })
    }

    //模块2，学生在线 在线测试列表「看答题」：回看已提交答卷（与答题共用打开流程）
    $(document).on("click", ".stexamreviewhis", function () {
        var $eid = $(this).attr("data-eid");
        if (!$eid) { return false; }
        $("#examModal").modal("hide");
        stexamopen($eid, true);
        return false;
    })

    //模块2，学生在线 回看答卷：读取已保存作答与答案并标记
    function stexamreviewload($eid) {
        var $rnt = new Date().getTime();
        $("#stexammsg").html("正在加载答卷，请稍候...");
        $.ajax({
            url: "xexpand/stexam/stexamsubmit.ashx", type: "POST",
            data: { mode: "bank", review: 1, examid: $eid, stsum: $("#stexamtitle").attr("data-sum"), r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载答卷出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $examsubmitted = true;
                        clearTimeout(clockid); clockid = -1;
                        $("#stexamtime").html("00:00"); $("#stexamsubmit").hide();
                        $("#divstexamansw :input").prop("disabled", true);
                        $(".danswsel").removeClass("danswsel");
                        applybankresults($tmpdata);
                        //准确率按分值加权（得分/满分），与交卷后的显示规则一致
                        var $scj = (typeof $tmpdata.score == "undefined" ? 0 : $tmpdata.score);
                        var $sfull = (typeof $tmpdata.full == "undefined" ? 100 : $tmpdata.full);
                        var $bs = ($sfull * 1 > 0) ? ($scj * 100 / $sfull) : 0;
                        $("#stexammsg").html(examresulttxt($tmpdata.total, $tmpdata.ok, $bs.toFixed(1), $scj, $sfull) + "（回看答卷）");
                        setstexamnow();
                        break;
                    case "noreview": proruntip("该试卷未开放回看答卷！"); break;
                    case "noanswer": proruntip("未找到本人该试卷的提交记录！"); break;
                    case "dberror": proruntip("加载答卷失败！"); break;
                    case "stlogin": alert("学生登录已退出，请重新登录！"); location.reload(); break;
                    default: proruntip("加载答卷发生异常！"); break;
                }
            }
        })
    }

    //模块2，学生在线 测试 题号点击
    $(document).on("click", "#stexamlist .eansw", function () {
        if ($(this).hasClass("eanswin")) { return false; }
        $(this).addClass("eanswin").siblings().removeClass("eanswin");
        setstexamnow();
    })

    //模块2，学生在线 测试 上一题、下一题 点击事件
    $(document).on("click", "#stexamprev", function () {
        if ($(".eanswin").html() == 1) { return false; };
        $(".eanswin").removeClass("eanswin").prev().addClass("eanswin");
        setstexamnow();
    })
    $(document).on("click", "#stexamnext", function () {
        if ($(".eanswin").html() == $(".eansw").length) { return false; };
        $(".eanswin").removeClass("eanswin").next().addClass("eanswin");
        setstexamnow();
    })

    //模块2，学生在线 测试 加载选中试题
    function setstexamnow() {
        if ($exammode == "bank") { setstexambanknow(); return; }
        var $ti = $(".eanswin").attr("data-qn"); var $tj = $(".eanswin").attr("data-xz");
        var $si = $(".eanswin").attr("data-sort"); var $notfind = true;
        $("#divstexamansw").html(legacyAnswHtml()); //恢复旧试卷四选项结构（题库试卷会覆盖该容器）
        for (var i = 0; i < $examquarr.length; i++) {
            if ($examquarr[i][6] == $ti) {
                $notfind = false;
                switch ($examquarr[i][7]) {
                    case "1": $("#divstexamansw :input").prop("type", "radio"); break;
                    case "2": $("#divstexamansw :input").prop("type", "checkbox"); break;
                }
                $("#divstexamqus").html($examquarr[i][0]);
                for (j = 1; j < 5; j++) {
                    $("#divstexamansw  input").eq(j - 1).next().html($examquarr[i][j]);
                    $("#divstexamansw  div").eq(j - 1).addClass("order-" + $si[j - 1]);
                }
                var $x = $tj;
                while ($x > 0) { $("#divstexamansw :input").eq(($x % 10) - 1).prop("checked", true); $x = parseInt($x / 10); }
                break;
            }
        }
        //防试卷生成后习题误删除处理
        $("#divstexamansw :input").prop("disabled", $notfind);
        if ($notfind) {
            var $errmsg = "<p class='bg-warning' style='text-align:center;'>当前试题内容丢失，请询任课教师！"
            $("#divstexamqus").html($errmsg + $errmsg + $errmsg);
            $("#divstexamansw :input").prop("checked", false).next().html("");
            $(".eanswin").addClass("eanswmiss");
        }
        //已交卷允许回顾或试题丢失，禁止修改
        $("#divstexamansw :input").prop("disabled", ($("#stexamtime").html() == "00:00") || $notfind);
    }

    //旧试卷四选项作答区结构（与 stexamrunui.htm 原结构一致）
    function legacyAnswHtml() {
        var h = "";
        for (var i = 1; i <= 4; i++) {
            h += "<div class='alert-primary'><label><input type='radio' name='tbtn' value='" + i + "' /><span></span></label></div>";
        }
        return h;
    }

    //题库试卷加载选中试题：按题型动态渲染作答区（答案不下发，交卷由服务端判分）
    function setstexambanknow() {
        var $ti = $(".eanswin").attr("data-qn"); var $notfind = true;
        for (var i = 0; i < $examquarr.length; i++) {
            var $t = $examquarr[i];
            if ($t && $t.id && ("" + $t.id) == ("" + $ti)) {
                $notfind = false;
                $("#divstexamqus").html($t.qu);
                $("#divstexamansw").html(renderAnswerArea($t));
                //未作答题目不载入 data-xz 占位值"0"，避免填空题被预填
                restoreAnswer($t, $(".eanswin").hasClass("eanswok") ? $(".eanswin").attr("data-xz") : "", "#divstexamansw");
                showanswtip($t, "#divstexamansw");
                if ($t.type == "15") { initDragAnswers("#divstexamansw", $t, "bank"); }
                break;
            }
        }
        if ($notfind) {
            var $errmsg = "<p class='bg-warning' style='text-align:center;'>当前试题内容丢失，请询任课教师！";
            $("#divstexamqus").html($errmsg + $errmsg + $errmsg);
            $("#divstexamansw").html("");
            $(".eanswin").addClass("eanswmiss");
        }
        if ($examsubmitted) { $("#divstexamansw :input").prop("disabled", true); }
    }

    //选项单击处理 点击事件（旧试卷数字编码作答；题库试卷由下方 change 事件处理）
    $(document).on("click", "#divstexambox :radio", function () {
        if ($exammode == "bank") { return; }
        $(".eanswin").addClass("eanswok").attr("data-xz", $(this).prop("value"));
        chlikthis();
    })
    $(document).on("click", "#divstexambox :checkbox", function () {
        if ($exammode == "bank") { return; }
        var $answval = 0;
        $("#divstexambox :checkbox").each(function (index) {
            $answval = $(this).prop("checked") ? ($answval * 10 + $(this).val() * 1) : $answval;
        })
        $(".eanswin").addClass("eanswok").attr("data-xz", $answval);
        if ($answval > 0) { $(".eanswin").addClass("eanswok"); }
        else { $(".eanswin").removeClass("eanswok"); }
        chlikthis();
    })

    //选项双击处理 点击事件，自动切换下一题==单击+下一题
    $(document).on("dblclick", "#divstexambox :radio", function () {
        if ($exammode == "bank") { $("#stexamnext").click(); return; }
        $(".eanswin").addClass("eanswok").attr("data-xz", $(this).prop("value"));
        chlikthis();
        $("#stexamnext").click(); //下一题//
    })

    //题库试卷作答区变更事件：同步当前题作答状态（多选 A,C；填空/多项填空 值1|值2）
    $(document).on("change", "#divstexamansw :input", function () {
        if ($exammode != "bank" || $examsubmitted) { return; }
        var $ti = $(".eanswin").attr("data-qn"); var $t = null;
        for (var i = 0; i < $examquarr.length; i++) {
            if ($examquarr[i] && $examquarr[i].id && ("" + $examquarr[i].id) == ("" + $ti)) { $t = $examquarr[i]; break; }
        }
        if (!$t) { return; }
        var $a = collectAnswer($t, "#divstexamansw");
        if ($a !== "") { $(".eanswin").attr("data-xz", $a).addClass("eanswok"); }
        else { $(".eanswin").attr("data-xz", "").removeClass("eanswok"); }
        chlikthis();
        if ($t.ans) { showanswtip($t, "#divstexamansw"); }
    })

    function chlikthis() {
        $("#stexammsg").html("进度：" + $(".eanswok").length + " / " + ($(".eansw").length - $(".eanswmiss").length));
        var $progress = Math.round($(".eanswok").length * 1000 / ($(".eansw").length - $(".eanswmiss").length)) / 10 + "%";
        $(".progress-bar").css("width", $progress).html($progress);
        $("#stexamsubmit").prop("disabled", ($(".eanswok").length == ($(".eansw").length - $(".eanswmiss").length) ? "" : "disabled"));
    }

    //学生结果展示方式：0=记准确率 1=计分（每题等权、满分100，两者数值相同，仅展示单位不同）
    function examshowscore() { return $("#stexamtitle").attr("data-showmode") == "1"; }
    //按展示方式拼接成绩文本，accText=正确率文本 scoreText=得分文本 fullText=满分
    function examresulttxt(answered, right, accText, scoreText, fullText) {
        var $base = "答题：" + answered + "&nbsp;&nbsp;&nbsp;正确：" + right + "&nbsp;&nbsp;&nbsp;";
        var $full = (fullText === undefined || fullText === null || fullText === "") ? "100" : fullText;
        return examshowscore()
            ? $base + "得分：" + scoreText + " 分（满分" + $full + "）"
            : $base + "(有效题数)正确率：" + accText + " %";
    }
    //未达最低要求的提示文本（正确率按百分比、计分按分值）
    function examlowtxt(minValue) {
        return examshowscore()
            ? ("得分未达到最低要求 " + minValue + " 分，本次练习无效！")
            : ("答题正确率未达到最低要求 " + minValue + " %，本次练习无效！");
    }

    //模块2，学生在线 提交批改
    $(document).on("click", "#stexamsubmit", function () {
        if ($(".eanswok").length == 0) { return false; }
        if ($(".eanswok").length != ($(".eansw").length - $(".eanswmiss").length)) { return false; };
        stexamsubmitit();
    })

    function stexamsubmitit() {
        clearTimeout(clockid); clockid = -1; $("#stexamtime").html("00:00");//停止倒计时
        $("#divstexamansw :input").prop("disabled", true); $("#stexamsubmit").hide(); //remove();
        var $bfs = 100 * $(".eanswok").length / ($(".eansw").length - $(".eanswmiss").length);
        if ($bfs < 50) {
            proruntip("答题数量未过半数，请及时完成练习。本次练习结果不提交批改保存！");
            $("#stexammsg").html("答题：" + $(".eanswok").length + "，未达最低答题数要求，请及时完成练习！");
            return false;
        }
        //题库试卷：服务端判分（ExamGrader），最低正确率与记录均在服务端完成
        if ($exammode == "bank") { stexambanksubmit(); return; }
        $(".eanswok").each(function () {
            var $ti = $(this).attr("data-qn"); var $txz = $(this).attr("data-xz");
            for (var i = 0; i < $examquarr.length; i++) {
                if ($examquarr[i][6] == $ti) {
                    console.log($examquarr[i][5]);
                    console.log($txz);
                    if ($txz == $examquarr[i][5]) { $(this).addClass("danswsel"); } //ABCD substring(3, 4).charCodeAt() - 64
                    return;
                }
            }
        })

        $bfs = 100 * $(".danswsel").length / ($(".eansw").length - $(".eanswmiss").length);
        var $expro = $("#stexamtitle").attr("data-expro"); $expro = $expro % 100;
        $expro = $expro < 30 ? 30 : $expro;
        //按试卷设置的结果展示方式显示：记准确率(%) 或 计分(分)
        var $bodytxt = examresulttxt($(".eanswok").length, $(".danswsel").length, $bfs.toFixed(1), Math.floor($bfs), 100);
        $("#stexammsg").html($bodytxt);
        if ($bfs < $expro) {
            var $titile = "批改提示"; var $okmode = 210;
            $bodytxt = "<p>" + $bodytxt + "<p>" + examlowtxt($expro) + "<p>请认真完成练习！";
            funxztmodal($titile, $bodytxt, $okmode);
            return false;
        }

        var $stexamansws = "";
        $(".eansw").each(function () {
            var $theansw = $(this).attr("data-qn") + "," +
                $(this).attr("data-xz").replace("1", "A").replace("2", "B").replace("3", "C").replace("4", "D");
            $stexamansws += $theansw + "|";
        })
        $stexamansws = $stexamansws.substring(0, $stexamansws.length - 1);
        var $eid = $("#stexamtitle").attr("data-id");
        var $stsum = $("#stexamtitle").attr("data-sum");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamsubmit.ashx",
            type: "POST", data: { stsum: $stsum, examid: $eid, cj: $bfs, examansw: $stexamansws, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("提交测试数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("测试结果已提交！"); break;
                    case "Resub": proruntip("已有提交数据，当前不允许重复提交！"); break;
                    case "dberror": proruntip("测试结果提交失败！"); break;
                    case "invalidlogin": alert("学生登录异常，测试结果提交无效！"); location.reload(); break;
                    case "stlogin": alert("学生登录已退出，测试结果提交无效！"); location.reload(); break;
                    default: proruntip("提交测试结果发生异常！！"); break;
                }
            }
        })
    }

    //回填服务端判分结果：逐题对错标记 + 参考答案；answers 用于回看时还原学生作答
    function applybankresults($r) {
        if ($r.answers) {
            for (var k = 0; k < $r.answers.length; k++) {
                var $aid = "" + $r.answers[k].id;
                var $av = ($r.answers[k].a === null || typeof $r.answers[k].a == "undefined") ? "" : ("" + $r.answers[k].a);
                $(".eansw").each(function () {
                    if (("" + $(this).attr("data-qn")) == $aid) {
                        $(this).attr("data-xz", $av);
                        if ($av !== "") { $(this).addClass("eanswok"); }
                    }
                })
            }
        }
        if ($r.results) {
            for (var i = 0; i < $r.results.length; i++) {
                var $rid = "" + $r.results[i].id; var $rans = $r.results[i].ans;
                for (var j = 0; j < $examquarr.length; j++) {
                    if ($examquarr[j] && ("" + $examquarr[j].id) == $rid) { $examquarr[j].ans = $rans; break; }
                }
                if ($r.results[i].ok) {
                    $(".eansw").each(function () {
                        if (("" + $(this).attr("data-qn")) == $rid) { $(this).addClass("danswsel"); }
                    })
                }
            }
        }
    }

    //题库试卷交卷：提交结构化作答到服务端判分并记录，回传逐题对错与参考答案
    function stexambanksubmit() {
        $examsubmitted = true;
        var $arr = [];
        $(".eanswok").each(function () {
            $arr.push({ id: "" + $(this).attr("data-qn"), a: "" + $(this).attr("data-xz") });
        })
        if ($arr.length == 0) { return false; }
        var $eid = $("#stexamtitle").attr("data-id");
        var $stsum = $("#stexamtitle").attr("data-sum");
        var $rnt = new Date().getTime();
        $("#stexammsg").html("批改中，请稍候...");
        $.ajax({
            url: "xexpand/stexam/stexamsubmit.ashx",
            type: "POST", data: {
                mode: "bank", stsum: $stsum, examid: $eid, ans: JSON.stringify($arr),
                minpro: $("#stexamtitle").attr("data-expro"), r: $rnt
            },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("提交测试数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                    case "low":
                        $(".danswsel").removeClass("danswsel");
                        var $sb = (typeof $tmpdata.showanswer == "undefined" ? "1" : ("" + $tmpdata.showanswer));
                        var $scj0 = (typeof $tmpdata.score == "undefined" ? 0 : $tmpdata.score);
                        var $sfull0 = (typeof $tmpdata.full == "undefined" ? 100 : $tmpdata.full);
                        //试卷关闭了「交卷后显示答案」：只显示成绩，不标记对错、不显示参考答案
                        if ($sb == "0") {
                            var $rt0 = (typeof $tmpdata.ok == "undefined" ? 0 : $tmpdata.ok * 1);
                            var $tt0 = (typeof $tmpdata.total == "undefined" ? 0 : $tmpdata.total * 1);
                            var $acc0 = ($sfull0 * 1 > 0) ? ($scj0 * 100 / $sfull0) : 0;
                            var $bt0 = examresulttxt($tt0, $rt0, $acc0.toFixed(1), $scj0, $sfull0) + "（本次不显示答案）";
                            $("#stexammsg").html($bt0);
                            $examsubmitted = true;
                            $("#stexamsubmit").hide();
                            $("#divstexamansw :input").prop("disabled", true);
                            if ($tmpdata.Stat == "low") {
                                funxztmodal("批改提示", "<p>" + $bt0 + "<p>" + examlowtxt($tmpdata.min) + "<p>请认真完成练习！", 210);
                            } else { proruntip("测试结果已提交！"); }
                            break;
                        }
                        applybankresults($tmpdata);
                        //记准确率同样按分值加权：正确率=得分/满分×100（未设置分值时等权，与题数正确率一致）
                        var $scj = (typeof $tmpdata.score == "undefined" ? 0 : $tmpdata.score);
                        var $sfull = (typeof $tmpdata.full == "undefined" ? 100 : $tmpdata.full);
                        var $bs = ($sfull * 1 > 0) ? ($scj * 100 / $sfull) : 0;
                        var $btxt = examresulttxt($(".eanswok").length, $(".danswsel").length, $bs.toFixed(1), $scj, $sfull);
                        $("#stexammsg").html($btxt);
                        if ($tmpdata.Stat == "low") {
                            var $bt2 = "<p>" + $btxt + "<p>" + examlowtxt($tmpdata.min) + "<p>请认真完成练习！";
                            funxztmodal("批改提示", $bt2, 210);
                        } else { proruntip("测试结果已提交！"); }
                        setstexamnow(); //回显当前题对错与参考答案
                        break;
                    case "Resub": proruntip("已有提交数据，当前不允许重复提交！"); break;
                    case "zero": proruntip("没有可提交的作答数据！"); break;
                    case "dberror": proruntip("测试结果提交失败！"); break;
                    case "invalidlogin": alert("学生登录异常，测试结果提交无效！"); location.reload(); break;
                    case "stlogin": alert("学生登录已退出，测试结果提交无效！"); location.reload(); break;
                    default: proruntip("提交测试结果发生异常！！"); break;
                }
            }
        })
    }

    //模块2，学生在线 习题倒计时
    var clockid = -1;
    function extimeclock(x) {
        if (x >= 0) {
            m = parseInt(x / 60); s = x % 60;
            $("#stexamtime").html((m < 10 ? ("0" + m) : m) + ":" + (s < 10 ? ("0" + s) : s)); //x--;
            clockid = setTimeout(function () { extimeclock(x - 1) }, 1000);// setTimeout(timeclock, 1000);
        }
        else { stexamsubmitit(); }//自动提交批改
    }

    //模块2，学生在线 退出测试
    $(document).on("click", "#stexamexit", function () {
        var $titile = "退出当前测试？"; var $okmode = 202;
        var $bodytxt = "退出测试前请先确认已完成并提交批改，确认退出吗？";
        funxztmodal($titile, $bodytxt, $okmode);
    })

    //模块2，学生在线 在线随机，菜单栏点击事件，-----------------------------------------------
    $(document).on("click", "#stexamrand", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamrandcheck.ashx", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("读取随机练习设置出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": //处理数据
                        var $dataarr = $tmpdata.data.split("|");
                        if ($dataarr[0] == "0") { proruntip("当前未开放随机练习！"); }
                        else { stexamloadrand($dataarr); }
                        break;
                    case "dberror": proruntip("读取随机练习设置失败！"); break;
                    case "stlogin": alert("在线随机练习必须保持学生登录！"); location.reload(); break;
                    default: proruntip("读取随机练习设置发生异常！！"); break;
                }
            }
        })
    })

    //模块2，学生在线 在线随机，加载随机习题数据
    function stexamloadrand(setnum) {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamrandload.ashx", type: "POST", data: { rnum: setnum[0], r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载随机练习内容出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tjson = $.parseJSON(data);
                switch ($tjson.Stat) {
                    case "ok":
                        //随机练习已改为平台题库抽题（服务端判分），exsource 兜底判定
                        $exammode = ($tjson.exsource == "1") ? "bank" : "legacy";
                        $examsubmitted = false;
                        $.ajax({
                            url: "xexpand/stexam/stexamrunui.htm", type: "GET", data: { r: $rnt }, async: false,
                            error: function (jqXHR, textStatus, errorThrown) {
                                proruntip("：加载在线随机练习界面文件出错：" + jqXHR.status + " ， " + errorThrown); return true;
                            },
                            success: function (data) {
                                $("#runarea").html("");//销毁
                                $("body").removeClass("modal-open");//清理强制销毁模态窗口留下的问题
                                $(".modal-backdrop").remove();
                                $("#runarea").html(['<div id="RunexamModal" class="modal fade">',
                                    '<div class="modal-dialog" style="max-width:1100px;">',
                                    '<div class="modal-content"><div class="modal-body">&nbsp;</div></div></div></div>'].join(""));
                                $("#RunexamModal .modal-body").html(data);//模态窗口加载考试框架
                                $("#RunexamModal .modal-title").html($("#logininfo").html());
                                $("#RunexamModal").modal({ backdrop: "static" });

                                $("#stexamtitle").html("<div class='examuititle'>【" + $("#logininfo").html() + "】</div>"
                                    + "<div class='bg-warning'>【 " + $tjson.title + "】</div>").attr({
                                        "data-sum": $tjson.mysum, "data-id": 0,  //随机练习//examid=$openid
                                        "data-extime": setnum[1], "data-expro": setnum[2]
                                    });
                                //习题列表
                                var $listarr = $tjson.examdata.split("|");

                                //随机乱序
                                if ($listarr.length > 1) {
                                    var $arrqx = new Array($listarr.length);
                                    for (var i = 0; i < $listarr.length; i++) {
                                        $arrqx[i] = new Array(3); $arrqx[i][0] = $listarr[i];
                                        $arrqx[i][1] = ($tjson.exsort == 1 ? Math.random() : i); //随机乱序值
                                        $arrqx[i][2] = ($tjson.exoption == 1 ? randsel() : 1234); //是否选项乱序
                                    }
                                    $arrqx.sort(function (x, y) { return x[1] - y[1] });
                                    $("#stexamlist").html("");
                                    for (var i = 0; i < $listarr.length; i++) {
                                        var $tmphtml = ['<span class="eansw" data-qn="' + $arrqx[i][0]
                                            , '" data-sort="' + $arrqx[i][2]
                                            , '" data-xz="0">' + (i + 1), '</span>'].join("");
                                        $("#stexamlist").append($tmphtml);
                                    }

                                }
                                else { proruntip("未发现习题，请询任课老师！"); return false; }

                                //试卷试题
                                if ($tjson.results == "zero" || $tjson.results == "examresults") {
                                    proruntip("当前试卷习题内容丢失，请询任课老师！"); return false;
                                }

                                if ($examquarr.length > 0) { $examquarr.splice(0, $examquarr.length); }
                                var $dejm = 0; var $thean = 0;

                                for (i = 0; i < $tjson.results.length; i++) {
                                    if ($exammode == "bank") {
                                        //题库随机练习：按题型渲染，答案不下发，交卷由服务端判分
                                        var $qo = $.parseJSON($tjson.results[i].qo);
                                        var $qm = "" + $tjson.results[i].qm;
                                        var $item = {
                                            id: "" + $tjson.results[i].id, type: $qm,
                                            qu: $tjson.results[i].qu, opts: [], blanks: [], drag: null,
                                            blankCount: parseInt($tjson.results[i].qb, 10), ans: ""
                                        };
                                        if (isNaN($item.blankCount)) { $item.blankCount = 0; }
                                        if ($qm == "9") { $item.blanks = ($qo && $qo.Blanks) ? $qo.Blanks : []; }
                                        else if ($qm == "15") { $item.drag = $qo || { TargetImage: "", Items: [], Hotspots: [] }; }
                                        else { $item.opts = $qo || []; }
                                        $examquarr[i] = $item;
                                    }
                                    else {
                                        $examquarr[i] = new Array();
                                        $examquarr[i][0] = $tjson.results[i].qu;
                                        $examquarr[i][1] = $tjson.results[i].qa;
                                        $examquarr[i][2] = $tjson.results[i].qb;
                                        $examquarr[i][3] = $tjson.results[i].qc;
                                        $examquarr[i][4] = $tjson.results[i].qd;
                                        $thean = $tjson.results[i].qz * 1; $dejm = $thean % 10;
                                        $thean = (($thean - $dejm) / 10 - 67) / $dejm;
                                        $examquarr[i][5] = $thean;
                                        $examquarr[i][6] = $tjson.results[i].id;
                                        $examquarr[i][7] = $tjson.results[i].qm;
                                    }
                                }

                                $("#stexammsg").html("进度：0 / " + $(".eansw").length);
                                $("#divstexamansw :radio,#stexamprev,#stexamnext").attr("disabled", false);

                                //时间设置，未设定则默认为每题45秒，已设置时小于10为10，大于90为90
                                var $testtime = setnum[1] * 1; var $newtime = 0;
                                if ($testtime == 0) { $newtime = $(".eansw").length * 45; }
                                else if ($testtime / $(".eansw").length < 10) { $newtime = $(".eansw").length * 10; }
                                else if ($testtime / $(".eansw").length > 90) { $newtime = $(".eansw").length * 90; }
                                if ($newtime > 0) { $("#stexamtitle").attr("data-extime", $newtime); }
                                extimeclock($("#stexamtitle").attr("data-extime"));
                                $("#divstexambox").show();
                                $(".eansw").eq(0).click();
                            }
                        })
                        break;
                    case "Lessten": proruntip("在线随机练习习题数异常，请询管理员老师修改设置！"); break;
                    case "stlogin": alert("在线随机练习必须学生登录！"); location.reload(); break
                }
            }
        })
    }

    //模块2，学生在线 成绩查看点击事件-----------------------------------------------------------
    $(document).on("click", "#stexamscore", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/stexam/stexamstscore.ashx", type: "POST", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("读取成绩数据出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdb = ['<div class="d-flex" style="width:100%;min-width:1300px; margin:10px auto;padding:10px; text-align:center;border: 1px #17A2B8 solid;">',
                    '<div style="min-height:70vh;margin:10px auto;border:solid 1px #ccc;text-align:center;font-size:12px; max-height:80vh;overflow:auto;">',
                    '<table class="table table-hover table-condensed" style="min-width:720px;" id="escoretbe">',
                    '<thead> <tr> <th>序</th><th>指派试卷</th><th>习题数</th><th>提交要求</th><th>成绩</th>',
                    '<th>Star</th><th>是否复试</th><th>提交时间</th></tr></thead><tbody></tbody>',
                    '<tfoot><tr><td  colspan="4">平均值</td><td >-</td><td colspan="3"></td></tr></tfoot></table></div>',
                    '<div style="min-height:70vh;margin:10px auto;border:solid 1px #ccc;text-align:center;font-size:12px; max-height:80vh;overflow:auto;">',
                    '<table class="table table-hover table-condensed" style="min-width:560px;" id="escoretbr">',
                    '<thead> <tr> <th>序</th><th>随机练习</th><th>习题数</th><th>提交要求</th><th>正确率</th><th>Star</th>',
                    '<th>提交时间</th></tr></thead><tbody></tbody>',
                    '<tfoot><tr><td  colspan="4">平均值</td><td >-</td><td colspan="2"></td></tr></tfoot></table></div>',
                    '</div > '].join("");
                $("#runarea").html($tmpdb);
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": //处理数据
                        var $dataarr = $tmpdata.esdata.split("|");
                        var $examrun = ""; var $qulen = 0;
                        var $ie = 1; var $ir = 1;
                        var $subcj = 100; var $starstr = String.fromCodePoint('0x2b50');
                        for (var i = 0; i < $dataarr.length; i++) {
                            var $tmparr = $dataarr[i].split(",");
                            $examrun = $tmparr[3] == "2" ? "是" : "";
                            $qulen = $tmparr.length - 9; //第6位=结果展示方式，第7/8位=实得分/满分
                            $tmparr[4] = $tmparr[4] == "N" ? "未完成" : $tmparr[4].substring(0, 16);
                            var $tmpstarstr = "";
                            if ($tmparr[2] != "0") {
                                var $minbfb = $tmparr[$tmparr.length - 1];
                                var $basbfb = $minbfb % 100;
                                $basbfb = $basbfb < 30 ? 30 : $basbfb;
                                $minbfb = parseInt($minbfb / 100);
                                $minbfb = $minbfb < 80 ? 80 : $minbfb;
                                var $subsup = (100 - $minbfb + 1) / 10;
                                $subcj = 100 - $tmparr[1];

                                //星标记，三档，12-345-678910
                                if ($subcj <= $subsup * 2) { $tmpstarstr = $starstr + $starstr + $starstr; }
                                else if ($subcj <= $subsup * 5) { $tmpstarstr = $starstr + $starstr; }
                                else if ($subcj <= $subsup * 10) { $tmpstarstr = $starstr; }
                                else $tmpstarstr = "";

                                //计分模式显示实得分（含满分），否则显示正确率百分比
                                var $pscore = (($tmparr[6] === undefined) || ($tmparr[6] === "")) ? $tmparr[1] : (parseFloat($tmparr[6]) + "");
                                var $pfull = (($tmparr[7] === undefined) || ($tmparr[7] === "")) ? "100" : (parseFloat($tmparr[7]) + "");
                                var $picj = ($tmparr[5] == "1")
                                    ? ($pscore + "分（满分" + $pfull + "）")
                                    : ($tmparr[1] + "%");
                                var $addinfo = ['<tr><td>' + ($ie) + '</td><td>' + ($tmparr[0] == "-" ? "已删除试卷" : $tmparr[0]) + '</td>',
                                '<td >' + $qulen + '</td>', '<td>' + $basbfb + "|" + $minbfb + '</td>',
                                '<td data-val="' + $tmparr[1] + '">' + $picj + '</td>',
                                '<td style="text-align:left;">' + $tmpstarstr + '</td>', '<td >' + $examrun + '</td>',
                                '<td>' + $tmparr[4] + '</td></tr>'].join("");
                                $("#escoretbe").append($addinfo);
                                $ie += 1;
                            }
                            else {
                                if ($tmparr[1] >= 95) { $tmpstarstr = $starstr + $starstr + $starstr; }
                                else if ($tmparr[1] >= 90) { $tmpstarstr = $starstr + $starstr; }
                                else if ($tmparr[1] >= 80) { $tmpstarstr = $starstr; }
                                else $tmpstarstr = "";
                                var $addinfo = ['<tr><td>' + ($ir) + '</td><td>' + $tmparr[0] + '</td>',
                                '<td >' + $qulen + '</td>', '<td >50|80</td>', '<td >' + $tmparr[1] + '</td>',
                                '<td style="text-align:left;">' + $tmpstarstr + '</td>',
                                '<td>' + $tmparr[4] + '</td></tr>'].join("");
                                $("#escoretbr").append($addinfo);
                                $ir += 1;
                            }
                        }
                        // 平均成绩（取单元格 data-val 的数值，避免单位后缀影响计算）
                        var $sumcj = 0; var $countcj = 0;
                        $("#escoretbe tbody tr").each(function () {
                            var $v = $(this).children().eq(4).attr("data-val");
                            $sumcj += ($v === undefined || $v === "") ? 0 : ($v * 1);
                            $countcj += ($v === undefined || $v === "") ? 0 : 1;
                        })
                        $("#escoretbe tfoot tr td").eq(1).html($countcj > 0 ? ($sumcj / $countcj).toFixed(1) : "无数据");
                        $sumcj = 0; $countcj = 0;
                        $("#escoretbr tbody tr").each(function () {
                            $sumcj += $(this).children().eq(4).text() * 1; $countcj += 1;
                        })
                        $("#escoretbr tfoot tr td").eq(1).html($countcj > 0 ? ($sumcj / $countcj).toFixed(1) : "无数据");
                        break;
                    case "dberror": proruntip("读取成绩数据失败！"); break;
                    case "zero": proruntip("没有成绩数据！"); break;
                    case "stlogin": alert("查看成绩必须保持学生登录！"); location.reload(); break;
                    default: proruntip("读取成绩数据发生异常！！"); break;
                }
            }
        })
    })

    //模块2，学生在线 单元分析点击事件-----------------------------------------------------------
    $(document).on("click", "#stexamanalyse", function () {
        $("#divstexam").html("<p class='perr'>请选择菜单操作").show();
        proruntip($(this).text() + "功能暂未开放"); return true;
    })

    //模块2，学生在线 退出在线点击事件 返回上级-----------------------------------------------
    $(document).on("click", "#stexamquit", function () {
        $(".xztprimenu").show(); $(".xztsecmenu").html("请选择程序运行模式！");
    })

    //========================================================================================================
    CheckBrowser();
    $(document).ready(function () {
        $("body").append(decodeURIComponent("%3Cdiv%20id%3D%22bzver%22%20class%3D%22fixed-bottom%20alert-primary%22%3E%3Cspan%20style%3D%22display%3Ainline-block%3B%22%3E%E4%BF%A1%E6%81%AF%E7%A7%91%E6%8A%80LearnSite%E5%B9%B3%E5%8F%B0%E6%8F%92%E4%BB%B6-%E9%80%89%E6%8B%A9%E9%A2%98%E5%9F%BA%E7%A1%80%E7%BB%83%E4%B9%A0v3.5%3C%2Fspan%3E%3Cspan%20class%3D%22sp2em%22%3E%E7%A8%8B%E5%BA%8F%E7%BC%96%E5%88%B6%3A%E4%B8%8A%E6%B5%B7%E5%B8%82%E5%8C%97%E8%94%A1%E4%B8%AD%E5%AD%A6%20Danielllu%3C%2Fspan%3E%3Cspan%20class%3D%22sp2em%22%3E%E6%B5%8F%E8%A7%88%E5%99%A8%3AChrome%2FFirefox%2F(%E6%96%B0)Edge%20%E5%88%86%E8%BE%A8%E7%8E%87%E4%B8%8D%E4%BD%8E%E4%BA%8E1360*768%3C%2Fspan%3E%3C%2Fdiv%3E"));
        $("#bzver").after(decodeURIComponent("%3Cdiv%3E%3Cdiv%20id%3D%22myModal%22%20class%3D%22modal%20fade%22%3E%3Cdiv%20class%3D%22modal-dialog%22%3E%3Cdiv%20class%3D%22modal-content%22%3E%3Cdiv%20class%3D%22modal-header%22%3E%3Ch5%20class%3D%22modal-title%22%3E%26nbsp%3B%3C%2Fh5%3E%3Cbutton%20type%3D%22button%22%20class%3D%22close%22%20data-dismiss%3D%22modal%22%3E%26times%3B%3C%2Fbutton%3E%3C%2Fdiv%3E%3Cdiv%20class%3D%22modal-body%22%3E%26nbsp%3B%3C%2Fdiv%3E%3Cdiv%20class%3D%22modal-footer%22%3E%3Cbutton%20type%3D%22button%22%20id%3D%22myModalok%22%20data-xzmode%3D0%20class%3D%22btn%20btn-primary%20btn-sm%22%3E%E7%A1%AE%E5%AE%9A%3C%2Fbutton%3E%3Cbutton%20type%3D%22button%22%20class%3D%22btn%20btn-primary%20btn-sm%22%20data-dismiss%3D%22modal%22%3E%E5%8F%96%E6%B6%88%3C%2Fbutton%3E%3C%2Fdiv%3E%3C%2Fdiv%3E%3C%2Fdiv%3E%3C%2Fdiv%3E%3C%2Fdiv%3E"));
    });
    $(document).on("dblclick", "#bzver", function () { $(this).hide(); })

    //========================================================================================================
    //模块3，初始菜单，教师在线，初始菜单点击 加载二级菜单，界面初始化，教师菜单加载jsmenuload
    $(document).on("click", "#jsguanli", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/loginck.ashx", type: "POST", data: { mode: "gl", r: $rnt }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                $(".xztsecmenu").html("查询教师LearnSite平台登录状态出错！" + jqXHR.status + " ， " + errorThrown).show();
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                switch (tmpdata.Stat) {
                    case "tlogin": $("#logininfo").html(tmpdata.hnick); jsmenuload(); break; //教师菜单加载
                    case "nlogin":
                        var $titile = "用户未登录"; var $okmode = 102;
                        var $bodytxt = "教师分析管理请先登录LearnSite平台！";
                        $("#logininfo").html($titile);
                        funxztmodal($titile, $bodytxt, $okmode);
                        $(".xztsecmenu").html($bodytxt).show();
                        break;
                    default: proruntip("ERROR:查询教师LearnSite平台登录状态发生异常！"); break;
                }
            }
        })
    })

    //教师模块3==== 二级菜单加载
    function jsmenuload() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/xteachmenu.htm", type: "GET", data: { r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p style='margin:10vh auto;font-size:1.3em;text-align:center;'>加载教师菜单出错！</p>");
                $(".xztsecmenu").html("加载教师菜单出错！" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $(".xztprimenu button").css({ "visibility": "hidden" }).attr("disabled", true);
                $(".xztsecmenu").html(data).show();
                $(".xztsecmenu button").removeAttr("disabled");
                $("#runarea").html("<p style='margin:10vh auto;font-size:1.3em;text-align:center;'>请选择操作内容！</p>");
            }
        })
    }

    //教师模块3==== 退出，返回主菜单
    $(document).on("click", "#quittohome", function () {
        $(".xztprimenu button").css({ "visibility": "" }).attr("disabled", false);;
        $(".xztsecmenu").html("请选择运行模式！");
        $("#runarea").html("");
    })

    //教师模块3====系统设置==================================================================================
    //教师模块3====系统设置 单元设置 数据与界面加载（单元列表及新增、编辑、删除）
    $(document).on("click", "#syssetunits", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/units/setunits.ashx", type: "POST", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<div style='padding-left:120px;'>读取单元名称数据出错："
                    + jqXHR.status + " ， " + errorThrown + "</div>");
            },
            success: function (data) { $("#runarea").html(data); }
        })
    })

    //教师模块3====系统设置 单元设置 //单元编号、标题名称设置--新增
    $(document).on("click", ".unitadd", function () {
        $("#unitinfo").html("新增模式：请输入序号与标题");
        $("#topicnum ,#topictxt").val(""); $("#topictip").html("");
        $("#topiccy").prop({ "unit-mode": "A", "unit-id": "0" });
        $("#topicnum").removeAttr("disabled");
        $("#topicarea").css("pointer-events", ""); $("#topicarea button").attr("disabled", false);
    })

    //教师模块3====系统设置 单元设置 //单元编号、标题名称设置--列表点击修改
    $(document).on("click", ".unitedit", function () {
        $("#topicarea").show();
        $("#topicnum").val($(this).parent().siblings().eq(0).text());
        $("#topictxt").val($(this).parent().siblings().eq(1).text());
        if ($(this).parent().siblings().eq(2).text() * 1 > 0) { $("#topicnum").attr("disabled", true); }
        else { $("#topicnum").removeAttr("disabled"); }
        $("#unitinfo").html("编辑模式：单元序号=" + $("#topicnum").val()); $("#topictip").html("");
        $("#topiccy").prop({ "unit-mode": "E", "unit-id": $("#topicnum").val() });
        $("#topicarea").css("pointer-events", ""); $("#topicarea button").attr("disabled", false);
    })

    //教师模块3====系统设置 单元设置 --编辑界面 取消新增 / 修改
    $(document).on("click", "#topiccn", function () {
        $("#unitinfo").html("-"); $("#topicnum ,#topictxt").val("");
        $("#topicarea").css("pointer-events", "none"); $("#topicarea button").attr("disabled", true);
    })

    //教师模块3====系统设置 单元设置单元编号、标题名称设置--列表点击删除
    $(document).on("click", ".unitdel", function () {
        $("#unitinfo").html("-"); $("#topicnum ,#topictxt").val("");
        $("#topicarea").css("pointer-events", "none"); $("#topicarea button").attr("disabled", true);
        var $tcount = $(this).parent().siblings().eq(2).text();
        var $bodytxt = "当前单元已有相关习题，不能删除！";
        if ($tcount > 0) {
            var $titile = "单元删除"; var $okmode = 901;
            funxztmodal($titile, $bodytxt, $okmode);    //proruntip("当前单元已有相关习题，不能删除！");
            return false;
        }
        var $tnum = $(this).parent().siblings().eq(0).html();
        var $ttxt = $(this).parent().siblings().eq(1).html();
        $bodytxt = "确认删除 第【" + $tnum + "】单元【" + $ttxt + "】？";
        if (confirm($bodytxt)) {
            $.ajax({
                url: "xexpand/units/setunitsdel.ashx", type: "POST", data: { n: $tnum, t: $ttxt },
                error: function (jqXHR, textStatus, errorThrown) {
                    proruntip("删除单元出错：" + jqXHR.status + " ， " + errorThrown);
                },
                success: function (data) {
                    switch (data) {
                        case "ok": proruntip("单元已删除"); $("#syssetunits").click(); break;
                        case "admin": alert("单元新增、编辑修改、删除，要求管理员身份登录！"); location.reload(); break;
                        default: proruntip("删除单元出现异常！"); break;
                    }
                }
            })
        }
    })

    //教师模块3====系统设置 单元设置 //单元编号、标题名称设置--编辑界面 确认新增 / 修改 topic create yes
    $(document).on("click", "#topiccy", function () {
        var re = new RegExp("^(([1-9])|([1-9][0-9]))$");//序号，1-2数字 ^(([1-9])|([1-9][0-9]))$
        if ($("#topicnum").val().search(re) == -1) {
            $("#topictip").html("序号必须是1-2位数字！"); $("#topicnum").val(""); return false;
        }
        $("#topictxt").val($.trim($("#topictxt").val()));
        if ($("#topictxt").val().length < 1) { $("#topictip").html("单元名称不能为空！"); return false; }
        var $tnum = $("#topicnum").val(); var $ttxt = $("#topictxt").val();
        var $dmode = $(this).prop("unit-mode"); var $tnumr = 0;
        $("#unittable tr").each(function (i) {
            if ($(this).children(0).html() == $tnum) $tnumr++; //遍历是否重复使用编号
        })
        if ($dmode == "A" & $tnumr > 0 || $dmode == "E" & $tnumr > 0 & $("#topiccy").prop("unit-id") != $tnum) {
            $("#topictip").html("单元序号已使用，不能重复！"); return false;
        }
        else { $("#topictip").html(""); }
        var $otnum = $("#topiccy").prop("unit-id");
        $.ajax({
            url: "xexpand/units/setunitssave.ashx", type: "POST",
            data: { n: $tnum, t: encodeURI($ttxt), on: $otnum, mode: $dmode },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#topictip").html("保存单元名称数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                switch (data) {
                    case "ok": proruntip("单元名称已保存"); $("#syssetunits").click(); break;
                    case "admin": alert("单元新增、编辑修改、删除，要求管理员身份登录！"); location.reload(); break;
                    default: $("#topictip").html(data); break;
                }
            }
        })
    })

    //教师模块3====系统设置  自主复习设置---------------------------------------------------
    //教师模块3====系统设置  自主复习设置  设置界面
    $(document).on("click", "#syssetfree", function () {
        $("#divjs").html("<div style='margin:15vh auto;'><img src='css/loading.gif' /></div>");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setfreeui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='perr' >加载自主复习界面出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $("#runarea").html(data);
                $.ajax({
                    url: "xexpand/sysset/setfreeunitlist.ashx", type: "POST", data: { r: $rnt }, async: false,
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#setfreeunitarea").html("加载单元名称数据出错：" + jqXHR.status + "，" + errorThrown);
                    },
                    success: function (data) {
                        if (typeof JSON.parse(data) == "object") { $("#setfreeunitarea").html(""); }
                        else { $("#setfreeunitarea").html("加载单元数据出错，错误的json格式！"); return false; }
                        var $tmpdata = $.parseJSON(data);
                        switch ($tmpdata.Stat) {
                            case "ok":
                                var $tmpunit = ['<div class="input-group-prepend"><span class="input-group-text">',
                                    '<input type="checkbox" value="UnitID" Stat>',
                                    '</span><span class="form-control">UnitTxt</span></div>'].join("");
                                var $nowunit = "";
                                for (i = 0; i < $tmpdata.results.length; i++) {
                                    $nowunit = $tmpunit;
                                    $nowunit = $nowunit.replace("Stat", ($tmpdata.results[i].isfree == "1" ? "checked" : ""))
                                        .replace("UnitID", $tmpdata.results[i].unitid)
                                        .replace("UnitTxt", $tmpdata.results[i].unitinfo);
                                    $("#setfreeunitarea").append($nowunit);
                                }
                                $("#setfreesetsave , input[type='checkbox']").css("pointer-events", ($tmpdata.Layer == "1" ? "" : "none"));
                                $("#setfreesetsave").css({ "display": ($tmpdata.Layer == "1" ? "" : "none") });
                                if ($tmpdata.results.length == 0) {
                                    $("#setfreeunitarea").html("<p class='bg-warning perr'>当前系统未创建题库！");
                                    $("#setfreesetsave").remove();
                                }

                                break;
                            case "zero":
                                $("#setfreeunitarea").html("<p class='bg-warning perr'>当前系统未创建题库！");
                                $("#setfreesetsave").remove();
                                break;
                            case "dberror": proruntip("读取自主复习设置数据失败！"); break;
                            case "admin": alert("当前操作要求管理员或教师身份登录！"); location.reload(); break;
                            default: proruntip("读取自主复习设置数据发生异常！！"); break;
                        }
                    }
                })
            }
        })
    })

    $(document).on("click", "#setfreesetsave", function () {
        //if ($("input[type='checkbox']:checked").length < 1) {
        var $titile = "保存设置"; var $okmode = 321;
        var $bodytxt = "确认更新题库免登录自主复习设置？";
        funxztmodal($titile, $bodytxt, $okmode);    // setrandunitsave()
    })

    function setfreeunitsave() {
        var $unit = "-1";
        $("input[type='checkbox']:checked").each(function () { $unit += "," + $(this).val(); })
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setfreeunitsave.ashx", type: "POST", //async: false,
            data: { unit: $unit, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("更新自主复习设置出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("自主复习设置已更新！"); break;
                    case "dberror": proruntip("更新自主复习设置失败！"); break;
                    case "nlogin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    case "admin": proruntip("要求管理员身份登录！"); $(this).remove(); break;
                    default: proruntip("更新自主复习设置发生异常！！"); break;
                }
            }
        })
    }

    //教师模块3====系统设置  随机练习设置---------------------------------------------------
    //教师模块3====系统设置  随机练习设置  设置界面
    $(document).on("click", "#syssetrand", function () {
        $("#runarea").html("<div style='margin:15vh auto;'><img src='css/loading.gif' /></div>");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setrandui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='perr' >加载在线随机练习设置出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $("#runarea").html(data);
                $.ajax({
                    url: "xexpand/ques/qubankload.ashx", type: "POST", data: { r: $rnt }, async: false,
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#setrandunitarea").html("加载单元名称数据出错：" + jqXHR.status + "，" + errorThrown);
                    },
                    success: function (data) {
                        $("#setrandunitarea").html(data); $("#unitlist").prop("disabled", true);
                    }
                })
            }
        })
    })

    //教师模块3====系统设置  随机练习设置  开始设置或查看设置
    $(document).on("click", "#setrandstart", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setrandloadset.ashx", type: "POST", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("读取随机练习设置数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#setrandload,#unitlist").prop("disabled", false);
                        $(".glset,input").prop("disabled", $tmpdata.layer == "0");
                        $(".glset,input").css("pointer-events", $tmpdata.layer == "0" ? "none" : "");
                        var $setarr = $tmpdata.data.split("|");
                        $("#txtrandnum").val($setarr[0] == "0" ? "" : $setarr[0]);//单元习题数
                        $("#txtrandtime").val($setarr[1] == "0" ? "" : $setarr[1]);//总时间
                        $("#txtrandminbfb").val($setarr[2] == "0" ? "" : $setarr[2]);//准确率
                        setrandloadall();   //题库
                        break;
                    case "dberror": proruntip("读取随机练习设置数据失败！"); break;
                    case "nlogin": alert("当前操作要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("读取随机练习设置数据发生异常！！"); break;
                }
            }
        })
    })

    //教师模块3====系统设置  随机练习设置  刷新题库
    $(document).on("click", "#setrandload", function () { setrandloadall(); })

    //教师模块3====系统设置  随机练习设置  题库数据加载
    function setrandloadall() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setrandquall.ashx", type: "POST", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divsetrand").html("<p class='bg-warning perr'>加载题库出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#divsetrand").html("");//处理数据
                        if ($tmpdata.counts == "0") {
                            $("#divsetrand").html("<p class='bg-warning perr'>请先创建题库习题！"); return false;
                        }
                        setrandqudata($tmpdata.data);
                        calcrandset();
                        break;
                    case "dberror": $("#divsetrand").html("<p class='bg-warning perr'>读取题库列表失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#divsetrand").html("<p class='bg-warning perr'>读取题库列表发生异常！！"); break;
                }
            }
        })
    }

    //教师模块3====系统设置  随机练习设置  全部习题数据设置
    function setrandqudata(data) {
        var $quarr = data.split("|"); var $unit = 0; var $quindex = 0;
        var $newdir = '<div id="divunitx" class="unitqulist"></div>'; var $newdirid = "#divunitx";
        for (var i = 1; i < $quarr.length; i++) {
            var $quone = $quarr[i].split(",");
            if ($quone[0] != $unit) {
                $unit = $quone[0]; $appdirid = $newdirid; $appdir = $newdir;
                $appdirid = $appdirid.replace("unitx", "unit" + $quone["0"]);
                $appdir = $appdir.replace("unitx", "unit" + $quone["0"]);
                $("#divsetrand").append($appdir);
                $quindex = 0;
            }
            $quindex++;
            var $quspan = ['<span class="dansw', $quone[2] == "0" ? '' : ' danswsel', '" data-qn="', $quone[1], '">',
                $unit + "-" + $quindex, '</span>'].join("");
            $($appdirid).append($quspan);
        }
        proruntip("随机习题选择数据已加载(刷新)");
    }

    //教师模块3====系统设置  随机练习设置  设置有效性计算
    function calcrandset() {
        var $units = 0;
        $("#divsetrand div").each(function () { $units += ($(this).children(".danswsel").length == 0 ? 0 : 1); })
        if ($("#txtrandnum").val() == "" || $("#txtrandnum").val() == 0) {
            $("#spansetinfo").html("当前禁止随机练习！"); return;
        }
        if ($units == 0) { $("#spansetinfo").html("所有单元均未选择单元习题 = 禁止随机练习！"); return; }
        if ($units * $("#txtrandnum").val() < 10) {
            $("#spansetinfo").html("入选单元( " + $units + ")*单元选择数( " + $("#txtrandnum").val() + " )，总习题数小于10，禁止随机练习！");
            return;
        }
        if ($units * $("#txtrandnum").val() > 30) {
            $("#spansetinfo").html("入选单元( " + $units + ")*单元选择数( " + $("#txtrandnum").val() + " )，总习题数大于30，禁止随机练习！");
            return;
        }
        $("#spansetinfo").html("入选单元( " + $units + " )*单元选择数( " + $("#txtrandnum").val() + " )");
    }

    //教师模块3====系统设置  随机练习设置  右侧单元下拉列表单击 ，加载单元习题列表
    $(document).on("change", "#setrandunitarea #unitlist", function () {
        var $unitval = $("#unitlist option:selected").val();
        if ($unitval == 0) { return false; }
        $.ajax({
            url: "xexpand/ques/qubankqus.ashx", type: "POST", data: { n: $unitval },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#qulistarear").html("加载单元题库数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#qulistarear").html($tmpdata.data);
                        $("#eunitinfo").html("单元(知识点)：" + $unitval + "，习题数： " + $tmpdata.counts);
                        var $listarr = $tmpdata.data.split("|");
                        if ($listarr.length > 1) {
                            var $tmphtml = ""; $("#qulistarear").html("");
                            var len = $listarr.length; //<span class="answ" data-qn="0" id="tli1">1</span>
                            for (var i = 1; i < len; i++) {
                                var $idlayarr = $listarr[i].split("-");
                                $tmphtml = '<span class="eansw" data-qn="' + $idlayarr[0]
                                    + '" data-ql="' + $idlayarr[1] + '" id="tli' + $idlayarr[0] + '">' + i + '</span>';
                                $("#qulistarear").append($tmphtml);
                            }
                            //以下查找随机题库中是否已使用当前单元习题，标记
                            var $tardivqu = "#divunit" + $unitval + " .danswsel";
                            $(".eansw").each(function () { //左查
                                $rid = $(this).attr("data-qn"); $isadd = 0;
                                $($tardivqu).each(function () {
                                    if ($(this).attr("data-qn") == $rid) { $isadd = 1; return true; }
                                })
                                if ($isadd == 1) { $(this).addClass("danswsel"); }
                            })
                            $("#qulistarear").attr("data-unit", $unitval)
                            $(".eansw").eq(0).addClass("eanswin"); seteviewr();//自动加载第1题，调用 seteviewr() 加载试题
                        }
                        else {
                            $("#qulistarear").html("当前单元未找到习题，请在平台题库管理中添加！");
                            $("#divqus2").html("当前单元未找到习题！！");
                        }
                        break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break;
                    case "dberror": $("#qulistarear").html("加载单元题库数据失败！"); break;
                    default: $("#qulistarear").html("加载单元题库数据出现异常！"); break;
                }
            }
        })
    })

    //教师模块3====系统设置  随机练习设置  单元习题切换
    $(document).on("click", ".ssetrand .eansw", function () {
        if ($(this).hasClass("eanswin")) { return false; } //已是当前
        $(".eanswin").removeClass("eanswin"); $(this).addClass("eanswin");
        seteviewr();
    })

    //教师模块3====系统设置  随机练习设置  单元习题设置或取消(双击切换)
    $(document).on("dblclick", ".ssetrand .eansw", function () {
        if ($("#setrandstart").length > 0) { return false; }
        $(this).toggleClass("danswsel");
    })

    //教师模块3====系统设置  随机练习设置  单元习题设置清除(清理所有选中)
    $(document).on("click", "#setrandunitcls", function () {
        if ($("#qulistarear .danswsel").length < 1) { return false; }
        if (confirm("清除当前单元全部已选择随机习题？")) { $("#qulistarear .eansw").removeClass("danswsel"); }
    })

    //教师模块3====系统设置  随机练习设置  保存单元设置(询问)
    $(document).on("click", "#setrandunitsave", function () {
        if ($("#qulistarear .eansw").length < 1) { return false; }
        var $titile = "单元随机题保存设置"; var $okmode = 311;
        var $bodytxt = "确认 " + ($("#qulistarear .danswsel").length < 1 ? "清除" : "更新") + "本单元随机题选择？";
        funxztmodal($titile, $bodytxt, $okmode);    // setrandunitsave()
    })

    //教师模块3====系统设置  随机练习设置  保存单元设置(确认)
    function setrandunitsave() {
        var $unit = $("#qulistarear").attr("data-unit"); var $qulist = "0";
        $("#qulistarear .danswsel").each(function () { $qulist += "," + $(this).attr("data-qn"); })
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setrandunitsave.ashx", type: "POST", //async: false,
            data: { unit: $unit, qulist: $qulist, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("更新单元随机习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("单元随机习题数据已更新！"); setrandloadall(); break;
                    case "dberror": proruntip("更新单元随机习题数据失败！"); break;
                    case "nlogin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    case "admin": proruntip("要求管理员身份登录！"); $(this).remove(); break;
                    default: proruntip("更新单元随机习题数据发生异常！！"); break;
                }
            }
        })
    }

    //教师模块3====系统设置  随机练习设置  保存全局设置
    $(document).on("click", "#setrandsetsave", function () {
        var reg = /^[0-9]*$/;
        var $rnum = $("#txtrandnum").val(); //单元入选习题数
        if ($("#txtrandnum").val().trim() == "" || $("#txtrandnum").val().trim() == "0") {
            $rnum = 0; $("#spansetinfo").html("设置为禁止随机练习！");
        }
        else {
            if (!reg.test($("#txtrandnum").val().trim())) {
                $("#spansetinfo").html("单元入选习题数必须为数字！"); return false;
            }
            $rnum = $("#txtrandnum").val().trim();
            if ($rnum < 2 || $rnum > 15) { $("#spansetinfo").html("单元入选习题数范围为 2-15 ！"); return false; }
        }
        var $rtime; //完成总时间
        if ($("#txtrandtime").val().trim() == "") { $rtime = 0; }
        else {
            if (!reg.test($("#txtrandtime").val().trim())) {
                $("#spansetinfo").html("完成总时间必须为数字！"); return false;
            }
            $rtime = $("#txtrandtime").val().trim();
        }
        var $examminpro = 50;   //准确率
        if ($("#txtrandminbfb").val().trim() == "") { $examminpro = 50; }
        else {
            if (!reg.test($("#txtrandminbfb").val())) {
                $("#spansetinfo").html("提交准确率必须为数字！"); return false;
            }
            $examminpro = $("#txtrandminbfb").val().trim();
            if ($examminpro < 50) { $("#spansetinfo").html("提交准确率最小值为50 ！"); return false; }
        }

        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/setrandsaveset.ashx", //async: false,
            type: "POST", data: { rnum: $rnum, rtime: $rtime, minpro: $examminpro, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("更新随机设置数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {               // console.log(data);
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("随机设置数据已保存更新！"); calcrandset(); break;
                    case "invalid": proruntip("更新随机设置数据必须为数字！"); break;
                    case "dberror": proruntip("更新随机设置数据失败！"); break;
                    case "admin": proruntip("要求管理员身份登录！"); break;
                    case "nlogin": alert("当前登录已无效，请重新登录！"); location.reload(); break;
                    default: proruntip("更新随机设置数据发生异常！！"); break;
                }
            }
        })
    })

    //教师模块3====系统设置  数据处理  --------------------------------------------------------
    //教师模块3====系统设置  数据处理界面
    $(document).on("click", "#sysdataclear", function () {
        var $rnt = new Date().getTime();
        $("#runarea").html("<div style='margin:15vh auto;'><img src='css/loading.gif' /></div>");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/sysdataclear.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divjs").html("<p class='perr' >加载数据处理界面出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) { $("#runarea").html(data); }
        })
    })

    //教师模块3====系统设置  数据处理  初次点击，检查权限，加载相关数据
    $(document).on("click", "#datacleartb :input", function () {
        $("#sysclsModal").modal({ backdrop: "static" });
        var $titile = $(this).parent().prev().html();
        var $clstxt = $(this).parent().next().html();
        $("#sysclsModal .modal-title").html($titile);
        var $clsval = $(this).attr("data-val");
        $("#sysclsModal .modal-body #scrutitle").html($clstxt);
        $("#sysclsModal .modal-body #scrucontent").html("");
        $("#sysclsModal").show();

        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/sysdatascru-a.ashx", type: "Post", data: { val: $clsval, n: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#sysclsModal .modal-body #scrucontent").html("加载出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "nlogin":
                        alert("当前操作需教师或管理员身份"); location.reload(); break;
                    case "admin": $("#sysclsModal .modal-body #scrucontent").html("当前操作需管理员身份"); break;
                    case "ok":
                        var runhtm = "";
                        switch ($clsval) {
                            case "sqd":
                                runhtm = '<div style="width:100%; text-align:center;"><button type="button" data-val="sqd" class="btn btn-primary btn-sm">清理学生已提交习题数据</button></div>';
                                $("#sysclsModal .modal-body #scrucontent").html(runhtm);
                                break;
                            case "srd":
                                runhtm = '<div style="width:100%; text-align:center;"><button type="button" data-val="srd" class="btn btn-primary btn-sm">清理随机练习成绩数据</button></div>';
                                $("#sysclsModal .modal-body #scrucontent").html(runhtm);
                                break;
                            case "sed":
                            case "exp":
                                var $dataarr = $tmpdata.examdata.split("|");
                                var $selhtm = '<div style="width:100%; text-align:center;"> <select class="form-control custom-select" id="clsexlist"><option value="0">请选择练习卷</option>';
                                for (var i = 0; i < $dataarr.length; i++) {
                                    var $tmparr = $dataarr[i].split(",");// id,title |next
                                    $selhtm += ' <option value=' + $tmparr[0] + '>' + $tmparr[1] + '</option> ';
                                }
                                if ($clsval == "sed") {
                                    runhtm = $selhtm + '</select></div><div style="width:100%; text-align:center;"><button type="button" data-val="sed" class="btn btn-primary btn-sm">清理练习卷成绩数据</button></div>';
                                }
                                else {
                                    runhtm = $selhtm + '</select></div><div style="width:100%; text-align:center;"><button type="button" data-val="exp" class="btn btn-primary btn-sm">清理练习试卷+学生成绩数据)</button></div>';
                                }
                                $("#sysclsModal .modal-body #scrucontent").html(runhtm);
                                break;
                            case "qul":
                                runhtm = '<div style="width:100%; text-align:center;"><button type="button" data-val="qul" class="btn btn-primary btn-sm">清理题库已标记删除习题</button></div>';
                                $("#sysclsModal .modal-body #scrucontent").html(runhtm);
                                break;
                            case "pic":
                                if ($tmpdata.imgcount > 0) {
                                    $("#sysclsModal .modal-body #scrucontent").html($tmpdata.imgdata);
                                    var $dataarr = $tmpdata.imgdata.split("|");
                                    var $selhtm = "";
                                    for (var i = 0; i < $dataarr.length; i++) {
                                        var $tmparr = $dataarr[i].split(",");// id,filename |next
                                        $selhtm += ' <div> <img src=images/' + $tmparr[1] + '></img></div> ';
                                    }
                                    var $runhtm = "<div id='divimglistb' class='d-flex flex-row divimglist'>" + $selhtm + "</div>";
                                    $runhtm += ['<div style="width:28%; text-align:center;">',
                                        '<div style="margin-bottom:20px;">单击图像进行选择或取消选择<br>(每次清理最多10张)<br>',
                                        '已选择清理图像共：<span id="selclsimg">0</span></div>',
                                        '<button type="button" data-val="pic" class="btn btn-primary btn-sm">清理选中图像</button></div>'].join("");
                                    $("#sysclsModal .modal-body #scrucontent").html($runhtm);
                                }
                                else {
                                    $("#sysclsModal .modal-body #scrucontent").html("未发现上传的图像文件，无须清理！");
                                }
                                break;
                        }
                        break;
                    case "dberror": $("#sysclsModal .modal-body #scrucontent").html("读取相关数据出错！"); break;
                    case "Error": alert("非法参数！"); location.reload(); break;
                    default: $("#sysclsModal .modal-body #scrucontent").html(data);
                }
            }
        })
    })

    //教师模块3====系统设置  数据处理  清理图像 模态窗口，图像单击，切换选中状态
    $(document).on("click", "#divimglistb img", function () {
        $(this).parent().toggleClass("modimgsel");
        if ($(".modimgsel").length > 10) { $(this).parent().toggleClass("modimgsel"); }
        $("#selclsimg").html($(".modimgsel").length);
    })

    //教师模块3====系统设置  数据处理  清理图像 模态窗口，确认清除
    $(document).on("click", "#sysclsModal .modal-body #scrucontent button", function () {
        var $clsval = $(this).attr("data-val");
        var $clsdata = "nonpara";  // sqd srd qul
        switch ($clsval) {
            case "sed":
            case "exp":
                var $clsdata = $("#clsexlist option:selected").val();
                if ($clsdata < 1) { proruntip("请选择需清理的练习卷"); return false; }
                break;
            case "pic":
                var $selcount = $(".modimgsel").length;
                if ($selcount < 1) { proruntip("请选择需清理的图像！"); return false; }
                if ($selcount > 10) { proruntip("每次清理最多10张！"); return false; }
                $clsdata = "delimglist";
                $(".modimgsel").each(function () {
                    $clsdata += "," + $(this).children(0).attr("src").replace("images/", "");
                })
                break;
        }

        if (!confirm("确认清理当前数据？清理数据请慎重！清理数据请慎重！")) { return false; }
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/sysset/sysdatascru-b.ashx", type: "Post", data: { mode: $clsval, clsdata: $clsdata, n: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#sysclsModal .modal-body #scrucontent").html("执行清理程序出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "nlogin":
                        alert("当前操作需教师或管理员身份"); location.reload(); break;
                    case "admin": $("#sysclsModal .modal-body #scrucontent").html("当前操作需管理员身份"); break;
                    case "ok":
                        proruntip("清理操作已执行！");
                        switch ($clsval) {
                            case "sqd": case "srd": case "qul": $("#scrucontent button").remove(); break;
                            case "sed": case "exp": $("#clsexlist option:selected").remove(); break;
                            case "pic": $(".modimgsel").remove(); $("#selclsimg").html("已清理"); break;
                        }
                        break;
                    case "dberror": $("#sysclsModal .modal-body #scrucontent").html("清理相关数据出错！"); break;
                    case "Error": alert("非法参数！"); location.reload(); break;
                    default: $("#sysclsModal .modal-body #scrucontent").html(data);
                }
            }
        })
    })


    //教师模块3====题库建设==================================================================================
    //教师模块3====题库建设 界面初始化
    //题库建设功能已下线：入口菜单与 xexpand/ques/xqueditui.htm、xquimgsetui.htm、qulist*.ashx、
    //quimgload.ashx、quunitsload.ashx、xztimageup.ashx 均已删除，故此处不再绑定 #questionedit 入口。
    //下方函数保留为历史代码（无调用入口），如需清理请连同自定义模态的 300/301/302/303 分支一并核对。

    //教师模块3====题库建设 初始化界面，编辑环境恢复
    function reseteditgui() {
        $("#divqus2").html("习题未加载！！"); $("#divquinfo").html("习题信息"); $("#queditcodearea").html("习题未加载！！");
        $("#divansw2 input").prop("checked", false); $("#divansw2 input").next().html("&nbsp;");
        $("#divansw2 :radio").prop("checked", false); $("#divansw2 :checkbox").prop("checked", false);
        $("#eanswequtxt,#queditarea input[type='text']").val("");
        $("#queditarea img").attr("src", "css/noimg.png");
    }

    //教师模块3====题库建设 编辑浏览模式切换按钮绑定 bootstrapSwitch，界面初始化调用
    function setmodeswitch() {
        $("input[name='modeswitch']").bootstrapSwitch({
            onText: "浏览", offText: "编辑", onColor: "success", offColor: "danger", size: "small", labelText: "",
            onSwitchChange: function (event, state) { //监听switch change事件，
                $("#queditmenubar button,#queditsaveone,#selqulayer").attr("disabled", state);
                $("#queditarea input,#eanswequtxt").attr("disabled", state);
            }
        })
    }

    //教师模块3====题库建设 习题难度标记
    $(document).on("click", "#chkbtnqly", function () {
        if ($(this).prop("checked")) {
            $(".eansw").each(function () {
                var $lay = $(this).attr("data-ql");
                $(this).addClass("qulayer" + $lay);
            })
        }
        else { $(".eansw").removeClass("qulayer1 qulayer2 qulayer3"); }
    })

    //教师模块3====题库建设 模态窗口，图像设置界面，加载图像列表json，初始化上传控件，调用appendimgflex以显示图像
    function loadimgsetui() {
        var $rnt = new Date().getTime(); //var $bodytxt = "";$bodytxt += data;
        $.ajax({
            url: "xexpand/ques/xquimgsetui.htm", type: "GET", data: { n: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#imgModal .modal-body").html("加载图像设置窗口出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $("#imgModal .modal-body").html(data);
                $("#imgModal .modal-title").html("习题内容与选项图像设置");
                imgupbtnset(); //uploadifive settings     
                loadimglist();
            }
        })
    }

    //uploadifive settings
    function imgupbtnset() {
        $("#upimg").uploadifive({
            'uploadScript': 'xexpand/xztimageup.ashx', 'buttonText': '选择文件',
            'buttonClass': 'btn-info bt-sm', //'height': 32,
            'auto': false, 'multi': true,
            'fileSizeLimit': '2MB', 'fileType': new Array("image/jpeg", "image/png", "image/gif"),
            'queueSizeLimit': 5,//队列中最大数量
            'uploadLimit': 100, //一次能够上传的最大文件数
            'simUploadLimit': 1, 'removeCompleted': true, //'overrideEvents': ['onSelectError'],
            'onFullback': function () {
                alert("你的浏览器版本不支持HTML5方式文件上传！");
            },
            //'onSelect': function (queue) { ; },
            'onError': function (errorType, file) {
                switch (errorType) {
                    case "FORBIDDEN_FILE_TYPE": proruntip(file.name + "：不支持的文件格式");
                        $('#upimg').uploadifive('cancel', file); break;
                    case "FILE_SIZE_LIMIT_EXCEEDED": proruntip(file.name + " ：文件大小超过上传限制！");
                        $('#upimg').uploadifive('cancel', file); break;
                    case "QUEUE_LIMIT_EXCEEDED"://queueSizeLimit，单次队列数量限制，源js已提示 chrome选择同一批文件时只提示源js中的一次
                        proruntip("任务数量超出每次上传总数限制"); break;
                    case '404_FILE_NOT_FOUND':
                        proruntip(errorType + "：文件未上传成功/文件夹不存在"); break;
                    default:
                        proruntip('错误： ' + errorType); $('#upimg').uploadifive('cancel', file); break;
                }
            },
            'onAddQueueItem': function (file) {
                $("#upimgbtn").attr("disabled", false);
            },
            //'onUpload': function (filesToUpload) { // filesToUpload:需要上传的文件数,upload方法调用的上载操作期间触发一次
            // if (filesToUpload < 1) { alert("未选择任何文件"); return false; }//上传控制已处理，不会处理到这条
            //},
            'onCancel': function () { //alert('The file ' + file.name + ' was cancelled!');
                if (file.size < 1) $("#upimgbtn").attr("disabled", true);
            },
            'onUploadComplete': function (file, data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok"://data 返回文件名或执行信息  //$("#imgsetmsg").append("<br>" + $tmpdata.Msg);
                        appendimgflex($tmpdata.Msg);//上传成功则追加图像到顶端
                        break;
                    case "invalid-ext"://仅允许jpeg/jpg/png，上传前mime过滤，后台检测确保未上传不支持的文件
                        proruntip("文件格式不符合要求,未上传"); break;
                    case "uppath": proruntip("文件夹创建失败！"); break;
                    case "zero": proruntip("零字节文件！"); break;
                    case "error": proruntip("保存文件信息出现错误！"); break;
                    default: proruntip("上传文件出错！！"); break;
                }
            },
            'onQueueComplete': function () {
                proruntip("所选文件上传结束"); $("#upimgbtn").attr("disabled", false);//自动上传才执行？
            }
        })
    }

    //教师模块3====题库建设 模态窗口，图像设置界面，加载图像列表
    function loadimglist() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/ques/quimgload.ashx", type: "POST", data: { n: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divimglist").html("<p class='perr' style='width:100%;'> 加载图像数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        if ($tmpdata.Imgcount == "0") { $("#divimglist").html("暂无上传的图像数据可使用！"); }
                        else {
                            $("#divimglist").html("");
                            appendimgflex($tmpdata.Imglist); //显示图像到模态窗左侧
                        }
                        break;
                    case "zero": $("#divimglist").html("暂无上传的图像数据可使用！"); break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break;
                }
            }
        })
    }

    //教师模块3====题库建设 模态窗口，图像设置界面，上传图像区域切换
    $(document).on("click", "#addimgbtn", function () { $(this).parent().prev().toggle(); })

    //教师模块3====题库建设 模态窗口    左侧flex列表前置图像文件，图像上传追加成功时调用
    function appendimgflex(filename) {
        if ($("#divimglist img").length == 0) { $("#divimglist").html(""); }
        var $files = filename; var filearr = $files.split('|');
        for (var i in filearr) {
            var imghtm = '<div><img src="images/ImgUrl" /></div>';
            $("#divimglist").prepend(imghtm.replace("ImgUrl", filearr[i]));
        }
    }

    //教师模块3====题库建设 新增习题 点击事件 //单元新增习题数据并更新列表
    $(document).on("click", "#queditaddone", function () {
        var $unitval = $("#unitlist option:selected").val();
        if ($unitval == 0) { proruntip("请选择单元加载相关习题"); return false; }
        var $titile = "习题新增"; var $okmode = 300;
        var $bodytxt = "<p>当前单元新增未编辑内容习题？</p>" +
            "<label><input id='rbtnqma' type='radio' name='rbtnqm'  value='1' checked='true' />单选题</label>" +
            "<label><input id='rbtnqmb' type='radio' name='rbtnqm'  value='2' />复选题</label>" +
            "<p class='text-info'>新增习题无具体内容，请及时编辑修改！</p><p>确定新增习题？</p>";
        funxztmodal($titile, $bodytxt, $okmode);
    })

    //教师模块3====题库建设 新增习题  函数  300确定
    function funqueditaddone(xztmode) {
        var $unitval = $("#unitlist option:selected").val();
        $.ajax({
            url: "xexpand/ques/qulistaddone.ashx", type: "POST", data: { n: $unitval, m: xztmode },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("新增习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                switch (data) {
                    case "ok": proruntip("已新增单元习题，请及时编辑内容！"); funloadunitlist($unitval); break;
                    case "error": proruntip("新增单元习题失败！"); break;
                    case "admin": alert("当前操作需教师或管理员身份登录！"); location.reload(); break;
                    default: proruntip("新增单元习题出现异常！"); break;
                }
            }
        })
    }

    //教师模块3====题库建设 单元下拉列表单击 ，加载单元习题列表 调用funloadunitlist()
    $(document).on("change", "#unitlistarea #unitlist", function () {
        var $unitval = $("#unitlist option:selected").val();
        if ($unitval > 0) { funloadunitlist($unitval); }
    })

    //教师模块3====题库建设 加载单元习题列表时调用，并调用题号点击事件
    function funloadunitlist(unitnum) {
        $.ajax({
            url: "xexpand/ques/qulistloadall.ashx", type: "POST", data: { n: unitnum },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载单元题库数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#eunitinfo").html("单元(知识点)：" + unitnum + "，习题数： " + $tmpdata.counts);
                        var $listarr = $tmpdata.data.split("|");
                        if ($listarr.length > 1) {
                            var $tmphtml = ""; $("#qulistarea").html("");
                            var len = $listarr.length
                            for (var i = 1; i < len; i++) {
                                var $idlayarr = $listarr[i].split("-");
                                $tmphtml = '<span class="eansw" data-qn="' + $idlayarr[0]
                                    + '" data-ql="' + $idlayarr[1] + '" id="tli' + $idlayarr[0] + '">' + i + '</span>';
                                $("#qulistarea").append($tmphtml);
                            }
                            if ($("#chkbtnqly").prop("checked")) {
                                $(".eansw").each(function () {
                                    var $lay = $(this).attr("data-ql");
                                    $(this).addClass("qulayer" + $lay);
                                })
                            }
                            $(".eansw").eq(0).click();//自动加载第1题，调用点击事件
                        }
                        else {
                            $("#qulistarea").html("当前单元未找到习题！");
                            proruntip("当前单元未找到习题！"); reseteditgui();
                        }
                        break;
                    case "dberror": proruntip("加载单元题库数据失败");
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break
                    default: proruntip("加载单元题库数据出现异常！");

                }
            }
        })
    }

    //教师模块3====题库建设 题号点击事件，调用区域初始化reseteditgui，并调用函数seteview加载试题
    $(document).on("click", "#qulistarea .eansw", function () {
        if ($(this).hasClass("eanswin")) { return false; };
        $(this).addClass("eanswin").siblings().removeClass("eanswin");
        reseteditgui(); //初始化界面，防止加载延迟影响
        seteview();
    })

    //教师模块3====题库建设 加载试题函数调用，选中试题加载后二级调用seteditcode()设置编辑区与代码区的内容
    function seteview() {
        var $xztid = $(".eanswin").attr("data-qn");//题号ID
        $("#divquinfo").html("习题后台数据编号：" + $xztid);
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/ques/qulistloadone.ashx", type: "POST", data: { xztid: $xztid, r: $rnt }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divqus2").html("读取习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                switch (tmpdata.Stat) {
                    case "ok"://编辑区
                        $("#divqus2").html(tmpdata.ques); //Q
                        $("#rbtnea").next().html(tmpdata.qa); //A
                        $("#rbtneb").next().html(tmpdata.qb); //B
                        $("#rbtnec").next().html(tmpdata.qc); //C
                        $("#rbtned").next().html(tmpdata.qd); //D
                        $("#eanswez").html(tmpdata.qz.toUpperCase());//A
                        $("#selqulayer").prop("value", tmpdata.ql);//L
                        $("#queditdelone").css("pointer-events", tmpdata.fd == 0 ? "none" : "");//Del
                        var $allsel = "ABCD"; var $qoksel = -1;
                        switch (tmpdata.qm) {
                            case "1":
                                $("#divansw2 input[name='rbtnn']").prop("type", "radio");
                                $("#queditarea input[name='rbtnm']").prop("type", "radio");
                                $("#divansw2 :radio").prop("checked", false);
                                $("#queditarea :radio").prop("checked", false);
                                $qoksel = $allsel.indexOf(tmpdata.qz.toUpperCase());
                                $("#divansw2 :radio").eq($qoksel).prop("checked", true);
                                $("#queditarea :radio").eq($qoksel).prop("checked", true);
                                break;
                            case "2":
                                $("#divansw2 input[name='rbtnn']").prop("type", "checkbox");
                                $("#queditarea input[name='rbtnm']").prop("type", "checkbox");
                                $("#divansw2 :checkbox").prop("checked", false);
                                $("#queditarea :checkbox").prop("checked", false);
                                var $stxz = tmpdata.qz.toUpperCase();
                                for (i = 0; i < $stxz.length; i++) {
                                    $qoksel = $allsel.indexOf($stxz.substring(i, i + 1));
                                    $("#divansw2 :checkbox").eq($qoksel).prop("checked", true);
                                    $("#queditarea :checkbox").eq($qoksel).prop("checked", true);
                                }
                                break;
                        }
                        $("#queditarea img").attr("src", "css/noimg.png");
                        seteditcode(); //设置queditcodearea代码区与编辑区内容 
                        break;
                    case "zero":
                        proruntip("习题数据不存在，请确认是否已删除！");
                        $("#divqus2").html("习题数据不存在，当前习题未加载！！"); break;
                    case "admin": alert("单元编辑操作要求管理员或教师身份登录！"); location.reload(); break;
                }
            }
        })
    }

    //教师模块3====题库建设 加载选中试题时设置编辑区与代码区的内容 seteditcode()，二级调用，
    // 调用settxtimgpara 设置图像参数值 ，返回数组:混排值，宽度值
    function seteditcode() {
        setqueditcodearea();//代码区 queditcodearea

        $("#queditarea img").prop("src", "css/noimg.png").attr({ "data-timg": "FF", "data-imgw": 0 });//默认参数，无图像
        //题干编辑区
        var $quimglen = $("#divqus2 img").length;
        $("#eanswsimg img").show(); $("#eanswsimg img").eq($quimglen).nextAll().hide();//只保留一个可能的新增
        var $imghtm = ""; var $qtxt = ""; var paraarr = "";
        $imghtm = $("#divqus2").html(); $qtxt = $("#divqus2").text(); $("#eanswequtxt").val($qtxt);
        $("#divqus2 img").each(function (index) {
            paraarr = settxtimgpara($imghtm, $qtxt, index); //调用设置参数值 ，返回数组:混排值，宽度值
            $("#eanswsimg img").eq(index).prop("src", $(this).prop("src"));
            $("#eanswsimg img").eq(index).attr({ "data-timg": paraarr[0], "data-imgw": paraarr[1] });
            if (index == 0) { $("#eanswsimg img").eq(0).nextAll().attr("data-timg", paraarr[0]); }//强制跟随(处理新增图像)。
        })

        //各选项，each 合并处理简化
        $imghtm = $("#rbtnea").next().html(); $qtxt = $("#rbtnea").next().text(); $("#eanswea").val($qtxt);
        if ($("#rbtnea").next().children("img").length > 0) {
            $("#eanswea").next().attr("src", $("#rbtnea").next().children("img").attr("src"));
            paraarr = settxtimgpara($imghtm, $qtxt, -1);
            $("#eanswea").next().attr({ "data-timg": paraarr[0], "data-imgw": paraarr[1] });
        }
        $imghtm = $("#rbtneb").next().html(); $qtxt = $("#rbtneb").next().text(); $("#eansweb").val($qtxt);
        if ($("#rbtneb").next().children("img").length > 0) {
            $("#eansweb").next().attr("src", $("#rbtneb").next().children("img").attr("src"));
            paraarr = settxtimgpara($imghtm, $qtxt, -1);
            $("#eansweb").next().attr({ "data-timg": paraarr[0], "data-imgw": paraarr[1] });
        }
        $imghtm = $("#rbtnec").next().html(); $qtxt = $("#rbtnec").next().text(); $("#eanswec").val($qtxt);
        if ($("#rbtnec").next().children("img").length > 0) {
            $("#eanswec").next().attr("src", $("#rbtnec").next().children("img").attr("src"));
            paraarr = settxtimgpara($imghtm, $qtxt, -1);
            $("#eanswec").next().attr({ "data-timg": paraarr[0], "data-imgw": paraarr[1] });
        }
        $imghtm = $("#rbtned").next().html(); $qtxt = $("#rbtned").next().text(); $("#eanswed").val($qtxt);
        if ($("#rbtned").next().children("img").length > 0) {
            $("#eanswed").next().attr("src", $("#rbtned").next().children("img").attr("src"));
            paraarr = settxtimgpara($imghtm, $qtxt, -1);
            $("#eanswed").next().attr({ "data-timg": paraarr[0], "data-imgw": paraarr[1] });
        }
    }

    //代码区 queditcodearea
    function setqueditcodearea() {
        var $code = "Q：" + $("#divqus2").html(); $("#queditcodearea").html(setcodeltgt($code));
        $code = "A：" + $("#rbtnea").next().html(); $("#queditcodearea").append("<br/>" + setcodeltgt($code));
        $code = "B：" + $("#rbtneb").next().html(); $("#queditcodearea").append("<br/>" + setcodeltgt($code));
        $code = "C：" + $("#rbtnec").next().html(); $("#queditcodearea").append("<br/>" + setcodeltgt($code));
        $code = "D：" + $("#rbtned").next().html(); $("#queditcodearea").append("<br/>" + setcodeltgt($code));
    }

    function setcodeampltgt(code) { return code.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;"); }
    function setcodeltgt(code) { return code.replace(/</g, "&lt").replace(/>/g, "&gt"); }

    //教师模块3====题库建设 图文设置及参数值 //设置编辑区与代码区的内容，有图片时三级调用
    function settxtimgpara(imghtm, qtxt, index) {
        var $imghtm = imghtm.trim(); var $qtxt = qtxt.trim();
        var $brindex = -1; var $widthindex = -1;// -1 无<br>不换行,未设置宽度
        var $rlbr = "FF"; var $imgw = 0;//默认值
        $txtindex = $imghtm.indexOf($qtxt);//是否图像前置,0=无图像
        $rlbr = ($txtindex == 0 ? "FF" : "TF"); //if ($txtindex == 0) { $rlbr = "FF"; } else { $rlbr = "TF"; }
        //前置与换行
        $imghtm = $imghtm.replace($qtxt, "").trim(); //去除文本，并清理标签前后可能的空格
        $brindex = $imghtm.indexOf("<br>"); //查找<br>位置，无图像=-1，忽略，保留前一处理结果
        if ($brindex == 0) {
            $rlbr = "FT";   //0=<br>在图片前，图片未前置，有换行，Txt br Img
        } else if ($brindex > 10) {
            $rlbr = "TT";   // <br>在图片后，img代码有一定长度，至少大于10，图片前置，且换行， Img br Txt
        }
        //宽度
        if (index > -1) {  //题干可能多图<img style=width:11 ><img style=width:22 >   //取图像代码
            $imghtm = $("#divqus2 img").eq(index).prop("outerHTML");
        }
        $widthindex = $imghtm.indexOf("width:"); //大于1=图片
        if ($widthindex > 1) {
            $imghtm = $imghtm.substring($widthindex); //取图片宽度代码后内容，src中有数字需过滤。
            $imgw = $imghtm.replace(/[^\d]/g, ""); //正则保留数字，宽度值
        }
        var xparaarr = new Array($rlbr, $imgw); return xparaarr;
    }

    //教师模块3====题库建设 习题图片点击事件，打开模态窗口
    $(document).on("click", "#queditarea img", function () {
        if ($(".eanswin").length == 0) { return false; }
        if ($("input[name='modeswitch']").is(":checked")) { return false; }

        $("#imgModal").modal({ backdrop: "static" });
        var $tmpid = $(this).index("#queditarea img");
        $("input[name='imgrbtg']").eq($tmpid < 4 ? 0 : $tmpid - 3).prop({ "checked": true, "disabled": false });
        if ($tmpid == 1 || $tmpid == 2 || $tmpid == 3) { $("#chkbntemqa,#chkbntemqb").prop("disabled", true); }
        else { $("#chkbntemqa,#chkbntemqb").prop("disabled", false); }

        $("#imgdefwsize").html("0");
        var $imgsrc = $(this).attr("src"); $imgsrc = $imgsrc.substring($imgsrc.lastIndexOf("/") + 1);
        //console.log($imgsrc);
        if ($imgsrc == "noimg.png") {
            $("#imgsrcinfo").html("请选择图像应用到习题"); $("#imgdefwsize").html("?");
            $("#btnsetimg").attr({ "data-src": "noimg", "data-setid": $tmpid });
        }
        else {
            $("#imgsrcinfo").html($imgsrc);
            var $imgsetw = $(this).attr("data-imgw");
            $("#imgsetwidth").val($imgsetw == "0" ? "" : $imgsetw);
            $("#imgsetwsize").html($imgsetw == "0" ? "默认" : $imgsetw);
            $("#chkbntemqa").prop("checked", $(this).attr("data-timg").substring(0, 1) == "T");
            $("#chkbntemqb").prop("checked", $(this).attr("data-timg").substring(1) == "T");

            $("#btnsetimg").attr({ "data-src": $imgsrc, "data-setid": $tmpid });//保存当前点击图片序号，应用于更新
            getimgW($(this).attr("src"), function (w, h) {
                $("#imgdefwsize").html(w);
                if (w == -1) { proruntip("原选择的图像不存在，请及时更改！"); }
            })
        }
    })

    //教师模块3====题库建设 模态窗口，图像上传，确认上传点击，前置检查，无错误则调用上传控件upload函数
    $(document).on("click", "#upimgbtn", function () {
        var $filecount = $(".filename").length
        if ($filecount < 1) { proruntip("请选择要上传的照片！"); return false; }

        //$("#imgsetmsg").html("");
        var reg = new RegExp("(.jpg|.jpeg|.png)$");//mime格式过滤范围过大，限制指定扩展名文件，过滤
        var fileext = ""; var extok = true;
        $(".filename").each(function (i) {
            fileext = /\.[^\.]+$/.exec($(this).text().toLowerCase());
            if (!reg.test(fileext)) {
                extok = false;
                proruntip($(this).text() + " 已取消上传!");
                $('#upimg').uploadifive('cancel', $('.uploadifive-queue-item').eq(i).data('file'));//取消
            }
        });
        if (!extok) {
            //$("#imgsetmsg").append("只允许 ( .jpg .jpeg .png ) 格式的文件上传");
            proruntip("检查到不支持上传的文件类型，请重新选择文件上传！"); return false;
        }
        var $upyn = false;
        if ($filecount >= 1) { $upyn = confirm("当前选择 " + $filecount + " 张照片，确定上传？"); }
        if ($upyn == false) return false;

        $(this).attr("disabled", true);//上传开始后避免重复点击
        $('#upimg').uploadifive('upload');
    })

    //教师模块3====题库建设 模态窗口，图像单击选中，双击选用
    $(document).on("click", "#divimglist img", function () {
        $(".modimgsel").removeClass("modimgsel");
        $(this).parent().addClass("modimgsel");
    })
    $(document).on("dblclick", "#divimglist img", function () {
        $("#imgsrcinfo").fadeOut(500);
        var $imgw = 0; var $imgsrc = $(this).attr("src");
        getimgW($imgsrc, function (w, h) {
            $imgw = w; $("#imgdefwsize").html($imgw);
            if ($imgw == -1) { proruntip("图像文件已删除，无法使用！"); return false; }
            var $setsize = (0 + $("#imgsetwidth").val()) * 1; //取设置值
            if ($setsize > 0 & $imgw > $setsize) { ; } //选择图像宽度大于设置值，保留设置值，否则使用原始值
            else { $("#imgsetwsize").html("默认"); $("#imgsetwidth").val(""); }
            $imgsrc = $imgsrc.substring($imgsrc.lastIndexOf("/") + 1);
            $("#imgsrcinfo").html($imgsrc); //只要文件名
            $("#imgsrcinfo").slideDown(1000);
            $("#btnsetimg").attr("data-src", $imgsrc);
        })
    })

    //获取图片宽高     //不使用缓存，确保以后使用 //console.log(img.naturalWidth);
    function getimgW(url, callback) {
        var img = new Image(); img.src = url;
        img.onload = function () { callback(img.width, img.height); };
        img.onerror = function () { callback(-1, -1); }
        //if (img.complete) { callback(img.width, img.height); }
    }

    //教师模块3====题库建设 模态窗口，图像大小 + - 设置，步长值=10
    $(document).on("click", "#divimgset .chgsize", function () {
        var $n = 10;//宽度调整步长
        var $thisid = $(this).index("#divimgset .chgsize");
        var $defsize = $("#imgdefwsize").text() * 1;
        var $setsize = (0 + $("#imgsetwidth").val()) * 1; //取设置值
        $setsize = $setsize == 0 ? $defsize : $setsize; //未设置时取原始值
        $setsize = $setsize > 600 ? 600 : $setsize;  //最大不能超过600
        switch ($thisid) {
            case 0://缩小
                $setsize = $setsize - $n > 0 ? $setsize - $n : 0; break;
            case 1: //放大
                $setsize = $setsize + $n > 600 ? 0 : $setsize + $n; break;
        }
        $setsize = Math.round($setsize / 10) * 10; //圆整到10，仅为设置值美观而已
        $("#imgsetwidth").val($setsize > 0 ? $setsize : "");
        $("#imgsetwsize").html($setsize > 0 ? $setsize : "默认");
    })

    //教师模块3====题库建设 模态窗口， 清理图像btnsetimgdel，调用【应用】按钮点击事件
    $(document).on("click", "#btnsetimgdel", function () {
        var $imgsrc = $("#btnsetimg").attr("data-src");
        if ($imgsrc != "noimg") {
            $("#btnsetimg").attr({ "data-src": "noimg" });
            var $setid = $("#btnsetimg").attr("data-setid");
            if (($setid < 4 & $("#eanswsimg img").eq(2).attr("data-src") == "css/noimg.png") || ($setid > 3)) {
                $("#chkbntemqa,#chkbntemqb").prop("checked", false);
            }
            $("#btnsetimg").click();
        }
        $("#imgModal").modal('hide');
    })

    //教师模块3====题库建设 模态窗口，应用图像，设置编辑内容，调用混排预处理resetqutxt、更新编辑区代码区seteditcode
    // <img src="images/123.png" style="width:123px">
    $(document).on("click", "#btnsetimg", function () {
        var $imghtml = ""; var $imgw = "";
        var $imgsrc = $(this).attr("data-src");
        var $setid = $(this).attr("data-setid");
        if ($imgsrc == "noimg") { ; }  //没有使用图像          
        else {
            if ((0 + $("#imgsetwidth").val()) * 1 > 0) { $imgw = ' style="width:' + $("#imgsetwidth").val() * 1 + 'px"'; }
            $imghtml = '<img src="images/' + $imgsrc + '" ' + $imgw + '/>';
        }

        if ($setid < 4) {
            var $tmphtml = new Array("", "", "", "");
            $("#eanswsimg img").each(function (index) {
                var $tmpsrc = $(this).prop("src");
                $tmpsrc = $tmpsrc.substring($tmpsrc.lastIndexOf("/") + 1);
                if ($tmpsrc == "noimg.png") { $tmphtml[index] = ""; }  //没有使用图像          
                else {
                    $tmpimgw = "";
                    if ($(this).attr("data-imgw") * 1 > 0) { $tmpimgw = ' style="width:' + $(this).attr("data-imgw") * 1 + 'px"'; }
                    $tmphtml[index] = '<img src="images/' + $tmpsrc + '" ' + $tmpimgw + '/>';
                }
            })
            $tmphtml[$setid] = $imghtml;
            $imghtml = $tmphtml[0] + $tmphtml[1] + $tmphtml[2] + $tmphtml[3];
        }

        //应用于题目内容或选项
        resetqutxt($imghtml, $setid); //图文混排设置处理
        seteditcode(); //更新编辑区与代码区的内容
        $("#imgModal").modal('hide');
    })

    //更改图片设置后需更改相关代码位置，预处理，以备更新习题预览区、代码区，图文混排设置处理
    function resetqutxt(imghtml, setid) {
        var $imghtm = imghtml; var $setid = setid * 1;
        var $sethtm = ""; var $qutxt = "";//读取题目内容 #divqus2，1-4为选项
        switch ($setid) {
            case 0: case 1: case 2: case 3:
                $qutxt = $("#divqus2").text(); break;
            case 4: $qutxt = $("#rbtnea").next().text(); break;
            case 5: $qutxt = $("#rbtneb").next().text(); break;
            case 6: $qutxt = $("#rbtnec").next().text(); break;
            case 7: $qutxt = $("#rbtned").next().text(); break;
            default: break;
        }
        // 图像前置&图文换行
        if ($("#chkbntemqa").is(":checked")) { // 图像前置选中 //默认图像前置且图文换行
            if ($("#chkbntemqb").is(":checked")) { $sethtm = $imghtm + "<br/>" + $qutxt; }
            else { $sethtm = $imghtm + $qutxt; }
        }
        else { //仅换行，//默认文字在前不换行
            if ($("#chkbntemqb").is(":checked")) {
                if ($qutxt.length < 1) { $sethtm = $imghtm; }
                else { $sethtm = $qutxt + "<br/>" + $imghtm; }
            }
            else { $sethtm = $qutxt + $imghtm; }
        }
        //应用到预览区 //题干处理 //选项A-D
        switch ($setid) {
            case 0: case 1: case 2: case 3:
                $("#divqus2").html($sethtm); break;
            case 4: $("#rbtnea").next().html($sethtm); break;
            case 5: $("#rbtneb").next().html($sethtm); break;
            case 6: $("#rbtnec").next().html($sethtm); break;
            case 7: $("#rbtned").next().html($sethtm); break;
        }
    }

    //教师模块3====题库建设 文本框 监听，更新相关区域内容
    //$(document).on("change", "#queditarea input,#eanswequtxt", function () {;})
    $("body").on("propertychange input", "#queditarea input[type='text'],#eanswequtxt", function () {
        if ($(".eanswin").length == 0) { $(this).val(""); return false; }

        var $tmphtm = ""; var $tmptxt = $(this).val();  //当前编辑文本
        $tmptxt = setcodeampltgt($tmptxt);  //部分字符编码防html代码
        //当前文本编辑框应用到习题预览对应区域（替换更新原文本内容，保留原图像设置）
        var $tmpid = $(this).attr("id");
        switch ($tmpid) {
            case "eanswequtxt":
                $tmphtm = $("#divqus2").html(); $prevtxt = setcodeampltgt($("#divqus2").text());
                $("#divqus2").html($tmphtm.replace($prevtxt, $tmptxt)); break;
            case "eanswea":
                $tmphtm = $("#rbtnea").next().html(); $prevtxt = setcodeampltgt($("#rbtnea").next().text());
                $("#rbtnea").next().html($tmphtm.replace($prevtxt, $tmptxt)); break;
            case "eansweb":
                $tmphtm = $("#rbtneb").next().html(); $prevtxt = setcodeampltgt($("#rbtneb").next().text());
                $("#rbtneb").next().html($tmphtm.replace($prevtxt, $tmptxt)); break;
            case "eanswec":
                $tmphtm = $("#rbtnec").next().html(); $prevtxt = setcodeampltgt($("#rbtnec").next().text());
                $("#rbtnec").next().html($tmphtm.replace($prevtxt, $tmptxt)); break;
            case "eanswed":
                $tmphtm = $("#rbtned").next().html(); $prevtxt = setcodeampltgt($("#rbtned").next().text());
                $("#rbtned").next().html($tmphtm.replace($prevtxt, $tmptxt)); break;
        }
        setqueditcodearea();//代码区 queditcodearea
    });

    //教师模块3====题库建设 答案项更改
    $(document).on("click", "#queditarea input[name='rbtnm']", function () {
        var $answs = "ABCD"; var $answval = ""; var $index = -1;
        switch ($(this).attr("type")) {
            case "radio":
                $answval = $(this).val();
                $index = $answs.indexOf($answval);
                $("#divansw2 :radio").eq($index).prop("checked", true);
                break;
            case "checkbox":
                $("#queditarea :checkbox").each(function (index) {
                    $("#divansw2 :checkbox").eq(index).prop("checked", $(this).prop("checked"));
                    $answval += $(this).prop("checked") ? $(this).val() : "";
                })
                break;
        }
        $("#eanswez").html($answval);
    })

    //教师模块3====题库建设 保存习题 点击事件 queditsaveone 调用自定义模态窗口函数询问，302确认则调用保存函数 funqueditsaveone
    $(document).on("click", "#queditsaveone", function () {
        if ($(".eanswin").length == 0) { proruntip("请选择已有试题编辑保存！"); return false; }
        //内容检查，题干与选项都要求至少有文字或图片
        var $tmptxt = ""; var $txttf = 0; var $imgtf = 0; //题干检查
        $tmptxt = $("#eanswequtxt").val(); $tmptxt = $tmptxt.replace(/(^\s+)|(\s+$)/g, "");
        $txttf = $tmptxt.length > 0 ? 1 : 0; //排除所有空格的文字长度
        $imgtf = $("#divqus2 img").length == 0 ? 0 : 1;
        if (($txttf + $imgtf) == 0) { proruntip("习题题干必须含有文本或图片！"); return false; }
        var $optiontf = 1; //选项检查
        $("#queditarea input[type='text']").each(function () {
            $tmptxt = $(this).val(); $tmptxt = $tmptxt.replace(/(^\s+)|(\s+$)/g, "");
            $txttf = $tmptxt.length > 0 ? 1 : 0;
            $imgtf = $(this).next().attr("src") == "css/noimg.png" ? 0 : 1;
            $optiontf = $optiontf * ($txttf + $imgtf);
        })
        if ($optiontf == 0) { proruntip("请检查习题选项，各选项必须含有文本或图片！"); return false; }
        var $titile = "习题保存"; var $okmode = 302;
        var $bodytxt = "<p>保存当前习题？<p style='color:red;'>请检查确认已选择正确的答案项！" +
            "<p style='font-size:12px;color:blue;'>更改答案项将可能影响已使用该题的成绩数据及数据分析！<p>确定保存当前习题？";
        funxztmodal($titile, $bodytxt, $okmode);//模态窗口询问，确认则调用保存函数 funqueditsaveone
    })

    //教师模块3====题库建设 保存习题函数
    function funqueditsaveone() {
        //需encodeURI编码防注入，含有图片时有引号、html代码，后台解码。否则ashx可能报500错误。
        //默认不允许HTML语法直接传送到后台。aspx页面中可设置 ValidateRequest="false"
        var $qutxt = $("#divqus2").html().replace(/\+/g, '%2B');
        var $qua = $("#rbtnea").next().html().replace(/\+/g, '%2B');
        var $qub = $("#rbtneb").next().html().replace(/\+/g, '%2B');
        var $quc = $("#rbtnec").next().html().replace(/\+/g, '%2B');
        var $qud = $("#rbtned").next().html().replace(/\+/g, '%2B');
        var $quz = $("#eanswez").html(); //Q&z 
        var $qul = $("#selqulayer").val();
        var $xztid = $(".eanswin").attr("data-qn");//题号ID
        $.ajax({
            url: "xexpand/ques/qulistsaveone.ashx", type: "POST",
            data: {
                xztid: $xztid, qutxt: encodeURI($qutxt), qua: encodeURI($qua),
                qub: encodeURI($qub), quc: encodeURI($quc), qud: encodeURI($qud), quz: $quz, qul: $qul
            },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("更新习题数据出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                switch (data) {
                    case "ok":
                        $(".eanswin").removeClass("qulayer1 qulayer2 qulayer3").addClass("qulayer" + $qul);
                        proruntip("习题数据已更新！"); break;
                    case "error": proruntip("习题数据不存在，请确认是否已删除！"); break;
                    case "admin": alert("习题编辑操作要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("更新习题数据失败！！"); break;
                }
            }
        })
    }

    //教师模块3====题库建设 删除习题 点击事件 queditdelone 调用自定义模态窗口函数询问，301确认则调用删除函数 funqueditdelone
    $(document).on("click", "#queditdelone", function () {
        if ($(".eanswin").length == 0) return false;
        var $titile = "习题删除"; var $okmode = 301;
        var $bodytxt = ["<p>删除当前习题？",
            "<p class='bg-warning'>当前习题如已使用于生成的试卷，相应试卷练习数据将受影响！", "<p>确定删除当前习题？"].join("");
        funxztmodal($titile, $bodytxt, $okmode); //模态窗口询问，确认则调用习题删除函数 funqueditdelone
    })

    //教师模块3====题库建设 习题删除函数
    function funqueditdelone() {
        var $xztid = $(".eanswin").attr("data-qn");//题号ID
        $.ajax({
            url: "xexpand/ques/qulistdelone.ashx", type: "POST", data: { xztid: $xztid },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("删除习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        //清理界面，选中项remove，未处理内容：题号列表后续题号顺延，修改单元习题数值
                        //列表加载调用下拉列表change事件，确保当前单元值，无法直接调用。
                        $(".eanswin").remove(); reseteditgui(); proruntip("习题数据已删除！");
                        break;
                    case "error": proruntip("习题数据不存在，请确认是否已删除！"); break;
                    case "admin": alert("单元习题编辑操作要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("删除习题数据失败！！"); break;
                }
            }
        })
    }

    //教师模块3====题库建设 重载刷新 点击事件 queditreloadone 调用自定义模态窗口函数询问，303确认则调用选中题号点击事件
    $(document).on("click", "#queditreloadone", function () {
        if ($(".eanswin").length == 0) return false;
        var $titile = "习题重载"; var $okmode = 303;
        var $bodytxt = ["<p>重载当前习题？",
            "<p class='bg-warning'>取消编辑重载当前习题，已有编辑内容如未保存将丢失！", "<p>确定重载当前习题？"].join("");
        funxztmodal($titile, $bodytxt, $okmode);
    })

    //教师模块3====试卷管理==================================================================================
    //教师模块3====试卷管理 环境初始化准备
    function loadxexameditui() {
        if ($("#examModal").length > 0) { return false; }
        $("#runarea").html("");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/xexameditui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("加载试卷管理界面出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $("#runarea").html(data);
                $.ajax({
                    //试卷组卷改为直接引用平台题库：题库即“单元/知识点”
                    url: "xexpand/ques/qubankload.ashx", type: "POST", data: { r: $rnt }, async: false,
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#runarea").html("读取题库名称数据出错：" + jqXHR.status + " ， " + errorThrown);
                    },
                    success: function (data) {
                        $("#examunitarea").html(data);//右侧，题库列表加载
                    }
                })
                var $appModal = ['<div><div id="examModal" class="modal fade">',
                    '<div class="modal-dialog" style="max-width:800px;"><div class="modal-content"><div class="modal-header">',
                    '<h5 class="modal-title">&nbsp;</h5><button type="button" class="close" data-dismiss="modal">&times;</button></div>',
                    '<div class="modal-body">&nbsp;</div><div class="modal-footer"></div></div ></div ></div ></div>'].join("");
                $("#runarea").append($appModal);
            }
        })
    }

    //教师模块3====试卷管理 右侧单元下拉列表单击 ，加载单元习题列表 调用funloadunitlist()
    $(document).on("change", "#examunitarea #unitlist", function () {
        var $unitval = $("#unitlist option:selected").val();
        if ($unitval > 0) { funloadunitlist2($unitval); }
    })

    //教师模块3====试卷管理 右侧单元下拉列表单击 加载单元习题列表时调用，.....
    function funloadunitlist2(unitnum) {
        $.ajax({
            //按题库加载题目编号（题目ID-难度），题型不限，答案不下发
            url: "xexpand/ques/qubankqus.ashx", type: "POST", data: { n: unitnum },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#qulistarear").html("加载题库题目数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#qulistarear").html($tmpdata.data);
                        $("#eunitinfo").html("题库(单元/知识点)：" + unitnum + "，题目数： " + $tmpdata.counts);
                        $(".dansw").removeClass("danswadd");//移除试卷中原已存在标记
                        $(".eansw").removeClass("danswsel");//移除单元中原已选择标记
                        var $listarr = $tmpdata.data.split("|");
                        if ($listarr.length > 1) {
                            var $tmphtml = ""; $("#qulistarear").html("");
                            var len = $listarr.length; //<span class="answ" data-qn="0" id="tli1">1</span>
                            for (var i = 1; i < len; i++) {
                                var $idlayarr = $listarr[i].split("-");
                                $tmphtml = '<span class="eansw" data-qn="' + $idlayarr[0]
                                    + '" data-ql="' + $idlayarr[1] + '" id="tli' + $idlayarr[0] + '">' + i + '</span>';
                                $("#qulistarear").append($tmphtml);
                            }
                            $("#qulistarear").append("<span>" + String.fromCodePoint('0x1f51a') + "<span>");
                            //以下查找试卷中是否已使用当前单元习题，标记
                            if ($(".dansw").length > 0) {
                                $(".eansw").each(function () { //左查
                                    $rid = $(this).attr("data-qn"); $isadd = 0;
                                    $(".dansw").each(function () {
                                        if ($(this).attr("data-qn") == $rid) {
                                            $(this).addClass("danswadd"); $isadd = 1;
                                        }
                                    })
                                    if ($isadd == 1) $(this).addClass("danswsel");
                                })
                            }
                            $("input[name='chkqulay']").each(function () {
                                var $layer = $(this).prop("value");
                                $("[data-ql='" + $layer + "']").css("visibility", $(this).prop("checked") ? "visible" : "hidden");
                            })
                            $("#divqus2").html("单元列表已切换，点击单元习题列表加载试题！");
                            //$(".eansw").eq(0).click();//自动加载第1题（.eansw 点击即把该题加载到显示区）
                        }
                        else { $("#qulistarear").html("当前题库未找到题目，请先在平台题库管理中添加题目！"); }
                        break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break
                }
            }
        })
    }

    //教师模块3====试卷管理 右侧，习题难度显隐切换
    $(document).on("click", "input[name='chkqulay']", function () {
        var $layer = $(this).prop("value");
        $("[data-ql='" + $layer + "']").css("visibility", $(this).prop("checked") ? "visible" : "hidden");
    })

    //教师模块3====试卷管理 examaddnew 新增试卷--------------------------------------
    $(document).on("click", "#examaddnew", function () {
        loadxexameditui();//环境检测
        var $title = "新增试卷"; $("#examModal .modal-title").html($title); $("#examModal .modal-body").html("");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/xexamnewui.htm", async: false, type: "GET", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip(jqXHR.status + " ， " + errorThrown + "：出现错误！"); return false;
            },
            success: function (data) {
                $("#examModal .modal-body").html(data);
                $("#tmpunitdownmenu").html($("#examunitarea #unitlist").clone());
                $("#examModal").modal({ backdrop: "static" });
            }
        })
    })

    //教师模块3====试卷管理 examaddnew 新增试卷 界面，模态窗口试卷类型选择
    $(document).on("click", "input[name='examcreanewfl']", function () {
        $("#tmpunitdownmenu #unitlist").prop("disabled", $(this).val() == "1" ? false : true);
    })

    //教师模块3====试卷管理 examcreatodb 新增试卷 确认创建
    $(document).on("click", "#examcreatodb", function () {
        var $title = $("#txtexamtitle").val(); var $tmptitle = $title.replace(/\s*/g, ""); var $msg = "";
        if ($tmptitle.length == 0) {
            $msg = "请输入试卷标题！"; proruntip($msg); return false;
        }
        var $exfl = $("input[name='examcreanewfl']:checked").val();
        var $unit = $("#tmpunitdownmenu #unitlist").eq(0).val();
        if ($exfl == 1 & $unit == 0) {
            $msg = "创建单元练习时请选择单元名称！"; proruntip($msg); return false;
        }
        var $exrang = $("input[name='examcreanewrang']:checked").val(); //保存
        $.ajax({
            url: "xexpand/exam/examcreatodb.ashx", type: "POST",
            data: { etitle: $title, unit: $unit, rang: $exrang, exsource: 1 }, //新试卷题目来源于平台题库
            error: function (jqXHR, textStatus, errorThrown) {
                $msg = ":新增试卷出错：" + jqXHR.status + "," + errorThrown;
                proruntip($msg);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        var $newid = $tmpdata.NewID; //返回@@IDENTITY,调用打开
                        $("#divexamtitle").attr("data-source", "1"); //新试卷为题库来源

                        var $openid = $("#divexamtitle").attr("data-id");
                        $("#examModal").modal('hide');
                        if ($openid < 0) {
                            $msg = "已新增无试题空白试卷，请选题编辑入卷！"; examopentoview($newid);
                        }
                        else {
                            if (confirm("无试题空白试卷已新增，打开编辑？(当前已有打开的其他试卷，如有未保存编辑数据将丢弃)")) { examopentoview($newid); }
                            else { $msg = "无试题空白试卷已新增，请及时编辑选题入卷！"; }
                        }
                        break;
                    case "dberror":
                        $msg = "保存数据时失败！";
                        //诊断：把服务端返回的真实数据库错误用弹窗显示，便于排查（toast 太窄显示不全）
                        if ($tmpdata.msg) { alert($msg + "\n数据库错误：" + $tmpdata.msg); }
                        break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $msg = "新增试卷操作出现异常！！"; break;
                }
                proruntip($msg);
            }
        })
    })

    //教师模块3====试卷管理 开始菜单&打开试卷，examopenone 界面，模态窗口，加载试卷列表，调用 examdatatoui
    $(document).on("click", "#exameditmenu,#examopenone", function () {
        loadxexameditui();//环境检测
        var $title = "打开试卷"; $("#examModal .modal-title").html($title); $("#examModal .modal-body").html("");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/xexamopenui.htm", type: "GET", data: { r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载打开界面出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                $("#examModal .modal-body").html(data); $("#examModal").modal({ backdrop: "static" });
                $.ajax({
                    url: "xexpand/exam/examloadlist.ashx", type: "POST", data: { r: $rnt }, //async: false,
                    error: function (jqXHR, textStatus, errorThrown) {
                        proruntip("加载试卷列表出现错误：" + jqXHR.status + " ， " + errorThrown);
                    },
                    success: function (data) {
                        var $tmpdata = $.parseJSON(data);
                        switch ($tmpdata.Stat) {
                            case "ok": examdatatoui($tmpdata.examdata); break; //处理数据
                            case "zero": $("#examlistul").html("当前没有试卷(无共享试卷或自用试卷)！请先创建试卷！"); break;
                            case "dberror": proruntip("读取试卷列表失败！"); break;
                            case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                            default: proruntip("读取列表发生异常！！"); break;
                        }
                    }
                })
            }
        })
    })

    //教师模块3====试卷管理 打开试卷 examopenone 界面装配试卷列表 examdatatoui
    function examdatatoui(data) {
        var $dataarr = data.split("|");
        for (var i = 0; i < $dataarr.length; i++) {
            var $tmparr = $dataarr[i].split(",");// 2, 2222, 2021 / 05 / 12, 0, 1 |next
            var $examtxt = $tmparr[1];
            var $examunit = $tmparr[3] == "0" ? "综合" : $tmparr[3] + "单元";
            var $examrang = $tmparr[4] == "0" ? "所有" : "任教";
            var $examassign = "";
            if ($tmparr[5] == 0) { ; }
            else {
                var $tmpassarr = $tmparr[5].split("-");
                $examassign = "<span style='cursor:pointer;' data-toggle='tooltip' title='" + $tmpassarr + "'>"
                    + ($tmpassarr.length - 1) + "</span>";
            }
            var $addinfo = ['<tr><td>' + (i + 1) + '</td><td>' + $examtxt + '</td>',
            '<td>' + $examrang + '/' + $examunit + '</td>', '<td>' + $examassign + '</td>',
            '<td >' + $tmparr[2] + '</td>',
            '<td><img class="examopenthis" data-eid="' + $tmparr[0] + '" src="css/open.png"></img></td></tr>'].join("");
            $("#examlistul").append($addinfo);
        }
    }

    //教师模块3====试卷管理 打开试卷 examopenone 模态窗口界面，试卷列表点击事件
    // 二级调用 examopentoview试卷题号列表，examloadtoview试卷题目内容
    $(document).on("click", ".examopenthis", function () {
        var $openid = $("#divexamtitle").attr("data-id");
        var $examid = $(this).attr("data-eid");
        if ($examid == $openid) {
            if (!confirm("确认重新加载(试卷已经加载，重新加载时如有未保存编辑数据将丢弃)？")) { return false; }
        }
        else {
            if ($openid > 0) {
                if (!confirm("确认打开选中的试卷(当前已有打开的其他试卷，如有未保存编辑数据将丢弃)？")) { return false; }
            }
        }
        examopentoview($examid);
        $("#examModal").modal("hide");
    })

    //教师模块3====试卷管理 打开试卷 试卷信息读取成功，添加到编辑区，试卷列表列表点击事件调用，二级调用
    // 三级调用试卷习题数据装配函数 examqulisttoview examloadtoview加载习题数据
    function examopentoview(examid) {
        var $eid = examid; var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examloadthis.ashx", //async: false,
            type: "POST", data: { id: $eid, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载试卷数据出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#divexamtitle").html($tmpdata.title);
                        $("#divexamtitle").attr({ "data-id": $eid, "data-unit": $tmpdata.unit }); //examid
                        //data-source：1=题库来源(ExamQuestion) 0=旧试卷(xztquesdb)
                        if (typeof $tmpdata.exsource != "undefined") { $("#divexamtitle").attr("data-source", $tmpdata.exsource); }
                        //学生结果展示方式：0=记准确率 1=计分（每题等权，数值相同，仅展示单位不同）
                        $("#examshowmode").val(typeof $tmpdata.showmode == "undefined" ? "0" : ("" + $tmpdata.showmode)).prop("disabled", false);
                        //答案开关：仅题库试卷（服务端判分）支持，旧试卷禁用
                        var $issbank = ($("#divexamtitle").attr("data-source") == "1");
                        $("#examshowanswer").prop("checked", $issbank && (typeof $tmpdata.showanswer == "undefined" || ("" + $tmpdata.showanswer) != "0"));
                        $("#examreview").prop("checked", $issbank && ("" + (typeof $tmpdata.review == "undefined" ? "0" : $tmpdata.review)) == "1");
                        $("#examshowanswer,#examreview").prop("disabled", !$issbank);
                        //逐题分值：quscore 为空表示整卷未设置分值（判分时按等权兜底）
                        $examscores = {};
                        if (typeof $tmpdata.quscore != "undefined" && $tmpdata.quscore != "") {
                            try { $examscores = $.parseJSON($tmpdata.quscore) || {}; } catch (err) { $examscores = {}; }
                        }
                        $(".dansw").removeClass("danswadd");
                        $(".eansw").removeClass("danswsel"); //习题列表移除已选择、已添加
                        var $listarr = $tmpdata.examdata.split("|");
                        if ($listarr.length > 1) {
                            examqulisttoview($listarr); //建立试卷习题列表
                            examloadtoview($listarr); //加载习题数据
                        }
                        else {
                            $("#divexaminfo").html("当前试卷尚未添加习题，请选题入卷！");
                            $("#divexamrquarea").html("<div style='margin:2em auto; text-align:center;'>试卷习题预览区<br /><br />\试卷编辑环境建议分辨率1920 * 1080以上。</div> ");
                        }
                        $(".examsubmenu").css("pointer-events", "").attr("disabled", false);
                        examscoreuistate(); //逐题分值界面状态（题数/默认均分/合计）
                        break;
                    case "Zero": proruntip("试卷数据不存在，请确认是否已删除！"); break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break
                }
            }
        })
    }

    //教师模块3====试卷管理 学生结果展示方式切换（0=记准确率 1=计分），保存到当前试卷
    $(document).on("change", "#examshowmode", function () {
        var $eid = $("#divexamtitle").attr("data-id");
        if (!$eid || parseInt($eid, 10) < 1) { proruntip("请先打开试卷再设置结果展示方式！"); return false; }
        var $mode = $(this).val();
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examshowmodesave.ashx", type: "POST",
            data: { eid: $eid, mode: $mode, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存结果展示方式出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        proruntip($mode == "1" ? "已设置学生端按「得分」显示（按逐题分值加权，满分=各题分值合计）" : "已设置学生端按「正确率」显示");
                        break;
                    case "zero": proruntip("保存失败：试卷不存在或无权修改！"); break;
                    case "nocolumn": proruntip("数据库缺少 xztexam.exshowmode 字段，请先执行系统升级补丁！"); break;
                    case "dberror": proruntip("保存结果展示方式失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("保存结果展示方式发生异常！！"); break;
                }
            }
        })
    })

    //教师模块3====试卷管理 交卷后显示答案 / 允许回看答卷 开关（仅题库试卷）
    $(document).on("change", "#examshowanswer,#examreview", function () {
        var $eid = $("#divexamtitle").attr("data-id");
        if (!$eid || parseInt($eid, 10) < 1) { proruntip("请先打开试卷再设置！"); return false; }
        if (!examsourcesbank()) {
            proruntip("旧试卷不支持该设置，请先转换为题库试卷！");
            $(this).prop("checked", false); return false;
        }
        var $data = { eid: $eid, r: new Date().getTime() };
        var $label = "";
        if (this.id == "examshowanswer") {
            $data.showanswer = $(this).prop("checked") ? 1 : 0;
            $label = "交卷后显示答案";
        } else {
            $data.review = $(this).prop("checked") ? 1 : 0;
            $label = "允许回看答卷";
        }
        $.ajax({
            url: "xexpand/exam/examshowmodesave.ashx", type: "POST", data: $data,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存设置出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("已" + ($data.showanswer === 0 || $data.review === 0 ? "关闭" : "开启") + "「" + $label + "」"); break;
                    case "zero": proruntip("保存失败：试卷不存在或无权修改！"); break;
                    case "nocolumn": proruntip("数据库缺少 exshowanswer/exreview 字段，请先执行系统升级补丁！"); break;
                    case "dberror": proruntip("保存设置失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("保存设置发生异常！！"); break;
                }
            }
        })
    })

    //教师模块3====试卷管理 逐题分值（xztexam.exquscore）：
    // 先点试卷习题列表里的题号，再手动输入「本题分值」或点「全部均分」；未设置分值的题不计分。
    function examsourcesbank() { return $("#divexamtitle").attr("data-source") == "1"; }
    function examscoredefault() { return $examqutotal > 0 ? (Math.round(10000 / $examqutotal) / 100) : 1; }
    function examscoreof(qid) {
        var $v = $examscores["" + qid];
        return ($v === undefined || $v === null || $v === "") ? "" : ($v * 1);
    }
    function examscoreupdatesum() {
        if ($examqutotal < 1) { $("#examquscoresum").html(""); return false; }
        var $sum = 0; var $setCount = 0;
        $(".dansw").each(function () {
            var $one = examscoreof($(this).attr("data-qn"));
            if ($one === "") {
                $(this).attr("title", "本题未设置分值（不计分）");
            } else {
                $sum += $one; $setCount += 1;
                $(this).attr("title", "本题分值：" + $one + " 分");
            }
        })
        var $txt = "共 " + $examqutotal + " 题，已设置 " + $setCount + " 题，合计 " + (Math.round($sum * 100) / 100) + " 分";
        if ($setCount < $examqutotal) { $txt += "（未设置的题不计分）"; }
        $("#examquscoresum").html($txt);
    }
    function examscoreloadcur() {
        var $sel = $("#divexaminfo .danswin");
        $("#examquscoreapply").text($sel.length > 1 ? ("应用到选中 " + $sel.length + " 题") : "应用到当前题");
        if (!examsourcesbank()) {
            $("#examquscore").val(""); $("#examquscorehint").html(""); return false;
        }
        //操作提示：选择题目 → 输入分值 → 应用
        if ($sel.length == 0) {
            $("#examquscorehint").html("提示：点上方题号选择题目（按住 Ctrl 可多选），再输入分值。");
        } else if ($sel.length == 1) {
            $("#examquscorehint").html("提示：已选中 1 题，输入分值后点「应用到当前题」。");
        } else {
            $("#examquscorehint").html("提示：已选中 " + $sel.length + " 题，输入分值后点「应用到选中 " + $sel.length + " 题」批量设置同一分值。");
        }
        if ($sel.length < 1) { $("#examquscore").val(""); return false; }
        var $first = examscoreof($sel.eq(0).attr("data-qn"));
        var $same = true;
        $sel.each(function () {
            if (examscoreof($(this).attr("data-qn")) !== $first) { $same = false; }
        })
        $("#examquscore").val(($same && $first !== "") ? $first : "");
    }
    function examscoreuistate() {
        $examqutotal = $("#divexaminfo .dansw").length;
        var $ok = examsourcesbank() && $examqutotal > 0 && parseInt($("#divexamtitle").attr("data-id"), 10) > 0;
        $("#examquscore,#examquscoreapply,#examquscoreeven").prop("disabled", !$ok);
        if (!$ok) {
            $("#examquscore").val("");
            $("#examquscoresum").html(examsourcesbank() ? "" : "旧试卷不支持逐题分值，仍按每题等权计算。");
            return false;
        }
        examscoreupdatesum();
        examscoreloadcur();
    }
    function examscoreapply(quscoreJson) {
        $examscores = {};
        if (quscoreJson) {
            try { $examscores = $.parseJSON(quscoreJson) || {}; } catch (e) { $examscores = {}; }
        }
        examscoreuistate();
    }

    //教师模块3====试卷管理 逐题分值 应用到选中题（支持 Ctrl 多选后批量设置）
    $(document).on("click", "#examquscoreapply", function () {
        var $eid = $("#divexamtitle").attr("data-id");
        var $qids = [];
        $("#divexaminfo .danswin").each(function () {
            var $q = $(this).attr("data-qn");
            if ($q) { $qids.push($q); }
        })
        if (!$eid || parseInt($eid, 10) < 1) { proruntip("请先打开试卷！"); return false; }
        if ($qids.length == 0) { proruntip("请先在试卷习题列表中点击要设置分值的题号！"); return false; }
        var $val = $("#examquscore").val().trim();
        if (!/^[0-9]+(\.[0-9]{1,2})?$/.test($val) || parseFloat($val) <= 0) {
            proruntip("请输入大于 0 的分值，最多两位小数！"); return false;
        }
        var $rnt = new Date().getTime();
        var $qnum = $qids.length;
        $.ajax({
            url: "xexpand/exam/examquscoresave.ashx", type: "POST",
            data: { eid: $eid, qids: $qids.join(","), score: $val, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存分值出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": examscoreapply($tmpdata.quscore); proruntip($qnum > 1 ? ("已为选中的 " + $qnum + " 题设置分值！") : "本题分值已保存！"); break;
                    case "noqu": proruntip("保存失败：有题目不在当前试卷中！"); break;
                    case "badscore": proruntip("保存失败：分值需大于 0 且不超过 1000！"); break;
                    case "nocolumn": proruntip("数据库缺少 xztexam.exquscore 字段，请先执行系统升级补丁！"); break;
                    case "zero": proruntip("保存失败：试卷不存在或无权修改！"); break;
                    case "dberror": proruntip("保存分值失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("保存分值发生异常！！"); break;
                }
            }
        })
    })

    //教师模块3====试卷管理 逐题分值 全部均分（把每题写为 100/题数）
    $(document).on("click", "#examquscoreeven", function () {
        var $eid = $("#divexamtitle").attr("data-id");
        if (!$eid || parseInt($eid, 10) < 1) { proruntip("请先打开试卷！"); return false; }
        if (!confirm("确认把所有题目改为均分（共 " + $examqutotal + " 题，每题 " + examscoredefault() + " 分）？")) { return false; }
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examquscoresave.ashx", type: "POST",
            data: { eid: $eid, mode: "even", r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存分值出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": examscoreapply($tmpdata.quscore); proruntip("已改为全部均分！"); break;
                    case "nocolumn": proruntip("数据库缺少 xztexam.exquscore 字段，请先执行系统升级补丁！"); break;
                    case "zero": proruntip("保存失败：试卷不存在或无权修改！"); break;
                    case "dberror": proruntip("保存分值失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("保存分值发生异常！！"); break;
                }
            }
        })
    })


    //教师模块3====试卷管理 打开试卷 模态窗口界面，加载试卷习题列表1，加载习题数据2，examopentoview三级调用
    function examqulisttoview(quidarr) {
        var $quidarr = quidarr; var $newstr = ""; //试卷习题列表数据格式，id:no(unit)
        var splitindex = 0; $("#divexaminfo").html("");
        for (var i = 0; i < $quidarr.length; i++) {
            splitindex = $quidarr[i].indexOf(":");
            if (splitindex == -1) { //数据格式问题，v1.0仅保存ID，原格式，加载区补丁修复
                $newstr = ['<span class="dansw" data-qn="' + $quidarr[i] + '">', (i + 1), '</span>'].join("");
            } else {
                $newstr = [
                    '<span class="dansw" data-qn="' + $quidarr[i].substring(0, splitindex) + '">',
                    $quidarr[i].substring(splitindex + 1), '</span>'].join("");
            }
            $("#divexaminfo").append($newstr);//追加
        }
        var $selstr = "";
        if ($("#examunitarea #unitlist").val() > 0) { //单元下拉列表如已选择，标记已选择习题
            $selstr = "(" + $("#examunitarea #unitlist").val() + ")";
            $(".dansw").each(function () {
                if ($(this).text().indexOf($selstr) > 0) { //当前试卷试题为当前单元
                    $(this).addClass("danswadd");
                    $lqn = $(this).attr("data-qn"); $rqn = 0;
                    $(".eansw").each(function () {
                        if ($(this).attr("data-qn") == $lqn) { $(this).addClass("danswsel"); }//添加选中标记
                        if ($(this).hasClass("eanswin")) { $rqn = $(this).attr("data-qn"); }
                    })
                    if ($rqn == $lqn) { $(this).addClass("danswin"); } //标记试卷对应的单元选中习题
                }
            })
        }
    }

    function examloadtoview(listarr) {
        var $listarr = listarr; //试题各习题题号,格式 [qn1:1-(5)|qn2:2-(3)|qn3:3-(3)]，清理题号与单元信息= [qn1|qn2|qn3]
        if ($listarr.length < 1) { return false; }
        var $examdata = ""; var $qnarr = "";
        for (var i = 0; i < $listarr.length; i++) {
            $qnarr = $listarr[i].split(":"); $examdata += $qnarr[0] + ",";
        }
        $examdata = $examdata.substring(0, $examdata.length - 1); //qn1,qn2,qn3
        $.ajax({
            url: "xexpand/exam/examloadexamall.ashx", type: "POST",
            data: { examdata: $examdata, mode: ($("#divexamtitle").attr("data-source") == "1" ? "bank" : "") }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divexamrquarea").html("读取试卷习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                $("#divexamrquarea").html(data);
                switch (tmpdata.Stat) {
                    case "ok":
                        $("#divexamrquarea").html(tmpdata.results);//载入试卷各习题基本html内容
                        examscrollspy($examdata); //Scrollspy滚动监听设置
                        break;
                    case "zero":
                        $("#divexamrquarea").html("<p class='bg-warning'>试卷相关习题数据不存在，请确认是否已删除！");
                        break;
                    case "admin": alert("当前操作要求管理员或教师身份登录！"); location.reload(); break;
                }
            }
        })
    }

    //教师模块3====试卷管理 试卷各习题基本html内容 Scrollspy滚动监听设置 divexamqu???
    function examscrollspy(examdata) {
        if ($("#divexamrquarea div").length < 1) { return false; }
        var $quarr = examdata.split(","); var $tmpdivid = ""; var $outarr = "";
        //按题号排序，后台返回数据按习题添加顺序。 [qn1|qn2|qn3]
        for (var i = 0; i < $quarr.length; i++) {
            $tmpdivid = "#divexamqu" + $quarr[i];
            if ($($tmpdivid).length > 0) //元素存在时取自身代码，内置属性 outerHTML
            { $outarr += $($tmpdivid).prop("outerHTML"); }
        }
        $("#divexamrquarea").html($outarr);//更新自身排序内容
    }

    //教师模块3====试卷管理 右侧单元题号点击事件，调用函数seteviewr加载试题
    $(document).on("click", ".queansw .eansw", function () {
        //检查是否已在试卷
        var $nowid = $(this).attr("data-qn"); var $islin = 0;
        $(".danswin").removeClass("danswin"); $(".danswnow").removeClass("danswnow");
        $("#divexamrquarea div").removeClass("bg-info");
        $(".dansw").each(function () {
            if ($(this).attr("data-qn") == $nowid) {
                $(this).addClass("danswin"); $islin = 1;
                if ($("#chkbtnclickl").is(":checked")) { $(this).click(); } //点击题号试卷内容是否联动
            }
        })
        if ($islin == 1) { $(this).addClass("danswsel danswnow"); } //防止遗漏
        if ($(this).hasClass("eanswin")) { return false; } //已是当前
        $(".eanswin").removeClass("eanswin"); $(this).addClass("eanswin");
        seteviewr();
    })

    //教师模块3====试卷管理 右侧单元题号点击事件调用函数，加载选中习题内容 seteviewr
    function seteviewr() {
        var $xztid = $(".eanswin").attr("data-qn");//题号ID
        $.ajax({
            url: "xexpand/exam/examzquloadall.ashx", type: "POST",
            data: { xztid: $xztid, mode: "bank" }, datatype: "json", //右侧列表为平台题库题目，按多题型渲染
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divqus2").html("读取习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                switch (tmpdata.Stat) {
                    case "ok":
                        if (typeof tmpdata.html != "undefined") { //服务端多题型预览（含答案）
                            $("#divqus2").html(tmpdata.html); break;
                        }
                        var $tmphtml = [
                            "<p>【", $xztid, "-", tmpdata.qm == "1" ? "单选" : "复选", "】", tmpdata.ques, "</p><hr><p>A： ", tmpdata.qa,
                            "</p><p>B： ", tmpdata.qb, "</p><p>C： ", tmpdata.qc, "<p>D：", tmpdata.qd + "</p><hr>答案：",
                            tmpdata.qz].join("");
                        $("#divqus2").html($tmphtml); break;
                    case "zero":
                        proruntip("习题数据不存在，请确认是否已删除！");
                        $("#divqus2").html("习题数据不存在，当前习题未加载！！"); break;
                    case "admin": alert("单元编辑操作要求管理员或教师身份登录！"); location.reload(); break;
                }
            }
        })
    }

    //教师模块3====试卷管理 选题入卷，右侧习题区添加到试卷区
    $(document).on("click", "#quelisttoexam", function () {
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("请先打开需添加习题的试卷！"); return false; }
        if ($(".dansw").length >= 50) { proruntip("试卷习题数量最大为 50 ！"); return false; }
        if ($(".dansw").length == 0) { $("#divexamrquarea").html(""); } //无习题，清理提示。
        if ($(".eanswin").length == 1) {
            var $selid = $(".eanswin").attr("data-qn"); var $unitid = $("#examunitarea #unitlist").val();
            $(".eanswin").addClass("danswsel"); //本单元中已入卷试题标记在试卷加载前期应已作预处理或单元切换时标记
            if ($(".dansw").length == 0) { $("#divexaminfo").html(""); }
            for (var i = 0; i < $(".dansw").length; i++) {
                var $isselid = $(".dansw").eq(i).attr("data-qn");
                if ($selid == $isselid) {
                    $(".dansw").eq(i).addClass("danswin").siblings().removeClass("danswin");//已添加，定位题号
                    return false;//已添加，定位内容再返回？
                }
            }
            var $newstr = [
                '<span class="dansw danswin danswsel" data-qn="' + $selid + '">',
                ($(".dansw").length + 1) + "-(" + $unitid + ")", '</span>'].join("");
            $(".danswin").removeClass("danswin");
            $("#divexaminfo").append($newstr);//追加
            //以下试题习题内容处理
            var $outhtml = "<div id='divexamqu" + $selid + "'> " + $("#divqus2").html() + "</div>";
            $("#divexamrquarea").append($outhtml);
            examscoreuistate(); //题数变化，刷新均分与合计
        }
    })

    //教师模块3====试卷管理 左侧试卷习题题号点击事件 //预览区，设置标记，滚动监听到相应习题内容
    $(document).on("click", "#divexaminfo .dansw", function (e) {
        //检查是否为右区当前单元中习题
        $(".danswnow").removeClass("danswnow");
        var $nowid = $(this).attr("data-qn"); var $islin = 0;
        $(".eansw").each(function () { //添加设置data-unit？ if !当前单元简化跳过each笨扫
            if ($(this).attr("data-qn") == $nowid) {
                $islin = 1; $(this).addClass("danswsel danswnow");//右区标记对应习题
            }
        })
        if ($islin == 1) { $(this).addClass("danswadd"); } //防止遗漏
        //按住 Ctrl 点击可多选题目后批量设置分值，普通点击为单选
        if (e.ctrlKey || e.metaKey) {
            $(this).toggleClass("danswin");
            if ($("#divexaminfo .danswin").length == 0) { $(this).addClass("danswin"); } //最后一道取消时保持选中
        } else {
            $("#divexaminfo .danswin").removeClass("danswin"); $(this).addClass("danswin");
        }
        //预览区设置，监听滚动到相应习题内容，需内容加载时完成相应html处理
        var $divqushowid = "#divexamqu" + $nowid;
        if ($($divqushowid).length == 0) {
            $(".danswin").addClass("danswmiss").removeClass("danswadd");
            proruntip("习题数据未发现，请确认题库中是否已删除！");
            $("#divexamrquarea").scrollTop(0);
            $("#divexamrquarea div").removeClass("bg-info");
            return false;
        }
        var fix = $("#divexamrquarea").offset().top; //修正值，上级相对文档位置
        var nowpos = $("#divexamrquarea").scrollTop();
        var $divpos = $($divqushowid).offset().top;
        $("#divexamrquarea").scrollTop($divpos + nowpos - fix); //设置滚动到题目内容
        $($divqushowid).addClass("bg-info").siblings().removeClass("bg-info");
        examscoreloadcur(); //回填本题分值
        return false;
    })

    //教师模块3====试卷管理 左侧功能区，qutoclear qutotop qutoprev qutonext qutobottom
    $(document).on("click", "#divexamtool button", function () {
        if ($(".danswin").length == 0) { return false; }
        var $outhtml = $(".danswin").eq(0).prop("outerHTML");//点击对象的完整html，后续添加到指定位置
        var $nowindex = $(".dansw").index($(".danswin").eq(0));
        switch ($(this).prop("id")) {
            case "qutotop":
                if ($nowindex == 0) { return false; } //已是第一个（或只有一个），无须操作
                $(".danswin").eq(0).remove(); $("#divexaminfo").prepend($outhtml);
                break;
            case "qutoprev":
                if ($nowindex == 0) { return false; } //已是第一个（或只有一个），无须操作
                $(".danswin").eq(0).remove(); $(".dansw").eq($nowindex - 1).before($outhtml);
                break;
            case "qutonext":
                if ($nowindex == $(".dansw").length - 1) { return false; } //已是最后一个（或只有一个），无须操作
                $(".danswin").eq(0).remove();
                $(".dansw").eq($nowindex).after($outhtml);//原位置n，新位置n+1，自身已删除，next为n，n后添加
                break;
            case "qutobottom":
                if ($nowindex == $(".dansw").length - 1) { return false; } //已是最后一个（或只有一个），无须操作
                $(".danswin").eq(0).remove(); $("#divexaminfo").append($outhtml);
                break;
            case "qutoclear":
                if (confirm("确认要把当前习题从试卷中移除？")) {
                    $(".danswnow").removeClass("danswsel danswnow"); //需处理右侧题号的添加和当前标记（左侧点击时应已定位）
                    $(".danswin").eq(0).remove();
                }
                else { return false; }
                break;
        }
        //更新习题内容序(或取div:index，同题号方式)及滚动
        if ($("#divexamrquarea div").length > 0) {
            var $outarr = ""; var $tmpdivid = "";
            $(".dansw").each(function () {
                var $tmpdivid = "#divexamqu" + $(this).attr("data-qn");
                $outarr += $($tmpdivid).prop("outerHTML"); //取元素自身代码，内置属性 outerHTML
            })
            $("#divexamrquarea").html("正在更新内容排序...");
            $("#divexamrquarea").html($outarr);//更新divexamrquarea自身排序内容，（原内容覆盖，丢弃被清理的习题内容）
            //滚动到原来习题，删除则到顶部
            var $divqushowid = "#divexamqu" + $(".danswin").eq(0).attr("data-qn");
            if ($($divqushowid).length == 0) { //防丢失
                $("#divexamrquarea").scrollTop(0);
                $("#divexamrquarea div").removeClass("bg-info");
            }
            else {
                var fix = $("#divexamrquarea").offset().top; //修正值，上级相对文档位置
                var nowpos = $("#divexamrquarea").scrollTop();
                var $divpos = $($divqushowid).offset().top;
                $("#divexamrquarea").scrollTop($divpos + nowpos - fix); //设置滚动到题目内容，重设有误差？最后几题有问题
                $($divqushowid).addClass("bg-info").siblings().removeClass("bg-info");
            }
        }
        //是否更新列表区序号
        if ($("#chkbtnchangl").is(":checked")) {
            $(".dansw").each(function (index) {
                var $oldtxt = $(this).text(); var $txtarr = $oldtxt.split("-");
                var $nowtxt = (index + 1) + "-" + ($txtarr.length > 1 ? $txtarr[1] : "?");
                $(this).text($nowtxt);
            })
        }
        examscoreuistate(); //题数/题目变化，刷新逐题分值区间
        return false;
    })

    //教师模块3====试卷管理 保存试卷-------------------------------------
    $(document).on("click", "#examsavenow", function () {
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("当前没有打开试卷！"); return true; }
        if ($(".dansw").length == 0) { proruntip("当前试卷尚未添加试题，不需要保存！"); return true; }
        if ($(".dansw").length > 50) { proruntip("当前试卷试题数量过多，最大限制50题，请调整！"); return true; }
        var $examdata = "";
        $(".dansw").each(function () {
            $examdata += $(this).attr("data-qn") + ":" + $(this).text() + "|"; //试卷数据格式，id:no(unit)
        })
        $examdata = $examdata.substring(0, $examdata.length - 1);

        var $eid = $("#divexamtitle").attr("data-id");//试卷编号，后台ID
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examsavenow.ashx",
            type: "POST", data: { eid: $eid, examdata: $examdata, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存试卷数据出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok": proruntip("试卷数据已保存！"); break; //处理数据
                    case "dberror": proruntip("保存试卷数据失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("保存数据发生异常！！"); break;
                }
            }
        })
        return true;
    })

    //教师模块3====试卷管理 更改标题-------------------------------------
    $(document).on("click", "#examchangtitle", function () {
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("当前没有打开试卷！"); return true; }
        $("#examModal").modal({ backdrop: "static" });
        $("#examModal .modal-title").html("更改标题");
        var $tmphtm = ["<div class='input-group' style='margin-top:5px;'>",
            "<div class='input-group-prepend'><span class='input-group-text'>试卷标题</span></div>",
            "<input id='txtexamtitle' type='text' class='form-control' maxlength='15' placeholder='请输入试卷名称(显示标题)'>",
            "</div><div style='width:200px; margin:30px auto 5px auto;'><button type='button' id='examchgtitle' class='btn btn-sm btn-primary'>确认更改</button> </div>"
        ].join("");
        $("#examModal .modal-body").html($tmphtm);
        $("#txtexamtitle").val($("#divexamtitle").text());
    })

    //教师模块3====试卷管理 更改标题 确认更改-------------------------------------
    $(document).on("click", "#examchgtitle", function () {
        var $msg = ""; var $title = $("#txtexamtitle").val(); var $tmptitle = $title.replace(/\s*/g, "");
        if ($tmptitle.length == 0) { $msg = "请输入试卷标题！"; proruntip($msg); return false; }
        var $examid = $("#divexamtitle").attr("data-id");
        $.ajax({
            url: "xexpand/exam/examchgtitle.ashx", type: "POST",
            data: { etitle: $title, eid: $examid },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("更改试卷标题出错：" + jqXHR.status + "," + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#divexamtitle").html($title); $("#examModal").modal('hide');
                        $msg = "已更改试卷标题！"; break;
                    case "zero": $msg = "更改出错，请检查试卷是否已删除清理！"; break;
                    case "dberror": $msg = "更改试卷标题失败！"; break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $msg = "更改试卷标题操作出现异常！！"; break;
                }
                proruntip($msg);
            }
        })
    })

    //教师模块3====试卷管理 另存试卷-------------------------------------
    $(document).on("click", "#examsaveasn", function () {
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("当前没有打开试卷！"); return true; }
        proruntip($(this).text() + "：当前功能未开放！"); return true;
    })

    //教师模块3====试卷管理 删除试卷-------------------------------------
    $(document).on("click", "#examdelnow", function () {
        if ($("#examModal").length < 1) { proruntip("当前没有打开的试卷！"); return true; }
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("没有打开的试卷！"); return true; }
        var $bodytxt = "<p>确认删除当前打开的试卷？</p>" +
            "<p class='bg-warning'>如为指派试卷在删除后未完成学生将无法练习！</p>" +
            "<p  class='bg-warning'>删除试卷操作请慎重！！</p><p>删除试卷？</p>";
        funxztmodal("删除试卷", $bodytxt, 404); //funxztmodal(titile, bodytxt, okmode)
        return true;
    })
    // 教师模块3====试卷管理 删除试卷
    function funexamdelone() {
        var $eid = $("#divexamtitle").attr("data-id");//试卷编号，后台ID
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examdelthis.ashx", type: "POST", data: { eid: $eid, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("删除试卷出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#divexamtitle").attr("data-id", -1).html("当前未打开试卷");
                        $("#divexaminfo").html("试卷习题列表..."); $("#divexamrquarea").html("试卷习题预览区");
                        $("#examshowmode").val("0").prop("disabled", true);
                        $examscores = {}; $examqutotal = 0; examscoreuistate();
                        proruntip("试卷数据已删除！"); break;
                    case "dberror": proruntip("删除试卷数据失败！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("删除试卷发生异常！！"); break;
                }
            }
        })
    }

    //教师模块3====试卷管理 指派试卷 模态窗口处理-------------------------------------
    $(document).on("click", "#examtograde", function () {
        if ($("#examModal").length < 1) { proruntip("请先打开需指派的试卷！"); return true; }
        if ($("#divexamtitle").attr("data-id") < 1) { proruntip("当前没有打开的试卷可指派！"); return true; }
        if ($(".dansw").length == 0) { proruntip("当前试卷尚未添加试题，不允许指派操作！"); return true; }
        $("#examModal .modal-title").html("试卷指派"); $("#examModal .modal-body").html("");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/xexamassignui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载指派界面出现错误：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                $(".modal-body").html(data);
                examassloadgrade(); //加载指派数据
                $("#examModal").modal({ backdrop: "static" });
            }
        })
    })

    //教师模块3====试卷管理 指派试卷 加载班级列表
    function examassloadgrade() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examloadgrad.ashx", type: "POST", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载班级数据出现错误：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        $("#examgclist").html($tmpdata.results); //处理数据
                        examassloadtask($tmpdata.results, $tmpdata.Layer); break;
                    case "zero": $("#examgclist").html("班级数据不存在，请先在平台创建班级！"); break;
                    case "dberror": $("#examgclist").html("获取班级列表失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#examgclist").html("获取班级列表发生异常！"); break;
                }
            }
        })
    }

    //教师模块3====试卷管理 指派试卷 加载已有指派数据
    function examassloadtask(results, layer) {
        var $allgcarr = results.split("|");
        var $lay = layer;
        if ($allgcarr.length == 0) { $("#examgclist").html("班级数据异常！！"); return false; }
        var $chkbtn = '<label class="form-check-label"><input type="checkbox" class="form-check-input" name="" value="rid" disabled>G.c</label>';
        var $tmphtm = ""; var $tmponehtm = ""; var $nowgrad = 0;
        for (var i = 0; i < $allgcarr.length; i++) {
            $tmponehtm = $chkbtn;
            $gcarr = $allgcarr[i].split(",");
            if ($nowgrad != $gcarr[2]) { $tmphtm += "<p>"; $nowgrad = $gcarr[2]; }
            $tmponehtm = $tmponehtm.replace("G.c", $gcarr[2] + "." + $gcarr[3]);
            if ($lay == 1) { $tmponehtm = $tmponehtm.replace("disabled", ""); } //管理员可设置全部
            else {//教师仅任教
                if ($gcarr[4] == 1) { $tmponehtm = $tmponehtm.replace("disabled", "").replace("rid", 1); }
            }
            $tmphtm += $tmponehtm;
        }
        $("#examgclist").html($tmphtm);
        $("#examgclist input[value='1']").each(function () { $(this).parent().css({ "color": "blue", "font-weight": "bold" }); })

        var $eid = $("#divexamtitle").attr("data-id");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examassignload.ashx", type: "POST", data: { eid: $eid, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载指派数据出现错误：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        var $setassign = $tmpdata.results.split(",");
                        $("#txtexamtime").val($tmpdata.exmaxtime == 0 ? "" : $tmpdata.exmaxtime);
                        var $minbfb = $tmpdata.exminpro % 100;
                        $("#txtexamminbfb").val($minbfb);
                        var $supbfb = ($tmpdata.exminpro - $minbfb) / 100;
                        $("#txtexamsupbfb").val($supbfb < 80 ? 80 : $supbfb);
                        $("#examresubmit").prop("checked", $tmpdata.exresub == 1);
                        if ($setassign.length == 0) { return false; }
                        else {
                            if ($setassign[0] == "0") return false;
                            for (var i = 0; i < $setassign.length; i++) {
                                $("#examgclist input:checkbox").each(function () {
                                    if ($(this).parent().text() == $setassign[i]) {
                                        $(this).prop("checked", "checked");
                                    }
                                })
                            }
                        }
                        break;
                    case "zero": proruntip("出错：未能加载指派数据！"); break;
                    case "dberror": proruntip("获取指派数据失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#examassmsg").html("加载指派数据指派数据发生异常！"); break;
                }
            }
        })
    }

    //教师模块3====试卷管理 指派试卷 确认保存指派
    $(document).on("click", "#examassignsave", function () {
        if ($("#examgclist input:checkbox:checked").length < 1) {
            if (confirm("确认不指派任何使用试卷的班级或清除原有指派？")) { ; } else { return false; }
        }
        var $exammaxtime = 0; var reg = /^[0-9]*$/;
        if ($("#txtexamtime").val().trim() == "") { $exammaxtime = 0; }
        else {
            if (!reg.test($("#txtexamtime").val().trim())) { proruntip("完成总时间必须为数字！"); return false; }
            $exammaxtime = $("#txtexamtime").val().trim();
        }
        var $examminpro = 30;
        if ($("#txtexamminbfb").val().trim() == "") { $examminpro = 30; }
        else {
            if (!reg.test($("#txtexamminbfb").val())) { proruntip("提交准确率必须为数字！"); return false; }
            $examminpro = 0 + $("#txtexamminbfb").val().trim();
        }
        if ($examminpro < 30 || $examminpro > 85) { proruntip("提交准确率有效范围为[30，85] ！"); return false; }

        var $examsuppro = 80;
        if ($("#txtexamsupbfb").val().trim() == "") { $examsuppro = 80; }
        else {
            if (!reg.test($("#txtexamsupbfb").val())) { proruntip("优秀准确率必须为数字！"); return false; }
            $examsuppro = 0 + $("#txtexamsupbfb").val().trim();
        }
        if ($examsuppro < 80 || $examsuppro > 98) { proruntip("优秀准确率有效范围为[80，98] ！"); return false; }

        if ($examsuppro <= $examminpro) { proruntip("优秀准确率必须大于最低准确率 ！"); return false; }
        $examminpro = $examsuppro * 100 + $examminpro * 1;

        var $resubmit = ($("#examresubmit").is(":checked") ? 1 : 0);
        var $assigner = "";
        $("#examgclist input:checkbox:checked").each(function () { $assigner += $(this).parent().text() + ","; })
        if ($assigner.length == 0) { $assigner = "0"; }
        var $eid = $("#divexamtitle").attr("data-id");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examassignsave.ashx", type: "POST",
            data: {
                eid: $eid, maxtime: $exammaxtime, minpro: $examminpro, resub: $resubmit,
                assigner: $assigner, r: $rnt
            },
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("保存指派数据出现错误：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        proruntip("更新或保存指派数据已完成！"); $("#examModal").modal('hide');
                        $("#examModal .modal-title").html(""); $("#examModal .modal-body").html("");
                        break;
                    case "zero": $("#examassmsg").html("出错：未能更新或保存指派数据！"); break;
                    case "dberror": $("#examassmsg").html("更新或保存指派数据失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#examassmsg").html("更新或保存指派数据发生异常！"); break;
                }
            }
        })
    })

    //教师模块4====数据分析 ==================================================================================
    //教师模块4====数据分析 试卷分析 anadataexam------------------------------------------
    $(document).on("click", "#anadataexam", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analexamui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='bg-warning'>加载试卷数据分析界面出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                $("#runarea").html(data);
                //试卷列表预加载
                $.ajax({
                    url: "xexpand/exam/examloadlist.ashx", async: false,
                    type: "GET", data: { r: $rnt },
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#anaexaminfo").html("加载试卷列表数据出错：" + jqXHR.status + " ， " + errorThrown);
                        return false;
                    },
                    success: function (data) {
                        var $tmpdata = $.parseJSON(data);
                        switch ($tmpdata.Stat) {
                            case "ok":
                                var $dataarr = $tmpdata.examdata.split("|");
                                for (var i = 0; i < $dataarr.length; i++) {
                                    var $tmparr = $dataarr[i].split(",");
                                    var $examtxt = $tmparr[1];
                                    var $examunit = $tmparr[3] == "0" ? "综合复习" : "第" + $tmparr[3] + "单元";
                                    var $examrang = $tmparr[4] == "0" ? "所有班级" : "任教班级";
                                    var $addinfo = ['<button class="dropdown-item" data-eid="' + $tmparr[0] + '">'
                                        + (i + 1) + '-' + $examtxt + '<span style="font-size:12px;">-[' + $examunit + '/' + $examrang + ']</span></td>',
                                        '</button>'].join("");
                                    $("#anaexamlistmenu").append($addinfo);
                                }
                                break;
                            case "zero": $("#anaexaminfo").html("<p class='bg-warning'>暂无试卷，请在试卷管理中先创建试卷！</p>"); break;
                            case "dberror": $("#anaexaminfo").html("加载试卷列表数据失败！"); break;
                            case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                            default: $("#anaexaminfo").html("加载试卷列表数据出现异常！"); break;
                        }
                        analoadgrade(); //加载班级列表
                    }
                })
            }
        })
    })

    // 教师模块4====数据分析 环境预处理 加载班级列表
    function analoadgrade() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examloadgrad.ashx", async: false,//同步，确保加载
            type: "POST", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#examgclist").html("加载班级数据出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        var $allgcarr = $tmpdata.results.split("|");
                        var $lay = $tmpdata.Layer;
                        if ($allgcarr.length == 0) { $("#examgclist").html("班级数据异常！！"); return false; }
                        var $spnbtn = '<span class="dansw danswoff" >G.c</span>';
                        var $tmphtm = ""; var $tmponehtm = ""; var $nowgrad = 0;
                        for (var i = 0; i < $allgcarr.length; i++) {
                            $tmponehtm = $spnbtn;
                            $gcarr = $allgcarr[i].split(",");
                            if ($nowgrad != $gcarr[2]) { $nowgrad = $gcarr[2]; }
                            $tmponehtm = $tmponehtm.replace("G.c", $gcarr[2] + "." + $gcarr[3]);
                            if ($lay == 1) { $tmponehtm = $tmponehtm.replace("danswoff", ""); } //管理员全部
                            else {//教师仅任教
                                if ($gcarr[4] == 1) {
                                    $tmponehtm = $tmponehtm.replace("danswoff", "fmygcs");
                                }
                            }
                            $tmphtm += $tmponehtm;
                        }
                        $("#examgclist").html($tmphtm);
                        $(".dansw").hide(); $(".fmygcs").show();
                        break;
                    case "zero": $("#examgclist").html("班级列表数据不存在，请先在平台创建班级！"); break;
                    case "dberror": $("#examgclist").html("获取班级列表失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#examgclist").html("获取班级列表发生异常！"); break;
                }
            }
        })
    }

    //教师模块4====数据分析 试卷分析 analoadexam 试卷相关成绩数据加载
    $(document).on("click", "#anaexamlistmenu button", function () {
        $(".dansw").removeClass("danswin danswsel").hide();//清除已有指派及练习标志
        $(".fmygcs").show();
        $("tm").attr("data-hide", 0).css("border", "solid 4px #0094ff");
        $("em").attr("data-sort", 0).css("border-color", "#C5D2DE #fff #fff #fff");
        $("tbody tr").remove(); $("#tbexamtjgc").hide();
        $("#anaexaminfo").html("读取试卷测试数据..."); $("#anaexamdata").html("");

        var $eid = $(this).attr("data-eid"); var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analexamdata.ashx", type: "POST", data: { eid: $eid, r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#anaexaminfo").html("<p class='bg-warning'>读取试卷测试数据出错！");
                proruntip("加载试卷测试数据出错：" + jqXHR.status + " ， " + errorThrown); return false;
            },
            success: function (data) {
                var $tmpdata = null;
                try { $tmpdata = $.parseJSON(data); } catch (e) { $tmpdata = null; }
                if (!$tmpdata) { $("#anaexaminfo").html("<p class='bg-warning'>返回数据解析失败：" + String(data).substring(0, 300) + "</p>"); return false; }
                switch ($tmpdata.Stat) {
                    case "ok"://处理数据
                        var $tmphtm = "";
                        if ($tmpdata.examdata == "Zero") {
                            $("#anaexaminfo").html($tmpdata.examtitle + "<p class='bg-warning'>读取试卷信息发生异常！");
                            return false;
                        }
                        if ($tmpdata.examdata != "0") {
                            $anamode = ($tmpdata.exsource == "1") ? "bank" : "legacy";
                            var $assstr = $tmpdata.exassign.split(",");
                            for (var i = 0; i < $assstr.length - 1; i++) {
                                $("#examgclist span:contains('" + $assstr[i] + "')").eq(0).addClass("danswsel").show();
                            }
                            var $asqulist = $tmpdata.examdata.split("|");
                            var $asqus = $asqulist.length;
                            $tmphtm = "<h5>" + $tmpdata.examtitle + "</h5>试卷习题数：" + $asqus;
                            var $maxtime = $tmpdata.exmaxtime * 1;
                            if ($maxtime == 0) { $tmphtm += " ，时间设置：默认值"; }
                            else if ($maxtime / $asqus < 10) { $tmphtm += " ，时间设置：(每题10秒,自动重设)"; }
                            else if ($maxtime / $asqus > 90) { $tmphtm += " ，时间设置：(每题90秒,自动重设)"; }
                            else { $tmphtm += " ，总时间设置：" + $maxtime; }
                            var $supbfb = ($tmpdata.exminpro - $tmpdata.exminpro % 100) / 100;
                            $tmphtm += "<br>准确率要求：达标 " + $tmpdata.exminpro % 100
                                + "，优秀 <span id='examsuptip'>" + ($supbfb == 0 ? 80 : $supbfb) + "</span>";
                            $tmphtm += " ， 当前可重做：" + ($tmpdata.exresub == 0 ? "否" : "是");
                            $("#anaexaminfo").html($tmphtm);
                            allexamdata($asqulist);//习题数据处理，答案项 1                            
                            if ($tmpdata.results == "Zero") {
                                $("#tbexamtj tbody").append("<tr><td>已完成</td><td>0</td><td></td><td></td></tr>");
                                return false;
                            }
                            else {
                                testdatatogcs($tmpdata.results);//个体数据列表 2                                
                            }
                        }
                        else { $("#anaexaminfo").html($tmpdata.examtitle + "<p class='bg-warning'>空白试卷，无习题！"); }
                        break;
                    case "dberror":
                        $("#anaexaminfo").html("<p class='bg-warning'>加载试卷分析数据失败！" + ($tmpdata.msg ? "<br>数据库错误：" + $tmpdata.msg : "") + "</p>");
                        break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#anaexaminfo").html("<p class='bg-warning'>加载试卷分析数据发生异常！返回内容：" + String(data).substring(0, 300) + "</p>"); break;
                }
            }
        })
    })

    //教师模块4====数据分析 试卷分析 试卷习题数据，答案项 1（旧试卷与题库试卷共用同一套行/统计逻辑）
    function allexamdata(examdata) {
        //题库试卷题型较多，逐题内容改由 analbankqu.ashx 按平台题库渲染（返回与旧版同构的 div，含题型名与判分比对串）
        var $qual = ($anamode == "bank") ? "xexpand/anal/analbankqu.ashx" : "xexpand/anal/analexamloadqu.ashx";
        var $qulist = ""; var $examarr = examdata;//1:1-(1)|4:2-(1)|2:3-(6)|5:4-(8)|3:5-?|9:6-(1)|9:7-(1)
        for (var i = 0; i < $examarr.length; i++) {
            var $tmparr = $examarr[i].split(":"); $qulist += $tmparr[0] + ",";
        }
        $qulist = $qulist.substring(0, $qulist.length - 1);
        $.ajax({
            url: $qual, type: "POST", async: false,
            data: { examdata: $qulist }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                $("#anaexamdata").html("读取试卷习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var tmpdata = null;
                try { tmpdata = $.parseJSON(data); } catch (e) { tmpdata = null; }
                if (!tmpdata) { $("#anaexamdata").html("试卷习题数据解析失败：" + String(data).substring(0, 300)); return false; }
                switch (tmpdata.Stat) {
                    case "ok":
                        //答案格文字为显示用答案，data-comp 为判分比对串（题库为 正确标记+选项字母，填空类无字母）
                        var $addtr = ['<tr style="font-size:12px;"><td>@M@</td><td class="analqu">@ID@</td>',
                            '<td data-comp="@CMP@">@DSP@</td><td>@LAY@</td>',
                            '<td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td><td></td>',
                            '<td class="datapic">', '-</td></tr></tr>'].join("");
                        var $quarr = $qulist.split(",");
                        $("#anaexamdata").html(tmpdata.results);//各习题基本html内容，不包含已删除习题
                        var $lararr = ["易", "中", "难"];
                        //只遍历题目根节点：题库题干可能含富文本子节点
                        $("#anaexamdata > div").each(function () {
                            $(this).hide();
                            var $quid = $(this).attr("id").replace("divexamqu", "");
                            var $qum = $(this).attr("data-qum") || ($(this).attr("data-qumode") == "1" ? "单选" : "复选");
                            var $answcmp = $(this).attr("data-answ") || $(this).children().eq(5).text().replace("答案：", "");
                            var $answdsp = $(this).attr("data-ansd") || $answcmp;
                            var $qul = $lararr[$(this).attr("data-qul") - 1] || "-";
                            $("#tbexamqulist tbody").append(fillquaddtr($addtr, $qum, $quid, $answcmp, $answdsp, $qul));
                            for (var i = 0; i < $quarr.length; i++) {   //splice过滤存在习题
                                if ($quarr[i] == $quid) { $isfind = $quarr.splice(i, 1); break; }
                            }
                        })
                        for (var i = 0; i < $quarr.length; i++) {   //学生数据中有习题，但试卷中已不存在
                            $("#tbexamqulist tbody").append(fillquaddtr($addtr, "-", $quarr[i], "-", "题已删", "？"));
                        }
                        break;
                    case "zero": $("#anaexamdata").html("试卷相关习题数据不存在，请确认是否已删除！"); break;
                    case "admin": alert("当前操作要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#anaexamdata").html("试卷相关习题数据加载异常：" + String(data).substring(0, 300)); break;
                }
            }
        })
    }

    //按占位符填充逐题统计行；答案字段可能含 $ 等字符，用函数替换避免被当作替换模式
    function fillquaddtr(tpl, qum, quid, answcmp, answdsp, qul) {
        return tpl.replace("@M@", function () { return qum; })
            .replace("@ID@", function () { return quid; })
            .replace("@CMP@", function () { return answcmp; })
            .replace("@DSP@", function () { return answdsp; })
            .replace("@LAY@", function () { return qul; });
    }

    //教师模块4====数据分析 试卷分析 测试数据，学生数据列表 2
    function testdatatogcs(testdata) {
        var $gcsarr = testdata.split("="); if ($gcsarr.length < 1) { return false; }
        var $examsupcj = $("#examsuptip").html() * 1;
        var $starstr = String.fromCodePoint('0x2b50');//String.fromCodePoint('0x1F3C5')=🏅,  0x2b50=⭐
        var $subsup = (100 - $examsupcj + 1) / 10;

        var $gcsl = $gcsarr.length;
        var $gcbj = "0.0";
        for (var i = 0; i < $gcsl; i++) {
            $starr = $gcsarr[i].split(",")
            if ($starr[0] != $gcbj) {
                $gcbj = $starr[0];
                $("#examgclist span:contains('" + $gcbj + "')").eq(0).addClass("danswin").show();
            }
            //星标记，三档，12，345，6-10 
            var $tmpstarstr = ""; var $subcj = 100 - $starr[2] * 1;
            if ($subcj <= $subsup * 2) { $tmpstarstr = $starstr + $starstr + $starstr; }
            else if ($subcj <= $subsup * 5) { $tmpstarstr = $starstr + $starstr; }
            else if ($subcj <= $subsup * 10) { $tmpstarstr = $starstr; }
            else $tmpstarstr = "";

            $tmptr = ["<tr><td>", (i + 1), "</td><td>", $starr[0], "</td><td>", $starr[1], "</td><td>", $starr[5],
                "</td><td data-cj=" + $starr[2] + ">", $starr[2],
                "</td><td style='text-align:left;padding-left:10px;'>", $tmpstarstr, "</td><td>",
                "<span class='gcsanal' data-toggle='tooltip' title='", $starr[4], "' data-answ='", $starr[4], "'>分析</span>",
                "</td><td>", $starr[3], "</td></tr>"].join("");
            $("#gcscjtb tbody").append($tmptr);
        }
        allcjstati("-");   //统计数据 3  ? 
    }

    //教师模块4====数据分析 试卷分析 全局人数、准确率  3
    function allcjstati(gc) {
        $("#tbexamtj tbody tr").remove();
        $("#gcscjtb td").removeClass("bg-success  bg-info");
        $("#tbexamqulist td").removeClass("bg-success bg-danger bg-info");
        $("#tbexamqulist tbody tr").each(function () { $(this).children().eq(3).nextUntil(".datapic").html(""); })
        var $cjarrl = 0; var $tjarr = new Array(0, 0, 0, 0);
        //所有学生答题数据
        $(".gcsanal").each(function () {
            if ($(this).parents("tr").is(":visible")) { $cjarrl++; } else { return true; }
            var $tmpansws = $(this).attr("data-answ").split("|");
            var $isr = 1;
            if ($(this).parent().next().text() == 1) {
                $tjarr[0]++; $tjarr[1] += $(this).parent().prev().prev().attr("data-cj") * 1;//首次人数、准确率
                $isr = 0;
            }
            else {
                $tjarr[2]++; $tjarr[3] += $(this).parent().prev().prev().attr("data-cj") * 1;//重刷人数、准确率
                $isr = 1;
            }
            //个人答题数据转各题数据:quid-answ,next
            for (var i = 0; i < $tmpansws.length; i++) {
                var $oneansw = $tmpansws[i].split("-");
                $(".analqu").each(function () {
                    if ($(this).text() == $oneansw[0]) {
                        if (($(this).next().attr("data-comp") || $(this).next().text()) == $oneansw[1]) {
                            $(this).nextAll().eq(2 + 5 * $isr).html($(this).nextAll().eq(2 + 5 * $isr).html() * 1 + 1);//ok++
                        }
                        var $answton = $oneansw[1].length;
                        for (j = 0; j < $answton; j++) {
                            switch ($oneansw[1].substring(j, j + 1)) {
                                case "A": $(this).nextAll().eq(3 + 5 * $isr).html($(this).nextAll().eq(3 + 5 * $isr).html() * 1 + 1); break;
                                case "B": $(this).nextAll().eq(4 + 5 * $isr).html($(this).nextAll().eq(4 + 5 * $isr).html() * 1 + 1); break;
                                case "C": $(this).nextAll().eq(5 + 5 * $isr).html($(this).nextAll().eq(5 + 5 * $isr).html() * 1 + 1); break;
                                case "D": $(this).nextAll().eq(6 + 5 * $isr).html($(this).nextAll().eq(6 + 5 * $isr).html() * 1 + 1); break;
                            }
                        }
                        return true;
                    }
                })
            }
        })


        $("#tbexamtj tbody").append("<tr><td>" + (gc == "-" ? "全部" : ("当前" + gc + "班")) + "</td><td>已完成</td><td>"
            + ($tjarr[0] + $tjarr[2]) + "</td><td>"
            + $tjarr[0] + "</td><td>" + $tjarr[2] + "</td></tr>");
        $("#tbexamtj tbody").append("<tr><td></td><td>准确率</td><td>"
            + ($cjarrl > 0 ? (($tjarr[1] + $tjarr[3]) / $cjarrl).toFixed(1) : "") + "</td><td>"
            + ($tjarr[0] > 0 ? ($tjarr[1] / $tjarr[0]).toFixed(1) : "") + "</td><td>"
            + ($tjarr[2] > 0 ? ($tjarr[3] / $tjarr[2]).toFixed(1) : "") + "</td></tr>");

        //各题正确率
        $("#tbexamqulist tbody tr").each(function () {
            $(this).children().eq(4).html(($(this).children().eq(4).text() == 0) ? "" : (100 * $(this).children().eq(4).text() / $tjarr[0]).toFixed(1));
            $(this).children().eq(9).html(($(this).children().eq(9).text() == 0) ? "" : (100 * $(this).children().eq(9).text() / $tjarr[2]).toFixed(1));
        })
    }

    //教师模块4====数据分析 试卷分析  成绩显隐
    $(document).on("click", "#anamidarea tm", function () {
        if ($(this).attr("data-hide") == 0) {
            $(this).attr("data-hide", 1).css("border", "solid 4px #ccc");
            $("#gcscjtb tbody tr").find("td:eq(4)").each(function () { $(this).html("***"); })
        }
        else {
            $(this).attr("data-hide", 0).css("border", "solid 4px #0094ff");
            $("#gcscjtb tbody tr").find("td:eq(4)").each(function () { $(this).html($(this).attr("data-cj")); })
        }
    })

    //教师模块4====数据分析 试卷分析 准确率/星标 排序（默认序号降序）
    $(document).on("click", "#anamidarea em", function () {
        if ($(this).attr("data-sort") == 0) {
            $(this).attr("data-sort", 1).css("border-color", "#000 #fff #fff #fff"); testdatasort(1);
        }
        else { $(this).attr("data-sort", 0).css("border-color", "#C5D2DE #fff #fff #fff"); testdatasort(0); }
    })
    function testdatasort(order) {
        var tb = $("#gcscjtb tbody").find("tr");
        var tblen = tb.length; var $col = order == 0 ? 0 : 4;
        for (var i = 0; i < tblen; i++) {
            for (var j = i; j < tblen; j++) {
                var v1 = ""; var v2 = "";
                switch ($col) {
                    case 0:
                        v1 = parseFloat($(tb).eq(i).find("td").eq(0).text() * 1);
                        v2 = parseFloat($(tb).eq(j).find("td").eq(0).text() * 1);
                        if (v1 > v2) { swaptbrow(i, j); } break;
                    case 4:
                        v1 = parseFloat($(tb).eq(i).find("td").eq(4).attr("data-cj") * 1);
                        v2 = parseFloat($(tb).eq(j).find("td").eq(4).attr("data-cj") * 1);
                        if (v1 < v2) { swaptbrow(i, j); } break;
                }
                tb = $("#gcscjtb tbody").find("tr");
            }
        }
    }
    function swaptbrow(i, k) {
        var tb = $("#gcscjtb tbody").find("tr");
        $(tb).eq(k).insertBefore($(tb).eq(i));
        $(tb).eq(i).insertAfter($(tb).eq(k));
    }

    //教师模块4====数据分析 试卷分析 测试数据 班级过滤
    $(document).on("click", "#anamidarea .dansw", function () {
        if ($("#tbexamqulist tbody tr").length == 0) { proruntip("当前没有选择试卷或试卷习题未添加！"); return false; }
        var $gc = $(this).text();
        var $bjrs = 0; $("#gcscjtb tbody tr").show(); $("#tbexamtjgc").hide();
        $("#gcscjtb tbody tr").each(function () {
            if ($(this).children().eq(1).text() == $gc) { $bjrs++; }
            else { $(this).hide(); }
        })
        proruntip($(this).text() + ($bjrs == 0 ? "没有练习数据！" : "班共 " + $bjrs + " 人次完成练习"));
        if ($bjrs == 0) { $("#gcscjtb tbody tr").show(); $gc = "-"; }
        else { $("#tbexamtjgc").show(); }
        allcjstati($gc);
    })

    $(document).on("click", "#tbexamtjgc", function () {
        $("#gcscjtb tbody tr").show();
        $(this).hide();
        allcjstati("-");
    })


    //教师模块4====数据分析 试卷分析 测试数据 个体，右查学生各题对错。
    $(document).on("click", ".gcsanal", function () {
        if ($(this).parent().hasClass("bg-info")) { return false; }
        else { $("#gcscjtb .bg-info").removeClass("bg-info"); $(this).parent().addClass("bg-info"); }
        $("#tbexamqulist td").removeClass("bg-success").removeClass("bg-danger");
        var $starr = $(this).attr("data-answ").split("|");
        var $isr = 1;
        if ($(this).parent().next().text() == 1) { $isr = 0; }
        for (var i = 0; i < $starr.length; i++) {
            var $oneansw = $starr[i].split("-");
            $(".analqu").each(function () {
                if ($(this).text() == $oneansw[0]) {
                    classsel = (($(this).next().attr("data-comp") || $(this).next().text()) == $oneansw[1]) ? "bg-success" : "bg-danger";
                    var $answton = $oneansw[1].length;
                    for (j = 0; j < $answton; j++) {
                        switch ($oneansw[1].substring(j, j + 1)) {
                            case "A": $(this).nextAll().eq(3 + 5 * $isr).addClass(classsel); break;
                            case "B": $(this).nextAll().eq(4 + 5 * $isr).addClass(classsel); break;
                            case "C": $(this).nextAll().eq(5 + 5 * $isr).addClass(classsel); break;
                            case "D": $(this).nextAll().eq(6 + 5 * $isr).addClass(classsel); break;
                        }
                    }
                    return true;
                }
            })
        }
    })

    //教师模块4====数据分析 试卷分析 习题列表点击时切换相应习题内容显示，左查学生本题对错。
    $(document).on("click", ".analqu", function () {
        if ($(this).hasClass("bg-info")) { return false; }
        $("#tbexamqulist .bg-info").removeClass("bg-info"); $(this).addClass("bg-info");
        var $divquid = "#divexamqu" + $(this).text();
        $("#anaexamdata div").hide(); $($divquid).show();
        $("#gcscjtb .bg-success").removeClass("bg-success");
        var $answ = "|" + $(this).text() + "-" + ($(this).next().attr("data-comp") || $(this).next().text());
        $(".gcsanal").each(function () {
            $stansw = "|" + $(this).attr("data-answ");
            if ($stansw.indexOf($answ) >= 0) { $(this).parent().prev().prev().addClass("bg-success"); }
        })
    })

    //"show.bs.popover
    $(document).on("click", ".datapic span", function () {
        //$(".datapic span").popover('hide');
        //$(this).popover('toggle');
        //var $abc = $("#tbexamtj").prop("outerHTML");
        ////$(this).popover({
        ////    html: true, title: "图表分析", placement: "left", toggle:"popover",
        ////    container: "#anarightarea", content: "<div class='addpop'></div>"
        ////});
        //$(".popover").css("max-width", "800px");
        ////
        //$(".addpop").html($abc);// 执行一些动作...
        ////$(this).on('show.bs.popover', function () {

        ////})
    })

    //=============================================================
    //教师模块4====数据分析 随机练习
    $(document).on("click", "#anadatarand", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analrandui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='bg-warning'>加载随机数据分析界面出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                $("#runarea").html(data);
                //班级列表预加载
                $.ajax({
                    url: "xexpand/exam/examloadgrad.ashx", async: false,//同步，确保加载
                    type: "POST", data: { r: $rnt },
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#analgclist").html("加载班级数据出现错误：" + jqXHR.status + " ， " + errorThrown);
                    },
                    success: function (data) {
                        var $tmpdata = $.parseJSON(data);
                        switch ($tmpdata.Stat) {
                            case "ok":
                                var $allgcarr = $tmpdata.results.split("|");
                                if ($allgcarr.length == 0) { $("#analgclist").html("班级数据异常！！"); return false; }
                                var $tmphtm = "<li id='gcmiss'><span>?年级</span><div><ul><li>异常0.0</li>";
                                var $tmpbj = "<li>G.c</li>"; var $tmponehtm = ""; var $nowgrad = 0;
                                for (var i = 0; i < $allgcarr.length; i++) {
                                    $tmponehtm = $tmpbj;
                                    $gcarr = $allgcarr[i].split(",");
                                    if ($nowgrad != $gcarr[2]) {
                                        $tmphtm += "</ul></div></li><li><span>" + $gcarr[2] + "年级</span><div><ul>"; $nowgrad = $gcarr[2];
                                    }
                                    $tmponehtm = $tmponehtm.replace("G.c", $gcarr[2] + "." + $gcarr[3]);
                                    $tmphtm += $tmponehtm;
                                }
                                $("#analgclist").html($tmphtm + "</ul></div></li>");
                                $("#gcmiss").appendTo($("#analgclist"));
                                $("#datapurgerun").attr("data-gc", "-");
                                break;
                            case "zero": $("#examgclist").html("班级列表数据不存在，请先在平台创建班级！"); break;
                            case "dberror": $("#examgclist").html("获取班级列表失败"); break;
                            case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                            default: $("#examgclist").html("获取班级列表发生异常！"); break;
                        }
                    }
                })
            }
        })
    })

    //教师模块4====数据分析 随机练习 折叠菜单 年级切换
    $(document).on("click", "ul.xztaccordion li span", function () {
        $(this).parent().siblings().removeClass("njselect").find("div").hide();
        $(this).parent().addClass("njselect");
        $(this).next().slideDown(1000);
    })

    //教师模块4====数据分析 随机练习 班级选择,加载随机成绩数据(指定或全部)
    $(document).on("click", ".njselect div ul li ", function () {
        var $gc = $(this).html();
        analrandgcdataload($gc);
    })

    function analrandgcdataload(gc) {
        var $gc = gc;
        var $tjset = $("#selrandnum option:selected").val(); //所有或最近N次成绩，3，5，10
        var $rnt = new Date().getTime();
        $("#examrandgctb tbody tr").remove(); $("#randdatatip").html("");
        if ($gc == "异常0.0") { $gc = "0.0"; }
        $("#datapurgerun").attr("data-gc", "");
        $.ajax({
            url: "xexpand/anal/analrandgcdata.ashx", type: "POST", data: { gc: $gc, rs: $tjset, r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#randdatatip").html("加载 " + $gc + " 班级随机练习数据出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        var $cjarr = $tmpdata.results.split("|");
                        var $tri = 0; var $nowsid = ""; var $nownm = ""; var $tmpcj = ""; var $tmphtm = "";
                        for (var i = 0; i < $cjarr.length; i++) {
                            $onearr = $cjarr[i].split(","); // stid, testcj, examdata
                            if ($nowsid != $onearr[0]) {
                                if ($tri > 0) {
                                    $tmphtm += "<tr><td>" + $tri + "</td><td>" + $nowsid + "</td><td>" + $nownm
                                        + "</td><td></td><td></td><td class='analrandcjtd'> " + $tmpcj + "</td></tr>";
                                    //$("#examrandgctb tbody").append($tmphtm);
                                }
                                $tri += 1; $nowsid = $onearr[0]; $nownm = $onearr[1];
                                $tmpcj = $onearr[2];
                            }
                            else {
                                $tmpcj += "," + $onearr[2];
                            }
                        }
                        $tmphtm += "<tr><td>" + $tri + "</td><td>" + $nowsid + "</td><td>" + $nownm
                            + "</td></td><td><td></td><td class='analrandcjtd'> " + $tmpcj + "</td></tr>";
                        $("#examrandgctb tbody").append($tmphtm);
                        $("#randdatatip").html(" " + $gc + " 班级随机练习数据");
                        $("#examrandgctb tbody tr").each(function () {
                            var $tmpcj = $(this).children().eq(5).html().trim();
                            var $stcjarr = ""; var $stcjsum = 0;
                            if ($tmpcj.length > 0) {
                                $stcjarr = $tmpcj.split(",");
                                for (i = 0; i < $stcjarr.length; i++) { $stcjsum += $stcjarr[i] * 1; }
                                $(this).children().eq(3).html($stcjarr.length);
                                $(this).children().eq(4).html(($stcjsum / $stcjarr.length).toFixed(1));
                            }
                        })
                        $("#datapurgerun").attr("data-gc", $gc);
                        break;
                    case "zero":
                        if ($gc == "0.0") { $("#randdatatip").html("无异常未入班学生数据！"); }
                        else {
                            $("#randdatatip").html("请确认 " + $gc + " 班级学生名单是否已导入/添加！");
                        }
                        break;
                    case "dberror": $("#randdatatip").html("获取 " + $gc + " 班级随机练习数据失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#randdatatip").html("获取 " + $gc + " 班级随机练习数据发生异常！"); break;
                }
            }
        })
    }

    //教师模块4====数据分析 随机练习，随机数据清理
    $(document).on("click", "#randdatapurge", function () {
        if ($("#examrandgctb tbody tr").length == 0) { proruntip("无相关学生数据"); return false; }
        $("#randdatetxt").val("");
        $("#analrandModal").modal({ backdrop: "static" })
    })

    //教师模块4====数据分析 随机练习，随机数据清理 确认
    $(document).on("click", "#datapurgerun", function () {
        var $purgedays = $("#randdatetxt").val();
        var r = /^\+?[1-9][0-9]*$/;　　//正整数
        if (r.test($purgedays)) { ; }
        else { proruntip("输入天数必须是正整数！"); return false; }

        var $gc = $("#datapurgerun").attr("data-gc");
        var $stlist = $gc;
        $("#examrandgctb tbody tr").each(function () {
            $stlist += "|" + $(this).children().eq(1).html();
        })
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analrandgcdatapur.ashx", type: "POST", data: { gc: $gc, stlist: $stlist, days: $purgedays, r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("清理 " + $gc + " 班级随机练习数据出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                console.log(data);
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        proruntip($gc + " 班级随机练习数据清理已完成");
                        $("#analrandModal").modal("hide");
                        analrandgcdataload($gc);
                        break;
                    case "dberror": proruntip("清理 " + $gc + " 班级随机练习数据失败！");; break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("清理 " + $gc + " 班级随机练习数据发生异常！"); break;
                }
            }
        })
    })

    //=============================================================
    //教师模块4====数据分析 单元数据
    $(document).on("click", "#anadataunit", function () {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analunitui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='bg-warning'>加载单元数据分析界面出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                $("#runarea").html(data);
                $.ajax({
                    url: "xexpand/anal/analunitload.ashx", async: false,
                    type: "POST", data: { r: $rnt },
                    error: function (jqXHR, textStatus, errorThrown) {
                        $("#analunitlist").html("加载班级数据出现错误：" + jqXHR.status + " ， " + errorThrown);
                    },
                    success: function (data) {
                        var $tmpdata = $.parseJSON(data);
                        switch ($tmpdata.Stat) {
                            case "ok":
                                console.log($tmpdata.results);
                                var $unitarr = $tmpdata.results.split("|");
                                if ($unitarr.length == 0) { $("#analunitlist").html("单元数据异常！！"); return false; }
                                var $tmphtm = "";
                                for (var i = 0; i < $unitarr.length; i++) {
                                    $tmphtm += "<a href='javascript:void(0)' class='list-group-item list-group-item-action'>"
                                        + $unitarr[i] + "</a>";
                                }
                                $("#analunitlist").html("<div class='container'><h6>单元列表(习题数)</h5><div class='list-group'>"
                                    + $tmphtm + "</div></div>");
                                break;
                            case "zero": $("#analunitlist").html("未找到单元列表数据，请管理员先创建单元！"); break;
                            case "dberror": $("#analunitlist").html("获取单元列表失败"); break;
                            case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                            default: $("#analunitlist").html("获取单元列表发生异常！"); break;
                        }
                    }
                })
            }
        })
    })

    //教师模块4====数据分析 单元数据，单元数据加载
    $(document).on("click", "#analunitlist .list-group-item-action", function () {
        var $unitid = $(this).text();
        $("#selanalunit").html($unitid);
        $unitid = $unitid.substring(0, $unitid.indexOf("-"));
        $("#divunitquinfo").html("");
        $("#unitqueslisttb tbody tr").remove();
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analunitdata.ashx", type: "POST", data: { unitid: $unitid, r: $rnt }, //async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                proruntip("加载 " + $unitid + " 单元数据出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "ok":
                        var $cjarr = $tmpdata.results.split("|");
                        var $tmphtm = "";
                        var $lararr = ["易", "中", "难"];
                        for (var i = 0; i < $cjarr.length; i++) {
                            $onearr = $cjarr[i].split(","); // id,qu,sa,sb,sc,sd
                            $tmphtm += "<tr><td>" + $onearr[1] + "</td><td class='analunitqutd'>" + $onearr[0]
                                + "</td><td>" + $onearr[3] + "</td><td>"
                                + $lararr[$onearr[10] - 1] + "</td><td>" + $onearr[2]
                                + "</td><td>" + $onearr[4] + "+" + $onearr[5] + "</td><td>"
                                + "</td><td>" + $onearr[6] + "</td><td>" + $onearr[7]
                                + "</td><td>" + $onearr[8] + "</td><td>" + $onearr[9] + "</td></tr>";
                        }
                        $("#unitqueslisttb tbody").append($tmphtm);
                        //var $tmppro = "<div class='progress-bar bg-info progress-striped' role='progressbar' aria-valuemin='0'"
                        //    + "aria-valuemax='100' style='min-width: 3em;width:0%;'>0%</div>";

                        $("#unitqueslisttb tbody tr").each(function () {
                            var $sums = 0; var $oks = 0; //百分比计算
                            if ($(this).children().eq(4).text() != 0) {
                                var $rsarr = $(this).children().eq(5).text().split("+");
                                $sums = $rsarr[0] * 1 + $rsarr[1] * 1;
                                $(this).children().eq(6).html(($rsarr[0] * 100 / $sums).toFixed(2));
                                $(this).children().eq(6).nextAll().each(function () {
                                    $(this).html($(this).text() != 0 ? ($(this).text() * 100 / $sums).toFixed(2) : "");
                                })
                            }
                            else { $(this).children().eq(3).nextAll().html(""); }
                        })
                        break;
                    case "zero": proruntip("当前单元暂无习题！"); break;
                    case "dberror": proruntip("获取单元练习数据失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: proruntip("获取单元练习数据发生异常！"); break;
                }
            }
        })
    })

    //教师模块4====数据分析 单元数据，单元数据习题加载
    //单元题目已改为平台题库（多题型），逐题内容复用 analbankqu.ashx 的题库渲染（返回含题型/选项/答案的 div 片段）
    $(document).on("click", ".analunitqutd", function () {
        $("#divunitquinfo").html("");
        var $quid = $(this).text();
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analbankqu.ashx", type: "POST", data: { examdata: $quid, r: $rnt }, datatype: "json",
            error: function (jqXHR, textStatus, errorThrown) {
                $("#divunitquinfo").html("读取习题数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var tmpdata = $.parseJSON(data);
                switch (tmpdata.Stat) {
                    case "ok":
                        $("#divunitquinfo").html(tmpdata.results); break;
                    case "zero":
                        proruntip("习题数据不存在或已标记删除！");
                        $("#divunitquinfo").html("【" + $quid + "】 习题数据不存在或已标记删除！"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                }
            }
        })
    })

    //=============================================================
    //教师模块4====数据分析 班级汇总分析
    $(document).on("click", "#anadataclass", function () {
        $("#runarea").html("");
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/anal/analclassui.htm", type: "GET", data: { r: $rnt }, async: false,
            error: function (jqXHR, textStatus, errorThrown) {
                $("#runarea").html("<p class='bg-warning'>加载班级汇总分析界面出错：" + jqXHR.status + " ， " + errorThrown);
                return true;
            },
            success: function (data) {
                $("#runarea").html(data);
                analoadgrade2();//加载班级列表
            }
        })
    })

    // 教师模块4====数据分析 班级汇总分析 环境预处理 加载班级列表
    function analoadgrade2() {
        var $rnt = new Date().getTime();
        $.ajax({
            url: "xexpand/exam/examloadgrad.ashx", async: false,//同步，确保加载
            type: "POST", data: { r: $rnt },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#anaexaminfo").html("加载班级数据出现错误：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "zero": $("#anaexaminfo").html("班级列表数据不存在，请联系管理员确认是否已指定任教班级！"); break;
                    case "ok":
                        var $allgcarr = $tmpdata.results.split("|");
                        var $lay = $tmpdata.Layer;
                        if ($allgcarr.length == 0) { $("#anaexaminfo").html("班级数据异常！！"); return false; }
                        var $option = '<option>G.c</option>';
                        for (var i = 0; i < $allgcarr.length; i++) {
                            var $gcarr = $allgcarr[i].split(",");
                            var $gc = $gcarr[2] + "." + $gcarr[3];
                            $option = "<option value='" + $gc + "'>" + $gc + "</option>";
                            if ($lay == 1) { $("#analgcsel").append($option); } //管理员全部,教师仅任教
                            else if ($gcarr[4] == 1) { $("#analgcsel").append($option); }
                        }
                        break;
                    case "dberror": $("#anaexaminfo").html("获取班级列表失败"); break;
                    case "admin": alert("要求管理员或教师身份登录！"); location.reload(); break;
                    default: $("#anaexaminfo").html("获取班级列表发生异常！"); break;
                }
            }
        })
    }

    // 教师模块4====数据分析 班级汇总分析 班级切换加载可用试卷列表
    $(document).on("change", "#analgcsel", function () {
        var $gcval = $("#analgcsel option:selected").val();//var $gcval = $("#analgcsel").selectedIndex;
        if ($gcval == 0) { return false; }
        $("#analexamsel option").eq(0).nextAll().remove();
        $("#tbexamqulist tbody tr,#gcscjtb tbody tr").remove();
        $("#anastdatareload").attr({ "data-gc": $gcval, "disabled": true });
        $.ajax({
            url: "xexpand/anal/analclassexamlist.ashx", type: "POST", data: { gc: $gcval },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#anaexaminfo").html("加载班级试卷列表数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {
                var $tmpdata = $.parseJSON(data);
                switch ($tmpdata.Stat) {
                    case "zero":
                        $("#anaexaminfo").html("当前班级没有可分析试卷：<br>无指派试卷或历史数据！").next().html("");
                        break;
                    case "ok":
                        $("#anaexaminfo").html("当前试卷数：" + $tmpdata.examcount + "<br>请选择试卷察看相关数据！")
                            .next().html("");
                        var $listarr = $tmpdata.examdata.split("|");
                        if ($listarr.length == 0) { $("#anaexaminfo").html("获取试卷列表数据异常！！"); return false; }
                        var $option = '<option>G.c</option>';
                        for (var i = 0; i < $listarr.length; i++) {
                            var $examarr = $listarr[i].split(",");
                            $option = "<option value='" + $examarr[0] + "'>" + $examarr[1] + "</option>";
                            $("#analexamsel").append($option);
                        }
                        break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break
                    case "dberror": $("#anaexaminfo").html("获取可分析试卷列表失败").next().html(""); break;
                }
            }
        })
    })

    // 教师模块4====数据分析 班级汇总分析 可用试卷列表点击
    $(document).on("change", "#analexamsel", function () {
        var $examid = $("#analexamsel option:selected").val(); if ($examid == 0) { return false; }
        $("#anastdatareload").attr({ "data-exid": $examid });
        loadgctestdata();
    })

    // 教师模块4====数据分析 班级汇总分析 已加载试卷数据刷新
    $(document).on("change", "#anastdatareload", function () { loadgctestdata(); })

    // 教师模块4====数据分析 班级汇总分析 可用试卷列表点击，加载测试数据
    function loadgctestdata() {
        var $gcval = $("#anastdatareload").attr("data-gc");
        var $exid = $("#anastdatareload").attr("data-exid");
        $("#tbexamqulist tbody tr,#gcscjtb tbody tr").remove();
        $("tm").attr("data-hide", 0).css("border", "solid 4px #0094ff");
        $("em").attr("data-sort", 0).css("border-color", "#C5D2DE #fff #fff #fff");
        $("#analgcarea #isresub").prop("checked", true);
        $.ajax({
            url: "xexpand/anal/analclassexamdata.ashx", type: "POST", data: { gc: $gcval, eid: $exid },
            error: function (jqXHR, textStatus, errorThrown) {
                $("#anaexaminfo").html($("#analexamsel option:selected").text()
                    + "<br>加载试卷数据出错：" + jqXHR.status + " ， " + errorThrown);
            },
            success: function (data) {

                var $tjson = null;
                try { $tjson = $.parseJSON(data); } catch (e) { $tjson = null; }
                if (!$tjson) { $("#anaexaminfo").html("<p class='bg-warning'>返回数据解析失败：" + String(data).substring(0, 300) + "</p>"); return false; }
                switch ($tjson.Stat) {
                    case "zero":
                        $("#anaexaminfo").html("当前班级没有可分析试卷：<br>无指派试卷或历史数据！").next().html("");
                        break;
                    case "ok":
                        var $asqulist = $tjson.examdata.split("|");
                        var $asqus = $asqulist.length;
                        $tmphtm = "<h6>" + $tjson.examtitle + "</h6>";
                        $tmphtm += "当前指派状态：" + ($tjson.exassign.indexOf($gcval + ",") >= 0 ? "有效，学生可练习" : "已结束，历史数据");
                        $tmphtm += "<br>习题数：" + $asqus
                        var $maxtime = $tjson.exmaxtime * 1;
                        if ($maxtime == 0) { $tmphtm += " ，时间：默认值"; }
                        else if ($maxtime / $asqus < 10) { $tmphtm += " ，时间：(每题10秒,自动重设)"; }
                        else if ($maxtime / $asqus > 90) { $tmphtm += " ，时间：(每题90秒,自动重设)"; }
                        else { $tmphtm += " ，总时间设置：" + $maxtime; }
                        var $supbfb = ($tjson.exminpro - $tjson.exminpro % 100) / 100;
                        $tmphtm += "<br>准确率：达标 " + $tjson.exminpro % 100
                            + "，优秀 <span id='examsuptip'>" + ($supbfb == 0 ? 80 : $supbfb) + "</span>";
                        $tmphtm += " ， 允许重做：" + ($tjson.exresub == 0 ? "否" : "是");
                        $anamode = ($tjson.exsource == "1") ? "bank" : "legacy";
                        $("#anaexaminfo").html($tmphtm);
                        if ($tjson.results == "Zero") {
                            $("#anaexaminfo").next().html("当前班级未找到学生信息<br>请检查是否已导入学生名单！");
                            return false;
                        }
                        allexamdata($asqulist);//习题数据处理，答案项 1       
                        testdatatogcs2($tjson.results);//个体数据列表 2    
                        allcjstati2();   //统计数据 3  ? 
                        // 指派状态中的试卷才可能需要在教学中刷新加载学生即时递交数据
                        $("#anastdatareload").attr({ "disabled": $tjson.exassign.indexOf($gcval + ",") >= 0 ? false : true });
                        //如指派中但禁止重刷，学生全部完成则同样无须刷新。代码未处理。
                        break;
                    case "admin": alert("当前操作需教师或管理员身份"); location.reload(); break
                    case "dberror": $("#anaexaminfo").html("<p class='bg-warning'>获取班级分析数据失败！" + ($tjson.msg ? "<br>数据库错误：" + $tjson.msg : "") + "</p>"); break;
                    default: $("#anaexaminfo").html("<p class='bg-warning'>加载班级分析数据发生异常！返回内容：" + String(data).substring(0, 300) + "</p>"); break;
                }
            }
        })
    }

    //教师模块4====数据分析  班级汇总分析 试卷分析 测试数据，学生数据列表 2
    function testdatatogcs2(testdata) {
        $("#gcscjtb tbody tr").remove();
        var $gcval = $("#anastdatareload").attr("data-gc");
        var $gcsarr = testdata; if ($gcsarr.length < 1) { return false; }
        var $examsupcj = $("#examsuptip").html() * 1;
        var $starstr = String.fromCodePoint('0x2b50');
        var $subsup = (100 - $examsupcj + 1) / 10;

        var $gcsl = $gcsarr.length;
        var $gcbj = $("#analgcsel option:selected").val();
        for (var i = 0; i < $gcsl; i++) {
            //星标记，三档，12，345，6-10 
            var $tmpstarstr = ""; var $subcj = 100 - $gcsarr[i].cj * 1;
            if ($subcj <= $subsup * 2) { $tmpstarstr = $starstr + $starstr + $starstr; }
            else if ($subcj <= $subsup * 5) { $tmpstarstr = $starstr + $starstr; }
            else if ($subcj <= $subsup * 10) { $tmpstarstr = $starstr; }
            else $tmpstarstr = "";

            var $tcj = $gcsarr[i].cj >= 0 ? $gcsarr[i].cj : ""
            $tmptr = ["<tr><td>", (i + 1), "</td><td>", $gcval, "</td><td>", $gcsarr[i].Snum, "</td><td>", $gcsarr[i].Sname,
                "</td><td data-cj='", $tcj, "'>", $tcj,
                "</td><td style='text-align:left;padding-left:10px;'>", $tmpstarstr, "</td><td>",
                "<span class='gcsanal' data-toggle='tooltip' title='", $gcsarr[i].examdata,
                "' data-answ='", $gcsarr[i].examdata, "'>分析</span>",
                "</td><td>", ($gcsarr[i].bh >= 0 ? $gcsarr[i].bh : ""), "</td></tr>"].join("");
            $("#gcscjtb tbody").append($tmptr);
        }
    }

    //教师模块4====数据分析 班级汇总分析 试卷分析 全局人数、准确率  3
    function allcjstati2() {
        $("#tbexamtj tbody tr").remove();
        $("#gcscjtb td").removeClass("bg-success").removeClass("bg-info");
        $("#tbexamqulist td").removeClass("bg-success").removeClass("bg-danger").removeClass("bg-info");
        $("#tbexamqulist tbody tr").each(function () { $(this).children().eq(3).nextUntil(".datapic").html(""); })
        var $cjarrl = 0; var $tjarr = new Array(0, 0, 0, 0, 0);
        //所有学生答题数据
        $(".gcsanal").each(function () {
            if ($(this).parents("tr").is(":visible")) { $cjarrl++; } else { return true; }
            var $tmpansws = $(this).attr("data-answ").split("|");
            var $isr = 1;
            switch ($(this).parent().next().text()) {
                case "1":
                    $tjarr[0]++; $tjarr[1] += $(this).parent().prev().prev().attr("data-cj") * 1;//首次人数、准确率
                    $isr = 0; break;
                case "2":
                    $tjarr[2]++; $tjarr[3] += $(this).parent().prev().prev().attr("data-cj") * 1;//重刷人数、准确率
                    $isr = 1; break;
                default:
                    $tjarr[4]++;
                    break;
            }
            //个人答题数据转各题数据:quid-answ,next
            for (var i = 0; i < $tmpansws.length; i++) {
                var $oneansw = $tmpansws[i].split("-");
                $(".analqu").each(function () {
                    if ($(this).text() == $oneansw[0]) {
                        if (($(this).next().attr("data-comp") || $(this).next().text()) == $oneansw[1]) {
                            $(this).nextAll().eq(2 + 5 * $isr).html($(this).nextAll().eq(2 + 5 * $isr).html() * 1 + 1);//ok++
                        }
                        var $answton = $oneansw[1].length;
                        for (j = 0; j < $answton; j++) {
                            switch ($oneansw[1].substring(j, j + 1)) {
                                case "A": $(this).nextAll().eq(3 + 5 * $isr).html($(this).nextAll().eq(3 + 5 * $isr).html() * 1 + 1); break;
                                case "B": $(this).nextAll().eq(4 + 5 * $isr).html($(this).nextAll().eq(4 + 5 * $isr).html() * 1 + 1); break;
                                case "C": $(this).nextAll().eq(5 + 5 * $isr).html($(this).nextAll().eq(5 + 5 * $isr).html() * 1 + 1); break;
                                case "D": $(this).nextAll().eq(6 + 5 * $isr).html($(this).nextAll().eq(6 + 5 * $isr).html() * 1 + 1); break;
                            }
                        }
                        return true;
                    }
                })
            }
        })
        var $fxstr = ["<table class='table-hover table-condensed table-bordered' style ='width:95%;min-width:300px; margin:5px auto;text-align:center;' >",
            "<thead> <tr style='font-size:14px;'><th>班级人数</th>",
            "<th>首次(A1)</th><th>重刷(A2)</th><th>合计人次</th></tr></thead>"].join("");
        $fxstr += "<tbody><tr style='font-size:14px;'><td>" + ($tjarr[0] + $tjarr[4]) + "</td><td>"
            + $tjarr[0] + "</td><td>" + $tjarr[2] + "</td><td>" + ($tjarr[0] + $tjarr[2]) + "</td></tr>";
        $fxstr += "<tr style='font-size:14px;'><td>准确率</td><td>"
            + ($tjarr[0] > 0 ? ($tjarr[1] / $tjarr[0]).toFixed(1) : "") + "</td><td>"
            + ($tjarr[2] > 0 ? ($tjarr[3] / $tjarr[2]).toFixed(1) : "") + "</td><td>"
            + ($tjarr[0] + $tjarr[2] > 0 ? (($tjarr[1] + $tjarr[3]) / ($tjarr[0] + $tjarr[2])).toFixed(1) : "")
            + "</td></tr></tbody></table>";
        $("#anaexaminfo").next().html($fxstr);

        //各题正确率
        $("#tbexamqulist tbody tr").each(function () {
            $(this).children().eq(4).html(($(this).children().eq(4).text() == 0) ? "" : (100 * $(this).children().eq(4).text() / $tjarr[0]).toFixed(1));
            $(this).children().eq(9).html(($(this).children().eq(9).text() == 0) ? "" : (100 * $(this).children().eq(9).text() / $tjarr[2]).toFixed(1));
        })
    }

    //教师模块4====数据分析 班级汇总分析  成绩显隐
    $(document).on("click", "#analgcarea tm", function () {
        if ($(this).attr("data-hide") == 0) {
            $(this).attr("data-hide", 1).css("border", "solid 4px #ccc");
            $("#gcscjtb tbody tr").find("td:eq(4)").each(function () {
                if ($(this).attr("data-cj") * 1 > 0) { $(this).html("***"); }
            })
        }
        else {
            $(this).attr("data-hide", 0).css("border", "solid 4px #0094ff");
            $("#gcscjtb tbody tr").find("td:eq(4)").each(function () {
                if ($(this).attr("data-cj") * 1 > 0) { $(this).html($(this).attr("data-cj")); }
            })
        }
    })

    //教师模块4====数据分析 试卷分析 准确率/星标 排序（默认序号降序）
    $(document).on("click", "#analgcarea em", function () {
        if ($(this).attr("data-sort") == 0) {
            $(this).attr("data-sort", 1).css("border-color", "#000 #fff #fff #fff"); testdatasort(1);
        }
        else { $(this).attr("data-sort", 0).css("border-color", "#C5D2DE #fff #fff #fff"); testdatasort(0); }
    })

    //教师模块4====数据分析 班级汇总分析  重刷显隐
    $(document).on("click", "#analgcarea #isresub", function () {
        var $sethide = $(this).prop("checked");
        $("#gcscjtb tbody tr").find("td:eq(7)").each(function () {
            if ($(this).text() == "2") { $(this).parent().css("display", $sethide ? "" : "none") }
        })
    })


    //共用模态窗口=====================================================================================
    //var $titile = "txt"; //var $bodytxt = "txt&html"; //var $okmode = x;
    //xztmodal($titile, $bodytxt, $okmode);
    function funxztmodal(titile, bodytxt, okmode) {
        $("#myModal .modal-title").html(titile);
        $("#myModal .modal-body").html(bodytxt);
        $("#myModalok").prop("data-xzmode", okmode);
        $("#myModal").modal({ backdrop: "static" })
    }

    //共用模态窗口确定处理
    $(document).on("click", "#myModalok", function () {
        //$(".xztsecmenu").show();
        var $modelx = $(this).prop("data-xzmode");
        switch ($modelx) {
            case 101: //学生在线模式选择，未登录
            case 102: //教师管理模式选择，未登录
            case 901: //无效单元删除
                break;
            case 201: //自主复习确认退出练习，练习环境复原
                $("#freelist").html("请选择自主复习方式！");
                clearTimeout(clockid); $("#qutime").html("00:00");//停止倒计时
                $("#freecj").html("0/0");
                $("#qusumit").prop("data-mode", "X");
                $(".btn-fx,#freeansw input").attr("disabled", true);
                $(".answtip").removeClass("answtip");
                $("#freequs, #freeansw span").html("习题未加载");
                $("#freemode").html("请选择自主复习方式！");
                $(".xztsecmenu button").attr("disabled", false).css("pointer-events", "");
                break;
            case 202://在线测试退出
                clearTimeout(clockid); $("#RunexamModal").modal("hide"); break;
            case 210: break;//未达最低正确率
            case 300:
                var $xztmode = $("input[name='rbtnqm']:checked").val();
                funqueditaddone($xztmode); break;     //题库建设（已下线），习题新增
            case 301: funqueditdelone(); break;     //题库建设（已下线），习题删除
            case 302: funqueditsaveone(); break;    //题库建设（已下线），习题保存
            case 303: seteview(); break;            //题库建设（已下线），习题重载
            case 311: setrandunitsave(); break;     //随机设置，单元更新
            case 321: setfreeunitsave(); break;     //离线题库设置，单元更新
            case 404: funexamdelone(); break;     //del exam
            default:
                break;
        }
        $("#myModal").modal("hide");
    })

    //提示信息
    function proruntip(msg) {
        $("#prorunmsg").stop(true).html(msg).show().delay(5000).fadeOut(1000);
    }

    //选项乱序,习题加载时调用
    function randsel() {
        var $arrsel = [[1, Math.random()], [2, Math.random()], [3, Math.random()], [4, Math.random()]];
        $arrsel.sort(function (x, y) { return x[1] - y[1] });
        var result = "";
        return result.concat($arrsel[0][0], $arrsel[1][0], $arrsel[2][0], $arrsel[3][0]);
    }

    //CheckBrowser();
    function CheckBrowser() {
        ua = navigator.userAgent;
        ua = ua.toLocaleLowerCase();
        if (ua.match(/msie/) != null || ua.match(/trident/) != null) {
            browserType = "IE";
            //检测ie版本，11.0
            //browserVersion = ua.match(/msie ([\d.]+)/) != null ? ua.match(/msie ([\d.]+)/)[1] : ua.match(/rv:([\d.]+)/)[1];
        } else if (ua.match(/firefox/) != null) {
            browserType = "Firefox";
        } else if (ua.match(/edg/) != null) {
            browserType = "Edge";
        } else if (ua.match(/opera/) != null) {
            browserType = "Opera";
        } else if (ua.match(/chrome/) != null) {
            browserType = "Chrome";
        } else if (ua.match(/safari/) != null) {
            browserType = "Safari";
        }
        //var arr = new Array(browserType, browserVersion); //return arr[0]; //return browserType;
        if (browserType == "IE") {
            var msg = [
                '<div class="browser-tips" style="margin:20vh auto;text-align: center;">',
                '<p style="font-size: 20px;color:#000;line-height: 32px;">当前使用IE浏览器</p>',
                '<p style="font-size: 20px;color:#000;line-height: 32px;">程序部分功能不支持IE浏览器！</p>',
                '<p style="font-size: 20px;color:#000;line-height: 32px;">请更换浏览器</p>',
                '<p style="font-size: 20px;color:#000;line-height: 32px;">建议浏览器：谷歌Chrome/火狐Firefox/微软Edge(新)</p>',
                '</div>'].join('');
            $("body").html(msg);
        }
    }

    //习题倒计时 var clockid = -1;自主复习
    function timeclock(x) {
        if (x >= 0) {
            m = parseInt(x / 60);
            s = x % 60;
            //mstr = m < 10 ? ("0" + m) : m;
            //sstr = s < 10 ? ("0" + s) : s;
            // vartime = (m < 10 ? ("0" + m) : m) + ":" + (s < 10 ? ("0" + s) : s);
            $("#qutime").html((m < 10 ? ("0" + m) : m) + ":" + (s < 10 ? ("0" + s) : s)); //x--;
            clockid = setTimeout(function () { timeclock(x - 1) }, 1000);// setTimeout(timeclock, 1000);
        }
        else {
            $("#testlist").prepend("<div class='alert-danger' style='text-align:center;'>练习时间结束，系统自动提交批改！</div>");
            $("#qusumit").attr("disabled", true);
            //alert("时间结束，系统自动提交批改！"); //批改代码中改调用模态窗口
            submittest(); //自动提交批改
        }
    }

    //===All End;==========================================================================
})

