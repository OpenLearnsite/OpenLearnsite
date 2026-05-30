var editor;
            var wangEditorObj;
            var vditorObj;
            var currentEditor = 'kindeditor';
                    var lastVditorMarkdown = null;
                    var lastVditorHtml = '';
                    var vditorReady = false;
            var pendingVditorHtml = null;
            var cid= window.__htmleditConfig.myCid;
            var ty="Course";
            var upjs= '../kindeditor/aspnet/upload_json.aspx?cid='+cid+'&ty='+ty;
            var fmjs='../kindeditor/aspnet/file_manager_json.aspx?cid='+cid+'&ty='+ty;

            // 初始化 ace 编辑器
            var aceEditor = ace.edit("left", {
                theme: "ace/theme/chrome",
                mode: "ace/mode/html"
            });
            aceEditor.setShowPrintMargin(false);
            aceEditor.setFontSize(15);
            aceEditor.focus();
            aceEditor.getSession().setUseWorker(false);
            aceEditor.setOptions({
                wrap: true,
                enableBasicAutocompletion: true,
                enableSnippets: true,
                enableLiveAutocompletion: true
            });
            editor = aceEditor;

            // 预览相关变量和函数
            var previewFrame = document.getElementById("preview-frame");
            var htmlpage = document.getElementById("html_page");

            function updatePreview(htmlCode) {
                htmlCode = updateUrlsrc(htmlCode);
                previewFrame.srcdoc = htmlCode;
                previewFrame.onload = function() {
                    try {
                        const frameDoc = previewFrame.contentDocument || previewFrame.contentWindow.document;
                        if (frameDoc.title) {
                            document.title = frameDoc.title;
                        }
                    } catch (e) {
                        // 忽略跨域错误
                    }
                };
            }

            function updateUrlsrc(html) {
                const doc = new DOMParser().parseFromString(html, 'text/html');
                const root = `../website/${window.__htmleditConfig.snum}/`;
                const isExternal = url => url && /^(https?:|\/\/|data:)/i.test(url);
                const hasRoot = url => url && (url.startsWith(root) || url.startsWith(`website/${window.__htmleditConfig.snum}/`));

                const processElementAttr = (el, attr) => {
                    const url = el.getAttribute(attr)?.trim();
                    if (!url || isExternal(url) || hasRoot(url)) return;
                    el.setAttribute(attr, root + (url.startsWith('/') ? url.substring(1) : url));
                };

                const scripts = doc.querySelectorAll('script:not([src])');
                scripts.forEach(script => {
                    const scriptContent = script.textContent;
                    if (!scriptContent) return;
                    let modifiedContent = scriptContent;
                    const patterns = [
                        /(const\s+\w+\s*=\s*\[\s*\{[\s\S]*?src:\s*["'])([^"']+)(["'][\s\S]*?\}\s*\])/gi,
                        /(src:\s*["'])([^"']+)(["'])/gi,
                        /("src":\s*")([^"]+)(")/gi
                    ];
                    patterns.forEach(pattern => {
                        modifiedContent = modifiedContent.replace(pattern, (match, prefix, url, suffix) => {
                            if (!url || isExternal(url) || hasRoot(url)) return match;
                            return prefix + root + (url.startsWith('/') ? url.substring(1) : url) + suffix;
                        });
                    });
                    if (modifiedContent !== scriptContent) script.textContent = modifiedContent;
                });

                [['img', 'src'], ['audio', 'src'], ['video', 'src'], ['source', 'src'], ['link[rel="stylesheet"][href]', 'href'], ['a[href]', 'href'], ['script[src]', 'src']].forEach(([sel, attr]) => {
                    doc.querySelectorAll(sel).forEach(el => processElementAttr(el, attr));
                });

                return doc.documentElement.outerHTML;
            }

            // 编辑器内容变化时自动预览
            aceEditor.getSession().on('change', function() {
                updatePreview(aceEditor.getValue());
            });

var editorModal = null;
if (typeof EditorUploadModal !== 'undefined') {
    editorModal = new EditorUploadModal({
        cid: cid,
        ty: ty,
        kindEditor: null,
        wangEditor: null,
        vditor: null,
        getCurrentEditor: function() { return currentEditor; }
    });
}

function openHtmlKindEditorModal(mode) {
    if (currentEditor !== 'kindeditor') {
        alert('请先切换到 KindEditor，再使用文件或 web 视频插入。');
        return false;
    }
    if (editorModal) editorModal.open(mode);
    return false;
}

