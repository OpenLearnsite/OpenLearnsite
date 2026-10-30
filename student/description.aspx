<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master" AutoEventWireup="true" StylesheetTheme="Student"  CodeFile="description.aspx.cs" Inherits="Student_description" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cpcm" Runat="Server">
<script src="../markdown/lib/marked.min.js"></script>
<link href="../css/theme/teacher/content-show-markdown.css" rel="stylesheet" />
<style>
    #Mcontent.mission-show-content img,
    #Mcontent img {
        max-width: 100% !important;
        height: auto !important;
        border-radius: 0.75rem;
    }
</style>
<div class="w-full mx-auto space-y-6" style="max-width:none;">
    <!-- Title Card -->
    <div class="bg-white rounded-2xl shadow-sm border border-slate-200 p-6 sm:p-10">
        <div class="course-node-head text-center border-b border-slate-100" style="padding:24px 24px 28px;margin:-24px -24px 0;">
            <asp:Label ID="LabelMtitle" runat="server" CssClass="course-node-title text-2xl sm:text-3xl font-extrabold text-slate-800 tracking-tight"></asp:Label>
        </div>
        
        <link href="../kindeditor/plugins/syntaxhighlighter/styles/shCore.css" rel="stylesheet" type="text/css" />
        <link href="../kindeditor/plugins/syntaxhighlighter/styles/shThemeRDark.css" rel="stylesheet" type="text/css" />
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shCore.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushCss.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushJScript.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushVb.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushCSharp.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushCpp.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushPython.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushPhp.js" type="text/javascript"></script>
        <script src="../kindeditor/plugins/syntaxhighlighter/scripts/shBrushXml.js" type="text/javascript"></script>
        <script type="text/javascript">SyntaxHighlighter.all();</script>
        
        <!-- Content Area -->
        <div id="Mcontent" class="mt-8 text-slate-700 leading-loose text-lg mission-show-content" style="word-wrap:break-word; word-break:break-word;" runat="server">	
        </div>
        <style>#Mcontent img { max-width: 100% !important; height: auto !important; border-radius: 0.75rem; }</style>
        
        <!-- Star Rating Section -->
        <div class="mt-8 pt-6 border-t border-slate-100">
            <div class="flex flex-col items-center gap-4">
                <div class="rating-text">
                    <span class="text-sm font-semibold text-slate-500 mr-2">学习评价</span>
                    <span class="star" data-value="1">★</span>
                    <span class="star" data-value="2">★</span>
                    <span class="star" data-value="3">★</span>
                    <span class="star" data-value="4">★</span>
                    <span class="star" data-value="5">★</span>
                </div>
                
                <div id="readCountdown" class="text-sm font-semibold text-slate-500"></div>
                <asp:Button ID="Btnread" runat="server" onclick="Btnread_Click" Text="确定" 
                    ToolTip="选择后评价" Enabled="False"
                    CssClass="px-8 py-2.5 bg-gradient-to-r from-blue-500 to-indigo-600 text-white font-bold rounded-xl hover:from-blue-600 hover:to-indigo-700 transition duration-300 shadow-md border-0 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed" />
                
                <input id="TextBoxStar" name="TextBoxStar" type="hidden" value="0"/>
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">
    const stars = document.querySelectorAll('.star');
    var currentRating = 0;
    const mystar ="<%= mystar %>";

    stars.forEach(star => {
        star.addEventListener('click', setRating);
        star.addEventListener('mouseover', addHover);
        star.addEventListener('mouseout', removeHover);
    });
    
    
    function initRating() {
        if(mystar>0){
            stars.forEach(star => {
                const starValue = parseInt(star.dataset.value);
                star.classList.toggle('active', starValue <= mystar);       
            });    
        }
    }
    initRating();

    function setRating(e) {
        const value = parseInt(e.target.dataset.value);
        currentRating =value;
        stars.forEach(star => {
            const starValue = parseInt(star.dataset.value);
            star.classList.toggle('active', starValue <= value);
        });

        document.getElementById("TextBoxStar").value = value;
        setbar();             
    }

    function addHover(e) {
        if(mystar == 0){
            const hoverValue = parseInt(e.target.dataset.value);
            stars.forEach(star => {
                const starValue = parseInt(star.dataset.value);
                star.classList.toggle('active', starValue <= hoverValue);
            });
        }
    }

    function removeHover() {        
        if(mystar == 0){
            stars.forEach(star => {
                const starValue = parseInt(star.dataset.value);
                star.classList.toggle('active', starValue <= currentRating);
            });
        }
    }

    function setbar() {
        var btnid = "<%= Btnread.ClientID %>";
        var btn = document.getElementById(btnid);
        if (btn != null) {
            // v71：倒计时结束且已选星级，才真正允许点击「确定」
            btn.disabled = !(currentRating > 0 && cdDone);
        }
    }

    /* ── v71：确定按钮上方的 30 秒阅读倒计时 ──
       只有倒计时结束（并且已选星级）后「确定」才可点击；
       切换标签页 / 离开本页时暂停，回来从剩余秒数继续（sessionStorage 保留进度）。 */
    var cdTotal = 30;
    var cdRemain = cdTotal;
    var cdDone = false;
    var cdTimer = null;
    var cdLast = null;
    var cdKey = "descCountdown:" + location.pathname + location.search;
    var cdTip = document.getElementById("readCountdown");
    var cdBtn = document.getElementById("<%= Btnread.ClientID %>");

    function cdRender(left) {
        if (!cdTip) { return; }
        if (cdDone) {
            cdTip.textContent = "阅读时间已到，可以提交";
            return;
        }
        if (typeof left !== "number") { left = cdRemain; }
        cdTip.textContent = "请先阅读内容，" + Math.max(1, Math.ceil(left)) + " 秒后可提交";
    }

    function cdSave() {
        try {
            sessionStorage.setItem(cdKey, JSON.stringify({ remain: Math.max(0, cdRemain), done: cdDone }));
        } catch (e) { }
    }

    function cdPause() {
        if (cdTimer) { clearInterval(cdTimer); cdTimer = null; }
        if (cdLast !== null) {
            cdRemain = Math.max(0, cdRemain - (Date.now() - cdLast) / 1000);
            cdLast = null;
        }
        cdRender();
        cdSave();
    }

    function cdTick() {
        var left = cdRemain;
        if (cdLast !== null) { left = cdRemain - (Date.now() - cdLast) / 1000; }
        if (left <= 0) {
            cdDone = true;
            cdRemain = 0;
            if (cdTimer) { clearInterval(cdTimer); cdTimer = null; }
            cdLast = null;
            cdRender();
            cdSave();
            setbar();
            return;
        }
        cdRender(left);
    }

    function cdResume() {
        if (!cdBtn || cdDone || cdTimer || document.hidden) { return; }
        cdLast = Date.now();
        cdTimer = setInterval(cdTick, 200);
        cdTick();
    }

    function cdInit() {
        if (!cdBtn) {
            // 已评价过（确定按钮不渲染）时不需要倒计时
            if (cdTip) { cdTip.style.display = "none"; }
            return;
        }
        try {
            var raw = sessionStorage.getItem(cdKey);
            if (raw) {
                var o = JSON.parse(raw);
                if (o && o.done) {
                    cdDone = true;
                    cdRemain = 0;
                } else if (o && typeof o.remain === "number" && o.remain > 0) {
                    cdRemain = Math.min(cdTotal, o.remain);
                }
            }
        } catch (e) { }
        cdRender();
        setbar();
        cdResume();
    }

    document.addEventListener("visibilitychange", function () {
        if (document.hidden) { cdPause(); } else { cdResume(); }
    });
    window.addEventListener("pagehide", cdPause);
    window.addEventListener("pageshow", function () { cdResume(); });

    cdInit();
</script>
<script type="text/javascript">
    window.__contentShowMarkdown = {
        contentId: '<%= Mcontent.ClientID %>'
    };
</script>
<script type="text/javascript" src="../js/content-show-markdown.js"></script>
</asp:Content>
