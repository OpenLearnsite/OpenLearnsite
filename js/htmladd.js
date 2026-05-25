var editor;
                    var wangEditorObj;
                    var vditorObj;
                    var currentEditor = 'kindeditor';
                    var lastVditorMarkdown = null;
                    var lastVditorHtml = '';
                    var vditorReady = false;
                    var pendingVditorHtml = null;
                    var htmladdToastTimer = null;
                    var htmladdToastIcons = {
                        success: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M16.5 5.5 8 14 3.5 9.5" stroke-linecap="round" stroke-linejoin="round"></path></svg>',
                        error: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 6v4" stroke-linecap="round"></path><circle cx="10" cy="13.5" r="0.8" fill="currentColor" stroke="none"></circle><path d="M8.7 3.8 2.9 14a1.5 1.5 0 0 0 1.3 2.2h11.6a1.5 1.5 0 0 0 1.3-2.2L11.3 3.8a1.5 1.5 0 0 0-2.6 0Z" stroke-linejoin="round"></path></svg>',
                        info: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 8.2v4.3" stroke-linecap="round"></path><circle cx="10" cy="5.6" r="0.9" fill="currentColor" stroke="none"></circle><circle cx="10" cy="10" r="7" stroke-linecap="round"></circle></svg>'
                    };

                    function showToast(message, type) {
                        var toast = document.getElementById('htmladd-toast');
                        var toastIcon = document.getElementById('htmladd-toast-icon');
                        var toastMessage = document.getElementById('htmladd-toast-message');
                        var toastType = type === 'success' ? 'success' : (type === 'info' ? 'info' : 'error');
                        var duration = toastType === 'success' ? 2200 : (toastType === 'info' ? 2400 : 3400);

                        if (!toast || !message) {
                            return;
                        }

                        toast.className = 'htmladd-toast';
                        toast.classList.add('is-visible');
                        toast.classList.add('is-' + toastType);

                        if (toastIcon) {
                            toastIcon.innerHTML = htmladdToastIcons[toastType];
                        }

                        if (toastMessage) {
                            toastMessage.textContent = message;
                        }

                        if (htmladdToastTimer) {
                            clearTimeout(htmladdToastTimer);
                        }

                        htmladdToastTimer = setTimeout(function () {
                            toast.className = 'htmladd-toast';
                        }, duration);
                    }
                    var cid = window.__htmladdConfig.myCid;
                    var ty = "Course";
                    var upjs = '../kindeditor/aspnet/upload_json.aspx?cid=' + cid + '&ty=' + ty;
                    var fmjs = '../kindeditor/aspnet/file_manager_json.aspx?cid=' + cid + '&ty=' + ty;
                    var editorModal = new EditorUploadModal({
    cid: cid,
    ty: ty,
    kindEditor: null,
    wangEditor: null,
    vditor: null,
    getCurrentEditor: function() { return currentEditor; }
});

function openHtmlKindEditorModal(mode) {
    if (currentEditor !== 'kindeditor') {
        alert('请先切换到 KindEditor，再使用文件或 web 视频插入。');
        return false;
    }
    editorModal.open(mode);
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

KindEditor.ready(function (K) {
    editor = K.create('textarea[name="textareaItem"]', {
        resizeType: 1,
        width: '100%',
        newlineTag: "br",
        uploadJson: upjs,
        fileManagerJson: fmjs,
        allowFileManager: true,
        filterMode: false,
        afterCreate: function () {
            this.loadPlugin('autoheight');
            editorModal.config.kindEditor = this;
            initializeHtmlKindEditorToolbarHooks(this);
            window.setTimeout(autoSelectInitialEditor, 0);
        }
    });
});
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
                         var field = document.getElementsByName('textareaItem')[0];
                         if (!selector || !field) return;
                         if (isLikelyMarkdown(field.value)) {
                             selector.value = 'vditor';
                             switchEditor('vditor');
                         }
                     }

                     function initWangEditor() {
                         if (wangEditorObj) return;
                         const { createEditor, createToolbar } = window.wangEditor;
                         const field = document.getElementsByName('textareaItem')[0];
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
                         const field = document.getElementsByName('textareaItem')[0];
                         let initialContent = getPreferredVditorValue(lastVditorMarkdown !== null ? lastVditorMarkdown : (editor ? editor.html() : (field ? field.value : '')));
                         vditorObj = new Vditor('vditor-container', {
                             height: 400,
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
                         var field = document.getElementsByName('textareaItem')[0];
                         var isCanceled = false;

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

                         var titleInput = document.querySelector('input[id$="Texttitle"]');
                         var hasTitle = titleInput && titleInput.value.trim() !== '';
                         var hasContent = field && field.value.trim() !== '' && getPreferredVditorValue(field.value.trim()) !== '';
                         
                         if (!hasTitle) {
                             showToast('请填写网页主题！', 'error');
                             isCanceled = true;
                         } else if (!hasContent) {
                             showToast('请填写完整的网页说明！', 'error');
                             isCanceled = true;
                         }

                         if (isCanceled) {
                             setTimeout(function() {
                                 var feedback = document.getElementById('feedbackSection');
                                 if (feedback) feedback.style.display = 'block';
                             }, 100);
                             return false;
                         }

                         return true;
                     }
