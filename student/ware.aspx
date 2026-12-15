<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master" StylesheetTheme="Student"
    AutoEventWireup="true" CodeFile="ware.aspx.cs" Inherits="Student_ware" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGaugePanel" TagName="GaugePanel" Src="~/student/controls/GaugePanel.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cpcm" runat="Server">
<style>
    /* 课件预览区全屏：标题栏与按钮条保持在上方，iframe 撑满剩余高度 */
    #previewArea:fullscreen {
        display: flex;
        flex-direction: column;
        background: #ffffff;
        border-radius: 0;
    }

    #previewArea:fullscreen #wareframe {
        flex: 1 1 auto;
        min-height: 0 !important;
        border-radius: 0 !important;
    }

    #previewArea:-webkit-full-screen {
        display: flex;
        flex-direction: column;
        background: #ffffff;
        border-radius: 0;
    }

    #previewArea:-webkit-full-screen #wareframe {
        flex: 1 1 auto;
        min-height: 0 !important;
        border-radius: 0 !important;
    }
</style>
<div class="grid grid-cols-1 lg:grid-cols-5 gap-6 lg:gap-8 w-full max-w-full">
    <!-- Main Content (Iframe Preview) -->
    <div class="lg:col-span-4">
        <div id="previewArea" class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
            <div class="course-node-head px-6 py-5 sm:px-8 sm:py-6 border-b border-slate-100">
                <div class="flex items-center gap-3">
                    <div class="w-9 h-9 rounded-xl bg-gradient-to-tr from-blue-500 to-indigo-500 flex items-center justify-center text-white flex-shrink-0">
                        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.75 17L9 20l-1-1-1 1 .75-3M15 6.75H9m6 3H9m8 8H7a2 2 0 01-2-2V6a2 2 0 012-2h10l5 5v6.75a2 2 0 01-2 2h-3"></path></svg>
                    </div>
                    <div class="min-w-0">
                        <div class="text-sm text-slate-500 font-medium">课件任务</div>
                        <asp:Label ID="LabelMtitle" runat="server" CssClass="course-node-title block text-xl sm:text-2xl font-extrabold text-slate-800 tracking-tight"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="flex items-center justify-center border-b border-slate-100 py-2">
                <button id="btnFullscreen" type="button" onclick="toggleWareFullscreen();"
                    class="inline-flex items-center gap-1.5 px-3 py-1.5 text-sm font-semibold text-slate-600 bg-slate-50 border border-slate-200 rounded-lg hover:bg-slate-100 hover:text-slate-800 transition duration-300">
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 8V4m0 0h4M4 4l5 5m11-1V4m0 0h-4m4 0l-5 5M4 16v4m0 0h4m-4 0l5-5m11 5l-5-5m5 5v-4m0 4h-4"></path></svg>
                    <span id="textFullscreen">全屏</span>
                </button>
            </div>
            <iframe id="wareframe" src="<%=WareUrl %>" style="width:100%;min-height:80vh; border: none; border-radius: 1rem;"></iframe>
        </div>
    </div>

    <!-- Right Sidebar -->
    <div class="lg:col-span-1 flex flex-col gap-6">
        <div class="bg-slate-50/80 rounded-2xl border border-slate-200/60 p-5 shadow-sm sticky top-24 flex flex-col items-center gap-4">
            <asp:Image ID="Thumbnail" runat="server" CssClass="max-w-full rounded-xl shadow-sm border border-slate-200" />

            <% if (IsCollectMode) { %>
                <div class="text-sm font-semibold <%= HasSubmitted ? "text-emerald-600" : "text-amber-600" %> text-center leading-6"><%= CollectTip %></div>
                <a href="<%= CollectPageUrl %>" target="_blank" class="block w-full py-2.5 text-center bg-white border border-slate-300 text-slate-700 font-bold rounded-xl hover:bg-slate-50 transition duration-300 shadow-sm">打开收集页</a>
            <% } else { %>
                <input id="Btnform" type="button" value="保存" onclick="SaveIframe();"
                    class="w-full py-2.5 bg-gradient-to-r from-blue-500 to-indigo-600 text-white font-bold rounded-xl hover:from-blue-600 hover:to-indigo-700 transition duration-300 shadow-md border-0 cursor-pointer" />
            <% } %>

            <div id="msg" class="text-red-500 font-bold text-sm min-h-[1.5rem]"></div>
        </div>

        <!-- 环节自评：保存作品后（MenuWorks 有记录）才出现 -->
        <ucGaugePanel:GaugePanel ID="ctlGauge" runat="server" />
    </div>
</div>