function initializeHtmlKindEditorToolbarHooks(kEditor) {
    if (!kEditor || kEditor.__htmlKindEditorHooksBound) {
        return;
    }
    kEditor.__htmlKindEditorHooksBound = true;
    kEditor.clickToolbar('image', function () { return openHtmlKindEditorModal('image'); });
    kEditor.clickToolbar('flash', function () { return openHtmlKindEditorModal('flash'); });
    kEditor.clickToolbar('insertfile', function () { return openHtmlKindEditorModal('file'); });
    kEditor.clickToolbar('flv', function () { return openHtmlKindEditorModal('video'); });
    kEditor.clickToolbar('freemind', function () { return openHtmlKindEditorModal('freemind'); });
}

if (typeof KindEditor !== 'undefined') {
KindEditor.ready(function (K) {
    editor = K.create('textarea[name="ctl00$Content$mcontent"]', {
        resizeType: 1,
        newlineTag: "br",
        uploadJson: upjs,
        fileManagerJson: fmjs,
        allowFileManager: true,
        filterMode: false,
        htmlTags: {
            script: ['src', 'type', 'charset'],
            noscript: ['class'],
            style: ['type', 'type'],
            p: ['style', 'class', 'id'],
            br: [],
            div: ['style', 'class', 'id', 'align'],
            li: ['style', 'class'],
            table: ['style', 'class', 'id', 'border', 'cellspacing', 'cellpadding', 'width', 'height', 'align'],
            'tr': ['style', 'class', 'align'],
            'td': ['style', 'class', 'align', 'valign', 'width', 'height', 'colspan', 'rowspan'],
            'th': ['style', 'class', 'align'],
            img: ['src', 'width', 'height', 'border', 'alt', 'title', 'align', 'style', 'class'],
            hr: ['class', 'pagebreak'],
            embed: ['src', 'width', 'height', 'type', 'loop', 'autostart', 'quality', 'style', 'align', 'allowscriptaccess', '/'],
            video: ['src', 'width', 'height', 'controls', 'autoplay', 'loop', 'muted', 'poster', 'preload', 'style'],
            audio: ['src', 'controls', 'autoplay', 'loop', 'muted', 'preload', 'style'],
            source: ['src', 'type'],
            iframe: ['src', 'width', 'height', 'frameborder', 'scrolling', 'sandbox', 'allowfullscreen', 'style', 'class'],
            form: ['action', 'method', 'target', 'enctype', 'style', 'class', 'id'],
            input: ['type', 'name', 'value', 'placeholder', 'style', 'class', 'id', 'checked', 'disabled', 'readonly', 'maxlength', 'size', 'onclick', 'onchange', 'onfocus', 'onblur'],
            textarea: ['name', 'placeholder', 'style', 'class', 'id', 'rows', 'cols', 'disabled', 'readonly'],
            button: ['type', 'name', 'value', 'style', 'class', 'id', 'onclick', 'disabled'],
            select: ['name', 'style', 'class', 'id', 'multiple', 'size', 'onchange'],
            option: ['value', 'selected', 'disabled'],
            label: ['for', 'style', 'class'],
            canvas: ['id', 'width', 'height', 'style', 'class'],
            svg: ['viewBox', 'width', 'height', 'xmlns', 'style', 'class']
        },
        afterCreate: function () {
            this.loadPlugin('autoheight');
            if (editorModal) editorModal.config.kindEditor = this;
            initializeHtmlKindEditorToolbarHooks(this);
            window.setTimeout(autoSelectInitialEditor, 0);
        },
        afterChange: function () {
            var html = this.html();
            if (window.__editorInteractiveCheck) {
                window.__editorInteractiveCheck(html);
            }
        }
    });
});
             }
             function isProbablyHtml(content) {
                 return /<\/?[a-z][\s\S]*>/i.test(content || '');
             }

             function isLikelyMarkdown(content) {
                 if (!content) return false;
                 return /```/.test(content)
                     || /^#{1,6}\s/m.test(content)
                     || /^\s*[-*+]\s/m.test(content)
                     || /^\s*\d+\.\s/m.test(content)
                     || /\[[^\]]+\]\([^)]+\)/.test(content);
             }

             function normalizeEditorContent(content) {
                 return (content || '').replace(/\s+/g, ' ').trim();
             }

             function getPreferredVditorValue(content) {
                 if (!content) return '';
                 return isProbablyHtml(content) ? safeHtml2Md(content) : content;
             }

             function rememberVditorState() {
                 if (!vditorObj) return;
                 lastVditorMarkdown = vditorObj.getValue();
                 lastVditorHtml = vditorObj.getHTML();
             }

             function shouldRestoreSavedMarkdown(currentHtml) {
                 if (lastVditorMarkdown === null) return false;
                 var currentNormalized = normalizeEditorContent(currentHtml);
                 var savedNormalized = normalizeEditorContent(lastVditorHtml);
                 return currentNormalized === '' || currentNormalized === savedNormalized;
             }

             function autoSelectInitialEditor() {
                 var selector = document.getElementById('editorSelector');
                 var field = document.getElementById(window.__htmleditConfig.mcontentId);
                 if (!selector || !field) return;
                 if (isLikelyMarkdown(field.value)) {
                     selector.value = 'vditor';
                     switchEditor('vditor');
                 }
             }

             function initWangEditor() {
                 if (wangEditorObj) return;
                 const { createEditor, createToolbar } = window.wangEditor;
                 const field = document.getElementById(window.__htmleditConfig.mcontentId);
                 wangEditorObj = createEditor({
                     selector: '#wangeditor-text',
                     html: editor ? editor.html() : (field ? field.value : ''),
                     config: {
                         placeholder: '请输入内容...',
                         MENU_CONF: {
                             uploadImage: {
                                 server: upjs,
                                 customInsert(res, insertFn) {
                                     if (res.error === 0) insertFn(res.url);
                                     else alert(res.message || '图片上传失败');
                                 }
                             },
                             uploadAttachment: {
                                 server: upjs,
                                 customInsert(res) {
                                     if (res.error === 0) LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                     else alert(res.message || '附件上传失败');
                                 }
                             },
                             uploadFile: {
                                 server: upjs,
                                 customInsert(res) {
                                     if (res.error === 0) LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                     else alert(res.message || '文件上传失败');
                                 }
                             }
                         }
                     }
                 });
                 editorModal.config.wangEditor = wangEditorObj;
                 createToolbar({ editor: wangEditorObj, selector: '#wangeditor-toolbar', config: {} });
             }

             function safeHtml2Md(html) {
                 try {
                     if (vditorObj && vditorObj.vditor && vditorObj.vditor.lute) return vditorObj.vditor.lute.HTML2Md(html);
                     var l = Lute.New();
                     return l.HTML2Md(html);
                 } catch (e) {
                     return html;
                 }
             }

             function initVditor() {
                 if (vditorObj) return;
                 const field = document.getElementById(window.__htmleditConfig.mcontentId);
                 let initialContent = getPreferredVditorValue(lastVditorMarkdown !== null ? lastVditorMarkdown : (editor ? editor.html() : (field ? field.value : '')));
                 vditorObj = new Vditor('vditor-container', {
                     height: 420,
                     mode: 'ir',
                     upload: { handler: function (files) { LearnSiteEditorUploadHelper.handleVditorUpload(vditorObj, upjs, files); } },
                     preview: { mode: 'both' },
                     cache: { enable: false },
                     after: () => {
                         vditorReady = true;
                         let contentToSet = pendingVditorHtml !== null ? pendingVditorHtml : initialContent;
                         vditorObj.setValue(contentToSet || '');
                         rememberVditorState();
                         pendingVditorHtml = null;
                     }
                 });
                 editorModal.config.vditor = vditorObj;
             }

             function switchEditor(type) {
                 currentEditor = type;
                 var kindContainer = document.querySelector('.ke-container');
                 var wangContainer = document.getElementById('wangeditor-wrap');
                 var vditorContainer = document.getElementById('vditor-wrap');
                 var currentHtml = '';
                 if (kindContainer && kindContainer.style.display !== 'none' && editor) currentHtml = editor.html();
                 else if (wangContainer && wangContainer.style.display !== 'none' && wangEditorObj) currentHtml = wangEditorObj.getHtml();
                 else if (vditorContainer && vditorContainer.style.display !== 'none' && vditorObj && vditorReady) {
                     rememberVditorState();
                     currentHtml = lastVditorHtml;
                 }
                 if (kindContainer) kindContainer.style.display = 'none';
                 if (wangContainer) wangContainer.style.display = 'none';
                 if (vditorContainer) vditorContainer.style.display = 'none';
                 if (type === 'kindeditor') {
                     if (kindContainer) kindContainer.style.display = 'block';
                     if (editor && currentHtml) editor.html(currentHtml);
                 } else if (type === 'wangeditor') {
                     if (wangContainer) wangContainer.style.display = 'block';
                     initWangEditor();
                     if (wangEditorObj && currentHtml) wangEditorObj.setHtml(currentHtml);
                 } else if (type === 'vditor') {
                     if (vditorContainer) vditorContainer.style.display = 'block';
                     var vditorContent = shouldRestoreSavedMarkdown(currentHtml) ? lastVditorMarkdown : getPreferredVditorValue(currentHtml);
                     if (!vditorObj) {
                         pendingVditorHtml = vditorContent;
                         initVditor();
                     } else if (vditorReady) {
                         vditorObj.setValue(vditorContent || '');
                         rememberVditorState();
                     } else {
                         pendingVditorHtml = vditorContent;
                     }
                 }
             }

             function syncContent() {
                 var field = document.getElementById(window.__htmleditConfig.mcontentId);
                 if (!field) return true;
                 if (currentEditor === 'kindeditor') {
                     if (editor) field.value = editor.html();
                 } else if (currentEditor === 'wangeditor') {
                     if (wangEditorObj) field.value = wangEditorObj.getHtml();
                 } else if (currentEditor === 'vditor') {
                     if (vditorObj) {
                         rememberVditorState();
                         field.value = lastVditorMarkdown || '';
                     }
                 }
                 return true;
             }

        $(".keyword").click(function () {
            var keytxt = $.trim($(this).text());
            var cmdstr = "";
            switch (keytxt) {
                case "style":
                    cmdstr = "\r\n\t<style>\r\n\t\t\r\n\t</style>";
                    break;
                case "center":
                    cmdstr = "\r\n\t<center>\r\n\n\t</center>";
                    break;
                case "h1":
                    cmdstr = "\r\n\t\t<h1> </h1>";
                    break;
                case "a":
                    cmdstr = '\r\n\t\t\t<a href=" #链接网址 ">链接文字</a>';
                    break;
                case "p":
                    cmdstr = "\r\n\t\t<p>\r\n\n\t\t</p>";
                    break;
                case "div":
                    cmdstr = "\r\n\t<div>\r\n\n\t</div>";
                    break;
                case "img":
                    cmdstr = '\r\n\t\t<img src=" " width="300" />';
                    break;
                case "video":
                    cmdstr = '\r\n\t\t<video src=" " width="500"  controls></video>';
                    break;
                case "audio":
                    cmdstr = '\r\n\t\t<audio src=" " controls></audio>';
                    break;
                case "form":
                    cmdstr = '\r\n\t<form action="../../website/post.html" target="_blank">\r\n\n\t</form>';
                    break;
                case "br":
                    cmdstr = '\r\n\t<br>';
                    break;
                case "input":
                    cmdstr = '\r\n\t\t<input type="text" name="userinput"  class="px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition duration-300">';
                    break;
                case "username":
                    cmdstr = '\r\n\t\t<input type="text" name="username"  class="px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition duration-300">';
                    break;
                case "content":
                    cmdstr = '\r\n\t\t<input type="text" name="content"  class="px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition duration-300">';
                    break;
                case "submit":
                    cmdstr = '\r\n\t\t<input type="submit" value="提交"  class="px-4 py-2 bg-blue-500 text-white rounded hover:bg-blue-600 transition duration-300 shadow-md border-0">';
                    break;
                default:
                    break;
            }

            if (typeof editor !== 'undefined' && editor && editor.session) {
                var cursorPosition = editor.getCursorPosition();
                editor.session.insert(cursorPosition, cmdstr);
                editor.focus();
            } else if (typeof editor !== 'undefined' && editor && editor.html) {
                editor.insertHtml(cmdstr);
                editor.focus();
            }
        });

var _htmleditFontsize = 15;

function backward() {
	aceEditor.undo();
}

function forward() {
	aceEditor.redo();
}

function fontbig() {
	_htmleditFontsize += 1;
	aceEditor.setFontSize(_htmleditFontsize);
}

function fontsmall() {
	_htmleditFontsize -= 1;
	if (_htmleditFontsize < 10) {
		_htmleditFontsize = 10;
	}
	aceEditor.setFontSize(_htmleditFontsize);
}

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

function savehtml() {
	var htmlcode = aceEditor.getValue();
	if (htmlcode && htmlcode.trim()) {
		var cfg = window.__htmleditConfig;
		var sessionkey = 'htmledit_' + cfg.lid + '_' + cfg.snum;
		localStorage.setItem(sessionkey, htmlcode);
		var mypage = document.getElementById("html_page").value || 'index.html';
		var urls = 'uploadhtml.ashx?id=' + cfg.lid;
		var formData = new FormData();
		formData.append('codefile', window.btoa(encodeURIComponent(htmlcode)));
		formData.append('mypage', mypage);
		formData.append('cover', '');
		$.ajax({
			url: urls,
			type: 'POST',
			cache: false,
			data: formData,
			processData: false,
			contentType: false
		}).done(function () {
			alert("保存成功！");
			$(".buttonsave").css("background-color", "");
		}).fail(function (res) {
			console.log(res);
		});
	}
}

function closePage() {
	var cfg = window.__htmleditConfig;
	if (cfg.lid && /^\d+$/.test(cfg.lid)) {
		window.location.href = '../student/showmission.aspx?lid=' + cfg.lid;
	} else {
		window.history.back();
	}
}
