<%@ Page Language="C#" AutoEventWireup="true" CodeFile="markdown.aspx.cs" Inherits="student_markdown" ResponseEncoding="utf-8" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html>
<head runat="server">
        <meta charset="utf-8" />
        <title>Markdown写作</title>
        <link rel="stylesheet" href="../markdown/css/editormd.css" />
        <link rel="shortcut icon" href="../markdown/favicon.ico" type="image/x-icon" />
		<link rel="stylesheet" href="../deepseek/all.min.css">
		<style type="text/css">
			.markdown-toolbar {
				display: flex;
				flex-wrap: wrap;
				align-items: center;
				gap: 12px;
				padding-bottom: 8px;
			}

			.markdown-toolbar__brand {
				display: flex;
				align-items: center;
				gap: 12px;
				min-width: 0;
				flex: 1 1 320px;
			}

			.markdown-toolbar__brand img {
				width: 32px;
				height: 32px;
				flex-shrink: 0;
			}

			.markdown-toolbar__actions {
				display: flex;
				flex-wrap: wrap;
				justify-content: flex-end;
				gap: 10px;
			}

			.markdown-toolbar__btn {
				display: inline-flex;
				align-items: center;
				justify-content: center;
				gap: 8px;
				min-width: 110px;
				height: 40px;
				padding: 0 16px;
				border: 0;
				border-radius: 12px;
				background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%);
				color: #ffffff;
				font-size: 14px;
				font-weight: 700;
				white-space: nowrap;
				box-shadow: 0 14px 28px -18px rgba(37, 99, 235, 0.82);
				cursor: pointer;
				transition: transform .2s ease, box-shadow .2s ease, filter .2s ease;
			}

			.markdown-toolbar__btn:hover {
				transform: translateY(-1px);
				box-shadow: 0 18px 30px -18px rgba(37, 99, 235, 0.9);
				filter: brightness(1.03);
			}

			.markdown-toolbar__btn--neutral {
				background: linear-gradient(135deg, #475569 0%, #334155 100%);
				box-shadow: 0 14px 28px -18px rgba(51, 65, 85, 0.72);
			}

			#mdTitle {
				min-width: 0;
				flex: 1 1 auto;
				font-size: 1.3rem;
				font-weight: 700;
				line-height: 1.4;
				padding: 4px 8px;
				border-radius: 10px;
			}

			#mdTitle:focus {
				outline: none;
				background: #eff6ff;
			}

			.md-collab-bar {
				display: flex;
				flex-wrap: wrap;
				align-items: center;
				justify-content: space-between;
				gap: 10px;
				padding: 8px 14px;
				margin-bottom: 10px;
				border: 1px solid #e2e8f0;
				border-radius: 12px;
				background: #f8fafc;
			}

			.md-collab-bar.is-readonly {
				background: #faf5ff;
				border-color: #ddd6fe;
			}

			.md-collab-status {
				display: inline-flex;
				align-items: center;
				gap: 7px;
				padding: 4px 12px;
				border-radius: 999px;
				font-size: 13px;
				font-weight: 700;
				line-height: 1.6;
			}

			.md-collab-status::before {
				content: '';
				width: 8px;
				height: 8px;
				border-radius: 50%;
				background: currentColor;
				flex-shrink: 0;
			}

			.md-collab-status--info { color: #475569; background: #e2e8f0; }
			.md-collab-status--success { color: #047857; background: #d1fae5; }
			.md-collab-status--warning { color: #b45309; background: #fef3c7; }
			.md-collab-status--danger { color: #b91c1c; background: #fee2e2; }
			.md-collab-status--readonly { color: #6d28d9; background: #ede9fe; }

			.md-collab-peers {
				display: flex;
				flex-wrap: wrap;
				align-items: center;
				gap: 8px;
				font-size: 13px;
				color: #475569;
			}

			.md-collab-peers__label {
				font-weight: 700;
				color: #64748b;
			}

			.md-collab-peer {
				display: inline-flex;
				align-items: center;
				gap: 5px;
				padding: 2px 9px;
				border: 1px solid #e2e8f0;
				border-radius: 999px;
				background: #ffffff;
				color: #334155;
			}

			.md-collab-peer.is-self {
				border-color: #93c5fd;
				background: #eff6ff;
				color: #1d4ed8;
			}

			.md-collab-peer--empty {
				color: #94a3b8;
				background: transparent;
				border-style: dashed;
			}

			.md-collab-peer__dot {
				width: 8px;
				height: 8px;
				border-radius: 50%;
				display: inline-block;
				flex-shrink: 0;
			}

			.md-collab-cursor {
				position: relative;
				display: inline-block;
				width: 0;
				height: 1.15em;
				margin-left: -1px;
				border-left: 2px solid #2563eb;
				vertical-align: text-bottom;
			}

			.md-collab-cursor__label {
				position: absolute;
				left: -2px;
				top: -1.35em;
				padding: 1px 6px;
				border-radius: 6px 6px 6px 0;
				color: #ffffff;
				font-size: 11px;
				font-weight: 700;
				line-height: 1.45;
				white-space: nowrap;
				pointer-events: none;
				user-select: none;
				z-index: 60;
				box-shadow: 0 2px 6px rgba(15, 23, 42, 0.18);
			}

			.md-collab-cursor--top .md-collab-cursor__label {
				top: 1.15em;
				border-radius: 0 6px 6px 6px;
			}

			.md-preview-editable {
				cursor: text;
				min-height: 100%;
				outline: none;
				transition: box-shadow .15s ease;
			}

			.md-preview-editable:focus,
			.md-preview-editable.is-editing {
				box-shadow: inset 0 0 0 2px rgba(37, 99, 235, 0.22);
			}

			.md-preview-editable:empty::before {
				content: '可直接在预览区编辑内容';
				color: #94a3b8;
				pointer-events: none;
			}

			/* 修正 editormd 默认 table{display:block} 导致预览表格列宽被挤压、空白处无法点击单元格的问题 */
			.editormd-preview-container table,
			.editormd-html-preview table {
				display: table;
				width: 100%;
				max-width: 100%;
				overflow: visible;
				table-layout: auto;
				word-break: normal;
			}

			.editormd-preview-container table th,
			.editormd-preview-container table td,
			.editormd-html-preview table th,
			.editormd-html-preview table td {
				min-width: 3em;
				vertical-align: top;
			}

			.editormd-preview-container table th:empty::after,
			.editormd-preview-container table td:empty::after,
			.editormd-html-preview table th:empty::after,
			.editormd-html-preview table td:empty::after {
				content: '\00a0';
			}

			.editormd-preview-container p.md-table-tail {
				margin: 0;
				min-height: 1.5em;
			}

			.md-tpl-lock-toast {
				position: fixed;
				left: 50%;
				bottom: 28px;
				transform: translateX(-50%);
				background: rgba(30, 41, 59, 0.92);
				color: #fff;
				padding: 9px 16px;
				border-radius: 8px;
				font-size: 13px;
				line-height: 1.5;
				z-index: 9999;
				pointer-events: none;
				opacity: 0;
				transition: opacity 0.2s;
			}
			.md-tpl-lock-toast.is-show { opacity: 1; }
			.md-tpl-lock-tip {
				display: none;
				align-items: center;
				gap: 6px;
				padding: 4px 10px;
				border-radius: 6px;
				background: #fef3c7;
				color: #92400e;
				font-size: 12px;
				white-space: nowrap;
			}

			@media (max-width: 768px) {
				.markdown-toolbar__actions {
					width: 100%;
					justify-content: stretch;
				}

				.markdown-toolbar__btn {
					flex: 1 1 120px;
					min-width: 0;
				}
			}
		</style>
    
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
</head>
    <body>
        <div id="layout">
	            <div class="markdown-toolbar">
				<div class="markdown-toolbar__brand">
					<img src="../markdown/favicon.png" alt="Markdown" />
					<div id="mdTitle" contenteditable="true"><%=Mytitle%></div>
				</div>
				<div class="markdown-toolbar__actions">
					<span id="mdTplLockTip" class="md-tpl-lock-tip"><i class="fa fa-lock" aria-hidden="true"></i>范例已锁定：只能补充纯文本内容</span>
					<button type="button" id="btnImportTpl" onclick="importTemplate()" title="导入老师提供的范例（半成品）" class="markdown-toolbar__btn markdown-toolbar__btn--neutral" style="display:none;"><i class="fa fa-file-text-o" aria-hidden="true"></i><span>导入范例</span></button>
					<button type="button" onclick="showMission()" title="查看学案" class="markdown-toolbar__btn"><i class="fa fa-book" aria-hidden="true"></i><span>查看学案</span></button>
					<button type="button" onclick="savemd()" title="保存作品" class="markdown-toolbar__btn"><i class="fa fa-save" aria-hidden="true"></i><span>保存作品</span></button>
					<button type="button" onclick="returnurl()" title="返回学案" class="markdown-toolbar__btn markdown-toolbar__btn--neutral"><i class="fa fa-reply" aria-hidden="true"></i><span>返回学案</span></button>
				</div>
            </div>
            <div id="mdCollabBar" class="md-collab-bar" style="display:none;">
                <span id="mdCollabStatus" class="md-collab-status md-collab-status--info">正在连接协作…</span>
                <span id="mdCollabPeers" class="md-collab-peers"></span>
            </div>
            <textarea id="mdTplSource" style="display:none;" readonly="readonly"><%=System.Web.HttpUtility.HtmlEncode(TplContent) %></textarea>
			<div >
				<div id="editormd" >
					<textarea style="display:none;"><%=codefile %></textarea>
				</div>
			</div>
        </div>
        <!-- 学案浮动窗口 -->
        <div id="missionFloat" style="display:none; position:fixed; width:680px; max-width:90vw; max-height:80vh; background:#fff; border-radius:14px; box-shadow:0 20px 60px rgba(0,0,0,0.3); z-index:2001; overflow:hidden;">
            <div id="missionFloatHeader" style="cursor:move; user-select:none; display:flex; align-items:center; justify-content:space-between; padding:14px 20px; background:linear-gradient(135deg,#1e3a5f 0%,#1d4ed8 100%); color:#fff;">
                <span style="font-size:15px; font-weight:700;"><%=Mtitle %></span>
                <button onclick="closeMission()" style="width:32px; height:32px; border:none !important; border-radius:8px; background:rgba(255,255,255,0.15); color:#fff; font-size:18px; font-weight:700; cursor:pointer; display:flex; align-items:center; justify-content:center; transition:background 0.2s;" onmouseover="this.style.background='rgba(255,255,255,0.28)'" onmouseout="this.style.background='rgba(255,255,255,0.15)'">&times;</button>
            </div>
            <div id="missionFloatBody" style="padding:20px; overflow-y:auto; max-height:calc(80vh - 60px); line-height:1.8; color:#1e293b;">
                <%=Mcontents %><br />
            </div>
        </div>

        <script src="../js/jquery.min.js"></script>
        <script src="../code/html2canvas.min.js" type="text/javascript"></script>
        <script src="../markdown/editormd.js"></script>
        <script src="../js/md-ot.js"></script>
        <script src="../js/md-collab.js"></script>
        <script src="../js/md-preview-edit.js"></script>
<script type="text/javascript">
    window.__mdCollabConfig = {
        mode: '<%=CollabMode %>',
        lid: '<%=JsEsc(CollabLid) %>',
        snum: '<%=JsEsc(CollabSnum) %>',
        sname: '<%=JsEsc(CollabSname) %>',
        endpoint: 'markdowncollab.ashx',
        previewOnly: '<%=PreviewOnly %>',
        templateLock: '<%=TemplateLocked %>'
    };
    var mdEditor;

    $(function () {
        mdEditor = editormd("editormd", {
            height: 640,
            syncScrolling: "single",
            path: "../markdown/lib/",
            toolbarIcons: "me",
            table: true,
            atLink: <%= TemplateLocked == "1" ? "false" : "true" %>,
            emailLink: <%= TemplateLocked == "1" ? "false" : "true" %>,
			imageUpload: true, // 开启图片上传功能
			imageFormats: ["jpg", "jpeg", "gif", "png", "bmp", "webp"], // 允许上传的图片格式
			imageUploadURL: "uploadmd.ashx", // 图片上传接口的 URL
			onload: function () {
				console.log('编辑器准备就绪.');
				if (window.MdPreviewEdit) {
					var tplLocked = !!(window.__mdCollabConfig && window.__mdCollabConfig.templateLock === '1');
					MdPreviewEdit.init(mdEditor, {
						mode: window.__mdCollabConfig ? window.__mdCollabConfig.mode : 'personal',
						templateLock: tplLocked,
						onTemplateBlocked: function () { showTemplateLockHint(); }
					});
				}
				if (window.MdCollab && window.__mdCollabConfig) {
					MdCollab.init(mdEditor, window.__mdCollabConfig);
				}
				patchMarkedEmptyTableCells();
				pinToolbarInPreviewMode();
				if (window.__mdCollabConfig && (window.__mdCollabConfig.previewOnly === '1' || window.__mdCollabConfig.templateLock === '1')) {
					enterPreviewOnlyMode();
				}
				syncTemplateUi();
			}
        });
    });

    // 修正 marked 0.x 解析表格最后一行末尾空单元格时丢列的问题
    function patchMarkedEmptyTableCells() {
        var marked = window.editormd && editormd.$marked;
        if (!marked || !marked.Lexer || typeof marked.Lexer.lex !== 'function') return;
        if (marked.Lexer.lex.__mdTableCellFix) return;
        var origLex = marked.Lexer.lex;
        var fixedLex = function (src, opt) {
            var tokens = origLex.call(this, src, opt);
            if (tokens && tokens.length) {
                for (var i = 0; i < tokens.length; i++) {
                    var t = tokens[i];
                    if (!t || t.type !== 'table' || !t.header || !t.cells) continue;
                    var cols = t.header.length;
                    for (var r = 0; r < t.cells.length; r++) {
                        if (!t.cells[r]) t.cells[r] = [];
                        while (t.cells[r].length < cols) t.cells[r].push('');
                    }
                }
            }
            return tokens;
        };
        fixedLex.__mdTableCellFix = true;
        marked.Lexer.lex = fixedLex;
    }

    // 进入全预览模式时保留 editormd 工具栏，让预览区也能继续使用按钮工具
    function pinToolbarInPreviewMode() {
        if (!mdEditor || mdEditor.__pinToolbarPreview) return;
        mdEditor.__pinToolbarPreview = true;
        var previewOnly = !!(window.__mdCollabConfig && (window.__mdCollabConfig.previewOnly === '1' || window.__mdCollabConfig.templateLock === '1'));
        var origPreviewing = mdEditor.previewing;
        var origPreviewed = mdEditor.previewed;
        if (typeof origPreviewing === 'function') {
            mdEditor.previewing = function () {
                if (previewOnly && this.state && this.state.preview) {
                    applyPreviewFullLayout(this);
                    return this;
                }
                var ret = origPreviewing.apply(this, arguments);
                if (this.state && this.state.preview) applyPreviewFullLayout(this);
                return ret;
            };
        }
        if (previewOnly) {
            if (typeof origPreviewed === 'function') {
                mdEditor.previewed = function () {
                    if (this.state && this.state.preview) applyPreviewFullLayout(this);
                    return this;
                };
            }
            mdEditor.watch = function () { return this; };
            mdEditor.unwatch = function () { return this; };
        }
    }

    function applyPreviewFullLayout(editor) {
        var tb = editor.toolbar;
        if (!tb) return;
        tb.show();
        var icon = tb.find(".fa[name=preview]");
        if (icon.length) icon.addClass("active");
        var th = tb.height ? tb.height() : 35;
        if (editor.preview) {
            editor.preview.show().css({
                width: editor.editor.width(),
                top: th + 1,
                height: (editor.settings && editor.settings.autoHeight && !editor.state.fullscreen) ? "auto" : (editor.editor.height() - th)
            });
        }
    }

    // 固定全预览模式：仅预览模式或范例锁定模式下，学生都不能切回源码区
    function enterPreviewOnlyMode() {
        if (!mdEditor || !mdEditor.previewing) return;
        if (!mdEditor.state || !mdEditor.state.preview) {
            mdEditor.previewing();
        }
        var closeBtn = mdEditor.editor.find(".editormd-preview-close-btn");
        if (closeBtn && closeBtn.length) {
            try { closeBtn.hide().unbind("click touchend"); } catch (e) { closeBtn.hide(); }
        }
        var tplLocked = !!(window.__mdCollabConfig && window.__mdCollabConfig.templateLock === '1');
        var tb = mdEditor.toolbar;
        if (tb) {
            if (tplLocked) {
                // 范例锁定：只保留撤销/重做，避免通过工具栏新增 Markdown 语法
                tb.find("li").each(function () {
                    var li = $(this);
                    var icons = li.find("i.fa[name]");
                    if (!icons.length) { li.hide(); return; }
                    var nm = icons.first().attr("name");
                    if (nm !== "undo" && nm !== "redo") li.hide();
                });
            } else {
                tb.find(".fa[name=watch]").closest("li").hide();
                var previewIcon = tb.find(".fa[name=preview]");
                if (previewIcon.length) previewIcon.closest("a").attr("title", "当前为仅预览模式");
            }
        }
        if (tplLocked) {
            var tip = document.getElementById('mdTplLockTip');
            if (tip) tip.style.display = 'inline-flex';
        }
    }

    var mdTplHintTimer = null;
    function showTemplateLockHint() {
        var el = document.getElementById('mdTplLockToast');
        if (!el) {
            el = document.createElement('div');
            el.id = 'mdTplLockToast';
            el.className = 'md-tpl-lock-toast';
            el.textContent = '范例已锁定：只能补充纯文本内容，不能修改范例或新增 Markdown 语法';
            document.body.appendChild(el);
        }
        el.classList.add('is-show');
        if (mdTplHintTimer) clearTimeout(mdTplHintTimer);
        mdTplHintTimer = setTimeout(function () {
            el.classList.remove('is-show');
            mdTplHintTimer = null;
        }, 1800);
    }

    var mdTemplateContent = '';
    function syncTemplateUi() {
        var src = document.getElementById('mdTplSource');
        mdTemplateContent = src ? (src.value || '') : '';
        var tplLocked = !!(window.__mdCollabConfig && window.__mdCollabConfig.templateLock === '1');
        var btn = document.getElementById('btnImportTpl');
        if (btn) {
            // 个人写作时提供「导入范例」；小组协作已在共享文档为空时自动以范例作为初始内容
            var personal = !window.__mdCollabConfig || window.__mdCollabConfig.mode === 'personal';
            btn.style.display = (!tplLocked && personal && mdTemplateContent && !/^\s*$/.test(mdTemplateContent)) ? 'inline-flex' : 'none';
        }
    }
    function importTemplate() {
        var tplLocked = !!(window.__mdCollabConfig && window.__mdCollabConfig.templateLock === '1');
        if (tplLocked) {
            showTemplateLockHint();
            return;
        }
        if (!mdTemplateContent) {
            alert('老师还没有提供范例。');
            return;
        }
        if (window.MdPreviewEdit && MdPreviewEdit.flush) MdPreviewEdit.flush();
        var current = mdEditor ? mdEditor.getMarkdown() : '';
        if (current && current.replace(/\s+/g, '') && !confirm('确定导入老师提供的范例（半成品）吗？当前编辑区内容将被替换，如有需要请先保存已有作品。')) {
            return;
        }
        mdEditor.setMarkdown(mdTemplateContent);
        if (window.__mdCollabConfig && (window.__mdCollabConfig.previewOnly === '1' || tplLocked)) {
            var pc = document.querySelector('.editormd-preview-container');
            if (pc && pc.focus) pc.focus();
        } else if (mdEditor.cm && mdEditor.cm.focus) {
            mdEditor.cm.focus();
        }
    }

//---------------------------------------------------------------------------//
	var docurl = document.URL;
    var ipurl = docurl.substring(0, docurl.lastIndexOf("/"));
    var id = "<%=Id %>";
    var missionDrag = null;
    function showMission() {
	var $float = $("#missionFloat");
	if (!$float.data('posSet')) {
		$float.css({ display: 'block', opacity: 0 });
		var ww = $(window).width();
		var wh = $(window).height();
		var fw = $float.outerWidth();
		var fh = $float.outerHeight();
		$float.css({ left: Math.max(0, (ww - fw) / 2) + 'px', top: Math.max(0, (wh - fh) / 2) + 'px' });
		$float.data('posSet', true);
	}
	$float.stop(true).animate({ opacity: 1 }, 200);
    }

    function closeMission() {
	$("#missionFloat").fadeOut(200);
    }

    $(document).on('mousedown', '#missionFloatHeader', function(e) {
	if ($(e.target).is('button')) return;
	e.preventDefault();
	var $float = $("#missionFloat");
	missionDrag = {
		sx: e.clientX,
		sy: e.clientY,
		ox: parseInt($float.css('left')) || 0,
		oy: parseInt($float.css('top')) || 0
	};
    });

    $(document).on('mousemove', function(e) {
	if (!missionDrag) return;
	var $float = $("#missionFloat");
	var nl = missionDrag.ox + e.clientX - missionDrag.sx;
	var nt = missionDrag.oy + e.clientY - missionDrag.sy;
	var ww = $(window).width();
	var wh = $(window).height();
	var fw = $float.outerWidth();
	var fh = $float.outerHeight();
	nl = Math.max(0, Math.min(nl, ww - fw));
	nt = Math.max(0, Math.min(nt, wh - fh));
	$float.css({ left: nl + 'px', top: nt + 'px' });
    });

    $(document).on('mouseup', function() {
	missionDrag = null;
    });

    function returnurl() {
        if (confirm('是否离开当前活动页面？请先保存作品。') == true) {
            window.location.href = "<%=Fpage %>"
        }
    }

    function savemd() { 
        if (window.MdPreviewEdit && MdPreviewEdit.flush) MdPreviewEdit.flush();
        if (window.MdCollab && MdCollab.isCollabMode()) {
            MdCollab.save();
            return;
        }
	    var preview = document.getElementById("md-preview");
	    var mdTitle = document.getElementById("mdTitle");
        // 获取 Markdown 内容       
        var htmlcode =mdEditor.getMarkdown(); // 使用缩略图预览 mdTitle
        // 获取 HTML 内容
        //var htmlContent = mdEditor.getHTML();
        if (htmlcode) {
            html2canvas(preview).then(pic => {					
        	    var urls = '../student/uploadtopic.ashx?id=' + id;
			    var title = mdTitle.innerText;
			    var Cover = blob(pic.toDataURL("image/jpg",0.5)); 
			    var Content = htmlcode;
			    var Extension = "markdown";
			    var formData = new FormData();
			    formData.append('title', title);
			    formData.append('cover', Cover);
			    formData.append('content', Content);
			    formData.append('ext', Extension);

        	    $.ajax({
        	        url: urls,
        	        type: 'POST',
        	        cache: false,
        	        data: formData,
        	        processData: false,
        	        contentType: false
        	    }).done(function (res) {
        	        alert("保存成功！");
        	    }).fail(function (res) {
        	        console.log(res)
        	    }); 	
            
            });		
        }
        else{
            alert("请先写作，才可以保存！");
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

</script>
    </body>
</html>