<script src="../code/html2canvas.min.js" type="text/javascript"></script>
<script type="text/javascript">
	var id = "<%=Id %>";
	var wareframe = document.getElementById("wareframe");
	var msg = document.getElementById("msg");
    var quiztitle="";
    var quizvalue=0;

    function setIframeHeight(iframe) {
        if (iframe) {
            var iframeWin = iframe.contentWindow || iframe.contentDocument.parentWindow;
            if (iframeWin.document.body) {
                iframe.height = iframeWin.document.documentElement.scrollHeight || iframeWin.document.body.scrollHeight;
            }
        }
    };
 
    window.addEventListener('load', function () {
        setIframeHeight(document.getElementById('wareframe'));
    });

    function SaveIframe() { 
        var htmlcode ="";// 使用缩略图预览
        var iframeContent = wareframe.contentDocument || wareframe.contentWindow.document;
		html2canvas(iframeContent.body, {
                        allowTaint: false,
                        useCORS: true,
                        scale: 1,
                        logging: false
                    }).then(pic => {					
			var urls = '../student/uploadtopic.ashx?id=' + id;
			var title = "";
			var Cover = blob(pic.toDataURL("image/jpg",0.5)); 
			var Content = htmlcode;
			var Extension = "ware";
			var formData = new FormData();
			formData.append('title', title);
			formData.append('cover', Cover);
			formData.append('content', Content);
			formData.append('ext', Extension);
			formData.append('score', quizvalue);

			$.ajax({
				url: urls,
				type: 'POST',
				cache: false,
				data: formData,
				processData: false,
				contentType: false
			}).done(function (res) {
                if (window.LearnStatus && typeof window.LearnStatus.submitted === "function") {
                    window.LearnStatus.submitted();
                }
                var message = "保存成功！  "+quiztitle+" ："+quizvalue;
				alert(message);
                location.reload();

			}).fail(function (res) {
				console.log(res)
			}); 	
		
		});	
    }
                
    function returnurl() {
        if (confirm('是否要离开此页面？') == true) {
            window.location.href = courseurl;
        }
    }
	function blob(dataURI) {
        var mimeString = dataURI.split(',')[0].split(':')[1].split(';')[0];
        var byteString = atob(dataURI.split(',')[1]);
        var arrayBuffer = new ArrayBuffer(byteString.length);
        var intArray = new Uint8Array(arrayBuffer);

        for (var i = 0; i < byteString.length; i++) {
            intArray[i] = byteString.charCodeAt(i);
        }
        return new Blob([intArray], { type: mimeString });
    }

    //从iframe中的页面向父页面传递数据
    window.addEventListener("message", receiveMessage, false);
    function receiveMessage(event) {
        var data = JSON.parse(event.data);
        // 只处理课件上报的答题消息，避免收集页等其他消息把答题数据覆盖成 undefined
        if (data && (typeof data.name !== "undefined" || typeof data.value !== "undefined")) {
            quiztitle = data.name;
            quizvalue = data.value;
            //console.log("接收到的数据：", data);
        }
    }

    // 数据收集模式：学生在内嵌收集页提交成功后，本页自动刷新一次，
    // 使「已提交 / 完成课堂活动任务」状态即时更新（提交信号由 js/qf-client.js 发出）
    var qfSubmittedReloaded = false;
    window.addEventListener("message", function (event) {
        if (!<%= IsCollectMode ? "true" : "false" %>) { return; }
        var data = event.data;
        if (typeof data !== "string" || data.indexOf("qfSubmitted") < 0) { return; }
        var payload;
        try { payload = JSON.parse(data); } catch (e) { return; }
        if (!payload || payload.qfSubmitted !== true || qfSubmittedReloaded) { return; }
        qfSubmittedReloaded = true;
        location.reload();
    }, false);

    // 课件预览区全屏切换
    function toggleWareFullscreen() {
        var stage = document.getElementById("previewArea");
        if (!stage) { return; }

        var fullscreenEl = document.fullscreenElement || document.webkitFullscreenElement || document.msFullscreenElement;
        if (fullscreenEl) {
            var exit = document.exitFullscreen || document.webkitExitFullscreen || document.msExitFullscreen;
            if (exit) { exit.call(document); }
            return;
        }

        var request = stage.requestFullscreen || stage.webkitRequestFullscreen || stage.msRequestFullscreen;
        if (request) {
            request.call(stage);
        } else {
            alert("当前浏览器不支持全屏显示。");
        }
    }

    function updateFullscreenButton() {
        var fullscreenEl = document.fullscreenElement || document.webkitFullscreenElement || document.msFullscreenElement;
        var text = document.getElementById("textFullscreen");
        if (text) { text.textContent = fullscreenEl ? "退出全屏" : "全屏"; }
    }

    document.addEventListener("fullscreenchange", updateFullscreenButton);
    document.addEventListener("webkitfullscreenchange", updateFullscreenButton);
    document.addEventListener("MSFullscreenChange", updateFullscreenButton);

    //积分：网页课件有效学习检测（停留时长 + 鼠标/键盘操作），达标后上报一次
    (function () {
        var lid = "<%=LidVal %>";
        var token = "<%=PageToken %>";
        if (!lid || lid === "0" || !token) { return; }
        var needSeconds = <%=WareNeedSeconds %>;
        var needOps = <%=WareNeedOps %>;
        var active = 0, ops = 0, done = false, lastActive = 0;

        function markOp() { ops++; lastActive = Date.now(); }
        var events = ["mousemove", "mousedown", "keydown", "scroll", "wheel", "touchstart"];
        function bind(doc) {
            if (!doc) { return; }
            for (var i = 0; i < events.length; i++) { doc.addEventListener(events[i], markOp, true); }
        }
        bind(document);
        try {
            var frame = document.getElementById("wareframe");
            bind(frame.contentDocument);
            frame.addEventListener("load", function () {
                try { bind(frame.contentDocument); } catch (e) { }
            });
        } catch (e) { }

        setInterval(function () {
            if (done || document.hidden) { return; }
            if (Date.now() - lastActive < 60000) { active++; }
            if (active >= needSeconds && ops >= needOps) {
                done = true;
                var xhr = new XMLHttpRequest();
                xhr.open("POST", "learnstatus.ashx?action=ware", true);
                xhr.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
                xhr.send("lid=" + encodeURIComponent(lid) + "&token=" + encodeURIComponent(token)
                    + "&sec=" + active + "&ops=" + ops);
            }
        }, 1000);
    })();

</script>
</asp:Content>
