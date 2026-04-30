var missionToastTimer = null;
                    var missionToastIcons = {
                        success: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M16.5 5.5 8 14 3.5 9.5" stroke-linecap="round" stroke-linejoin="round"></path></svg>',
                        error: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 6v4" stroke-linecap="round"></path><circle cx="10" cy="13.5" r="0.8" fill="currentColor" stroke="none"></circle><path d="M8.7 3.8 2.9 14a1.5 1.5 0 0 0 1.3 2.2h11.6a1.5 1.5 0 0 0 1.3-2.2L11.3 3.8a1.5 1.5 0 0 0-2.6 0Z" stroke-linejoin="round"></path></svg>',
                        info: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 8.2v4.3" stroke-linecap="round"></path><circle cx="10" cy="5.6" r="0.9" fill="currentColor" stroke="none"></circle><circle cx="10" cy="10" r="7" stroke-linecap="round"></circle></svg>'
                    };

                    function showToast(message, type) {
                        var toast = document.getElementById('mission-toast');
                        var toastIcon = document.getElementById('mission-toast-icon');
                        var toastMessage = document.getElementById('mission-toast-message');
                        var toastType = type === 'success' ? 'success' : (type === 'info' ? 'info' : 'error');
                        var duration = toastType === 'success' ? 2200 : (toastType === 'info' ? 2400 : 3400);

                        if (!toast || !message) {
                            return;
                        }

                        toast.className = 'mission-toast';
                        toast.classList.add('is-visible');
                        toast.classList.add('is-' + toastType);

                        if (toastIcon) {
                            toastIcon.innerHTML = missionToastIcons[toastType];
                        }

                        if (toastMessage) {
                            toastMessage.textContent = message;
                        }

                        if (missionToastTimer) {
                            clearTimeout(missionToastTimer);
                        }

                        missionToastTimer = setTimeout(function () {
                            toast.className = 'mission-toast';
                        }, duration);
                    }

                    function setCollapsiblePanelState(panel, isExpanded) {
                        if (!panel) {
                            return;
                        }

                        var toggle = panel.querySelector('.ai-panel-toggle');
                        var content = panel.querySelector('.ai-panel-collapsible');
                        panel.classList.toggle('is-collapsed', !isExpanded);
                        if (toggle) {
                            toggle.setAttribute('aria-expanded', isExpanded ? 'true' : 'false');
                        }
                        if (content) {
                            content.hidden = !isExpanded;
                        }
                    }

                    function toggleMissionAIPanel(forceExpanded) {
                        var panel = document.getElementById('mission-ai-panel');
                        if (!panel) {
                            return;
                        }

                        var isExpanded = typeof forceExpanded === 'boolean'
                            ? forceExpanded
                            : panel.classList.contains('is-collapsed');
                        setCollapsiblePanelState(panel, isExpanded);
                    }

                    window.toggleMissionAIPanel = toggleMissionAIPanel;

                    var kindEditorObj;
                    var wangEditorObj;
                    var vditorObj;
                    var currentEditor = 'kindeditor';
                    var lastVditorMarkdown = null;
                    var lastVditorHtml = '';
                    var vditorPasteMode = 'keep';

                    var cid = window.__missionaddConfig.myCid;
                    var ty = "Course";
                    var upjs = '../kindeditor/aspnet/upload_json.aspx?cid=' + cid + '&Ty=' + ty;
                    var fmjs = '../kindeditor/aspnet/file_manager_json.aspx?cid=' + cid + '&Ty=' + ty;
                    var missionKindEditorModalState = {
                        mode: 'file',
                        selectionBookmark: null,
                        isUploading: false
                    };

                    function appendQueryParam(url, query) {
                        if (!query) {
                            return url;
                        }

                        return url + (url.indexOf('?') === -1 ? '?' : '&') + query;
                    }

                    function escapeHtml(value) {
                        return (value || '').replace(/&/g, '&amp;')
                            .replace(/</g, '&lt;')
                            .replace(/>/g, '&gt;')
                            .replace(/"/g, '&quot;')
                            .replace(/'/g, '&#39;');
                    }

                    function getMissionKindEditorModal() {
                        return document.getElementById('MissionKindEditorModal');
                    }

                    function getMissionKindEditorField(id) {
                        return document.getElementById(id);
                    }

                    function setMissionKindEditorStatus(message, type) {
                        var status = getMissionKindEditorField('MissionKindEditorFileStatus');
                        if (!status) {
                            return;
                        }

                        status.className = 'mission-kindeditor-modal__status';
                        if (type) {
                            status.className += ' is-' + type;
                        }
                        status.textContent = message || '可直接输入已有文件链接，或选择本地文件上传。';
                    }

                    function getMissionKindEditorFileTitle(url) {
                        if (!url) {
                            return '';
                        }

                        var cleaned = url.split('#')[0].split('?')[0];
                        var segments = cleaned.split('/');
                        return segments.length ? decodeURIComponent(segments[segments.length - 1]) : url;
                    }

                    function normalizeMissionVideoUrl(url) {
                        return (url || '').replace(/^\s+|\s+$/g, '');
                    }

                    function isHttpUrl(url) {
                        return /^https?:\/\//i.test(url || '');
                    }

                    function isSupportedMissionVideoUrl(url) {
                        return /\.(mp4|flv|f4v|m3u8)(\?.*)?(#.*)?$/i.test(url || '');
                    }

                    function updateMissionKindEditorFilePreview() {
                        var preview = getMissionKindEditorField('MissionKindEditorFilePreview');
                        var url = (getMissionKindEditorField('MissionKindEditorFileUrl') || {}).value || '';
                        var title = (getMissionKindEditorField('MissionKindEditorFileTitle') || {}).value || '';
                        var safeUrl;
                        var safeTitle;

                        if (!preview) {
                            return;
                        }

                        if (!url) {
                            preview.innerHTML = '上传后会在这里显示将要插入编辑器的文件链接。';
                            return;
                        }

                        safeUrl = escapeHtml(url);
                        safeTitle = escapeHtml(title || getMissionKindEditorFileTitle(url) || url);
                        preview.innerHTML = '<a class="ke-insertfile" href="' + safeUrl + '" data-ke-src="' + safeUrl + '" target="_blank">' + safeTitle + '</a>';
                    }

                    function buildMissionVideoHtml(url, width, title, hideByDefault) {
                        var uniqueId = String(new Date().getTime()) + String(Math.floor(Math.random() * 1000));
                        var safeUrl = escapeHtml(url);
                        var safeWidth = escapeHtml(width || '800');
                        var safeTitle = escapeHtml(title || 'web视频');
                        var display = hideByDefault ? 'none' : 'block';
                        var icon = '../kindeditor/themes/default/flvshow.gif';

                        return [
                            '<link rel="stylesheet" href="../kindeditor/plugins/video/video-js.css" />',
                            '<div class="mission-kindeditor-video" data-mission-kindeditor-video="true">',
                            '<img id="missionVideoToggle' + uniqueId + '" src="' + icon + '" alt="显示/隐藏视频" />',
                            '<div id="missionVideoWrap' + uniqueId + '" style="display:' + display + ';">',
                            '<script type="text/javascript">$(document).ready(function(){ $("#missionVideoToggle' + uniqueId + '").off("click.missionVideo").on("click.missionVideo", function(){ $("#missionVideoWrap' + uniqueId + '").toggle(); }); });<\/script>',
                            '<script type="text/javascript" src="../kindeditor/plugins/video/video.js"><\/script>',
                            '<div class="mission-kindeditor-video__inner">',
                            '<p><a href="' + safeUrl + '" target="_blank">' + safeTitle + '</a></p>',
                            '<video width="' + safeWidth + '" class="video-js vjs-big-play-centered" preload="auto" controls="" data-setup="{}"><source type="video/mp4" src="' + safeUrl + '"></video>',
                            '</div>',
                            '</div>',
                            '</div><br/>'
                        ].join('');
                    }

                    function updateMissionKindEditorVideoPreview() {
                        var preview = getMissionKindEditorField('MissionKindEditorVideoPreview');
                        var url = normalizeMissionVideoUrl((getMissionKindEditorField('MissionKindEditorVideoUrl') || {}).value || '');
                        var width = ((getMissionKindEditorField('MissionKindEditorVideoWidth') || {}).value || '800').replace(/\D/g, '');
                        var title = (getMissionKindEditorField('MissionKindEditorVideoTitle') || {}).value || '';
                        var hideToggle = !!((getMissionKindEditorField('MissionKindEditorVideoHide') || {}).checked);

                        if (!preview) {
                            return;
                        }

                        if (!url) {
                            preview.innerHTML = '输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。';
                            return;
                        }

                        if (!isHttpUrl(url)) {
                            preview.textContent = '仅支持 http:// 或 https:// 开头的视频地址。';
                            return;
                        }

                        if (!isSupportedMissionVideoUrl(url)) {
                            preview.textContent = '仅支持 mp4、flv、f4v、m3u8 这几种 web 视频地址。';
                            return;
                        }

                        preview.innerHTML = buildMissionVideoHtml(url, width || '800', title, hideToggle);
                    }

                    function captureMissionKindEditorSelection() {
                        if (!kindEditorObj || currentEditor !== 'kindeditor' || !kindEditorObj.cmd || !kindEditorObj.cmd.range) {
                            missionKindEditorModalState.selectionBookmark = null;
                            return;
                        }

                        kindEditorObj.focus();
                        missionKindEditorModalState.selectionBookmark = kindEditorObj.cmd.range.createBookmark(true);
                    }

                    function restoreMissionKindEditorSelection() {
                        if (!kindEditorObj) {
                            return;
                        }

                        kindEditorObj.focus();
                        if (missionKindEditorModalState.selectionBookmark && kindEditorObj.cmd && kindEditorObj.cmd.range) {
                            kindEditorObj.cmd.range.moveToBookmark(missionKindEditorModalState.selectionBookmark);
                            kindEditorObj.select();
                        }
                    }

                    function resetMissionKindEditorFileFields() {
                        var url = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var title = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var upload = getMissionKindEditorField('MissionKindEditorFileUpload');

                        if (url) {
                            url.value = '';
                        }

                        if (title) {
                            title.value = '';
                        }

                        if (upload) {
                            upload.value = '';
                        }

                        setMissionKindEditorStatus('', '');
                        updateMissionKindEditorFilePreview();
                    }

                    function resetMissionKindEditorVideoFields() {
                        var url = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        var width = getMissionKindEditorField('MissionKindEditorVideoWidth');
                        var title = getMissionKindEditorField('MissionKindEditorVideoTitle');
                        var hide = getMissionKindEditorField('MissionKindEditorVideoHide');

                        if (url) {
                            url.value = '';
                        }

                        if (width) {
                            width.value = '800';
                        }

                        if (title) {
                            title.value = '';
                        }

                        if (hide) {
                            hide.checked = true;
                        }

                        updateMissionKindEditorVideoPreview();
                    }

                    function setMissionKindEditorModalMode(mode) {
                        var modal = getMissionKindEditorModal();
                        var filePanel = getMissionKindEditorField('MissionKindEditorFilePanel');
                        var videoPanel = getMissionKindEditorField('MissionKindEditorVideoPanel');
                        var fileTab = getMissionKindEditorField('MissionKindEditorFileTab');
                        var videoTab = getMissionKindEditorField('MissionKindEditorVideoTab');
                        var title = getMissionKindEditorField('MissionKindEditorModalTitle');
                        var desc = getMissionKindEditorField('MissionKindEditorModalDesc');
                        var footNote = getMissionKindEditorField('MissionKindEditorModalFootNote');
                        var confirm = getMissionKindEditorField('MissionKindEditorModalConfirm');
                        var isFile = mode !== 'video';

                        missionKindEditorModalState.mode = isFile ? 'file' : 'video';

                        if (modal) {
                            modal.setAttribute('data-mode', missionKindEditorModalState.mode);
                        }

                        if (filePanel) {
                            filePanel.hidden = !isFile;
                            filePanel.className = 'mission-kindeditor-modal__panel' + (isFile ? ' is-active' : '');
                        }

                        if (videoPanel) {
                            videoPanel.hidden = isFile;
                            videoPanel.className = 'mission-kindeditor-modal__panel' + (isFile ? '' : ' is-active');
                        }

                        if (fileTab) {
                            fileTab.className = 'mission-kindeditor-modal__tab' + (isFile ? ' is-active' : '');
                            fileTab.setAttribute('aria-selected', isFile ? 'true' : 'false');
                        }

                        if (videoTab) {
                            videoTab.className = 'mission-kindeditor-modal__tab' + (isFile ? '' : ' is-active');
                            videoTab.setAttribute('aria-selected', isFile ? 'false' : 'true');
                        }

                        if (title) {
                            title.textContent = isFile ? '插入文件' : '插入 web 视频';
                        }

                        if (desc) {
                            desc.textContent = isFile
                                ? '上传文件或填写链接后，会直接插入到当前 KindEditor 光标位置。'
                                : '填写 web 视频地址并确认后，会把嵌入片段写回当前 KindEditor 内容。';
                        }

                        if (footNote) {
                            footNote.textContent = isFile
                                ? '文件模式继续复用现有 KindEditor 上传后端 upload_json.aspx。'
                                : '视频模式只校验并插入当前教师填写的 web 视频地址，不改动其它编辑器。';
                        }

                        if (confirm) {
                            confirm.textContent = isFile ? '确认插入文件' : '确认插入视频';
                        }
                    }

                    function openMissionKindEditorModal(mode) {
                        var modal = getMissionKindEditorModal();
                        var target;

                        if (!modal) {
                            return false;
                        }

                        if (currentEditor !== 'kindeditor') {
                            showToast('请先切换到 KindEditor，再使用文件或 web 视频插入。', 'info');
                            return false;
                        }

                        captureMissionKindEditorSelection();
                        setMissionKindEditorModalMode(mode || 'file');
                        modal.className = 'mission-kindeditor-modal is-open';
                        modal.setAttribute('aria-hidden', 'false');
                        document.body.style.overflow = 'hidden';

                        if (missionKindEditorModalState.mode === 'file') {
                            resetMissionKindEditorFileFields();
                            target = getMissionKindEditorField('MissionKindEditorFileUrl');
                        } else {
                            resetMissionKindEditorVideoFields();
                            target = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        }

                        if (target) {
                            window.setTimeout(function () {
                                target.focus();
                            }, 0);
                        }

                        return false;
                    }

                    function closeMissionKindEditorModal() {
                        var modal = getMissionKindEditorModal();
                        if (!modal) {
                            return false;
                        }

                        modal.className = 'mission-kindeditor-modal';
                        modal.setAttribute('aria-hidden', 'true');
                        document.body.style.overflow = '';
                        missionKindEditorModalState.isUploading = false;
                        restoreMissionKindEditorSelection();
                        return false;
                    }

                    function insertHtmlIntoKindEditor(html) {
                        if (!kindEditorObj || !html) {
                            return false;
                        }

                        restoreMissionKindEditorSelection();
                        kindEditorObj.insertHtml(html);
                        missionKindEditorModalState.selectionBookmark = null;
                        closeMissionKindEditorModal();
                        return true;
                    }

                    function submitMissionKindEditorFile() {
                        var urlField = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var titleField = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var url = (urlField && urlField.value ? urlField.value : '').replace(/^\s+|\s+$/g, '');
                        var title = (titleField && titleField.value ? titleField.value : '').replace(/^\s+|\s+$/g, '');
                        var html;

                        if (!isHttpUrl(url)) {
                            setMissionKindEditorStatus('请输入有效的文件链接，必须以 http:// 或 https:// 开头。', 'error');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        title = title || getMissionKindEditorFileTitle(url) || url;
                        if (titleField) {
                            titleField.value = title;
                        }

                        html = '<a class="ke-insertfile" href="' + escapeHtml(url) + '" data-ke-src="' + escapeHtml(url) + '" target="_blank">' + escapeHtml(title) + '</a>';
                        if (insertHtmlIntoKindEditor(html)) {
                            showToast('文件链接已插入 KindEditor', 'success');
                        }
                        return false;
                    }

                    function submitMissionKindEditorVideo() {
                        var urlField = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        var widthField = getMissionKindEditorField('MissionKindEditorVideoWidth');
                        var titleField = getMissionKindEditorField('MissionKindEditorVideoTitle');
                        var hideField = getMissionKindEditorField('MissionKindEditorVideoHide');
                        var url = normalizeMissionVideoUrl(urlField && urlField.value ? urlField.value : '');
                        var width = (widthField && widthField.value ? widthField.value : '800').replace(/\D/g, '');
                        var title = (titleField && titleField.value ? titleField.value : '').replace(/^\s+|\s+$/g, '');
                        var html;

                        if (!isHttpUrl(url)) {
                            showToast('web 视频地址必须以 http:// 或 https:// 开头', 'error');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        if (!isSupportedMissionVideoUrl(url)) {
                            showToast('当前仅支持 mp4、flv、f4v、m3u8 格式的 web 视频地址', 'error');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        if (!width) {
                            showToast('请输入有效的视频宽度', 'error');
                            if (widthField) {
                                widthField.focus();
                            }
                            return false;
                        }

                        html = buildMissionVideoHtml(url, width, title || 'web视频', !!(hideField && hideField.checked));
                        if (insertHtmlIntoKindEditor(html)) {
                            showToast('web 视频已插入 KindEditor', 'success');
                        }
                        return false;
                    }

                    function uploadMissionKindEditorFile(file) {
                        var fileUrlField = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var fileTitleField = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var uploadUrl = appendQueryParam(upjs, 'dir=file');

                        if (!file) {
                            return;
                        }

                        if (missionKindEditorModalState.isUploading) {
                            return;
                        }

                        missionKindEditorModalState.isUploading = true;
                        setMissionKindEditorStatus('正在上传文件，请稍候...', 'info');

                        LearnSiteEditorUploadHelper.uploadToKindEditor(uploadUrl, file, function (res) {
                            missionKindEditorModalState.isUploading = false;
                            if (res && res.error === 0 && res.url) {
                                if (fileUrlField) {
                                    fileUrlField.value = res.url;
                                }
                                if (fileTitleField && !fileTitleField.value) {
                                    fileTitleField.value = res.filename || file.name || getMissionKindEditorFileTitle(res.url);
                                }
                                setMissionKindEditorStatus('文件上传成功，确认后会把链接写入 KindEditor。', 'success');
                                updateMissionKindEditorFilePreview();
                            } else {
                                setMissionKindEditorStatus((res && res.message) || '文件上传失败，请重试。', 'error');
                            }
                        });
                    }

                    function bindMissionKindEditorModalEvents() {
                        var modal = getMissionKindEditorModal();
                        var closeButton = getMissionKindEditorField('MissionKindEditorModalClose');
                        var cancelButton = getMissionKindEditorField('MissionKindEditorModalCancel');
                        var confirmButton = getMissionKindEditorField('MissionKindEditorModalConfirm');
                        var fileTab = getMissionKindEditorField('MissionKindEditorFileTab');
                        var videoTab = getMissionKindEditorField('MissionKindEditorVideoTab');
                        var fileUrl = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var fileTitle = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var fileUpload = getMissionKindEditorField('MissionKindEditorFileUpload');
                        var videoUrl = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        var videoWidth = getMissionKindEditorField('MissionKindEditorVideoWidth');
                        var videoTitle = getMissionKindEditorField('MissionKindEditorVideoTitle');
                        var videoHide = getMissionKindEditorField('MissionKindEditorVideoHide');

                        if (!modal || modal.getAttribute('data-bound') === 'true') {
                            return;
                        }

                        modal.setAttribute('data-bound', 'true');

                        if (closeButton) {
                            closeButton.onclick = closeMissionKindEditorModal;
                        }

                        if (cancelButton) {
                            cancelButton.onclick = closeMissionKindEditorModal;
                        }

                        if (confirmButton) {
                            confirmButton.onclick = function () {
                                return missionKindEditorModalState.mode === 'video'
                                    ? submitMissionKindEditorVideo()
                                    : submitMissionKindEditorFile();
                            };
                        }

                        if (fileTab) {
                            fileTab.onclick = function () {
                                setMissionKindEditorModalMode('file');
                                return false;
                            };
                        }

                        if (videoTab) {
                            videoTab.onclick = function () {
                                setMissionKindEditorModalMode('video');
                                return false;
                            };
                        }

                        if (fileUrl) {
                            fileUrl.addEventListener('input', updateMissionKindEditorFilePreview);
                        }

                        if (fileTitle) {
                            fileTitle.addEventListener('input', updateMissionKindEditorFilePreview);
                        }

                        if (fileUpload) {
                            fileUpload.addEventListener('change', function () {
                                if (fileUpload.files && fileUpload.files.length) {
                                    uploadMissionKindEditorFile(fileUpload.files[0]);
                                }
                            });
                        }

                        if (videoUrl) {
                            videoUrl.addEventListener('input', updateMissionKindEditorVideoPreview);
                        }

                        if (videoWidth) {
                            videoWidth.addEventListener('input', updateMissionKindEditorVideoPreview);
                        }

                        if (videoTitle) {
                            videoTitle.addEventListener('input', updateMissionKindEditorVideoPreview);
                        }

                        if (videoHide) {
                            videoHide.addEventListener('change', updateMissionKindEditorVideoPreview);
                        }

                        modal.onclick = function (event) {
                            if (event.target === modal) {
                                closeMissionKindEditorModal();
                            }
                        };
                    }

                    function initializeMissionKindEditorToolbarHooks(editor) {
                        if (!editor || editor.__missionKindEditorHooksBound) {
                            return;
                        }

                        editor.__missionKindEditorHooksBound = true;
                        editor.clickToolbar('insertfile', function () {
                            return openMissionKindEditorModal('file');
                        });
                        editor.clickToolbar('flv', function () {
                            return openMissionKindEditorModal('video');
                        });
                    }

                    window.openMissionKindEditorModal = openMissionKindEditorModal;
                    window.closeMissionKindEditorModal = closeMissionKindEditorModal;
                    window.submitMissionKindEditorFile = submitMissionKindEditorFile;
                    window.submitMissionKindEditorVideo = submitMissionKindEditorVideo;

                    KindEditor.ready(function (K) {
                        kindEditorObj = K.create('textarea[name="textareaItem"]', {
                            width: '100%',
                            resizeType: 1,
                            newlineTag: "br",
                            uploadJson: upjs,
                            fileManagerJson: fmjs,
                            allowFileManager: true,
                            filterMode: false,
                            afterCreate: function () {
                                this.loadPlugin('autoheight');
                                initializeMissionKindEditorToolbarHooks(this);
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
                        lastVditorMarkdown = vditorObj.getValue() || '';
                        lastVditorHtml = vditorObj.getHTML() || '';
                        if (!lastVditorMarkdown && lastVditorHtml) {
                            lastVditorMarkdown = safeHtml2Md(lastVditorHtml);
                        }
                    }

                    function getSelectedVditorPasteMode() {
                        var checked = document.querySelector('input[name="vditorPasteMode"]:checked');
                        return checked ? checked.value : 'keep';
                    }

                    function updateVditorPasteControls(type) {
                        var controls = document.getElementById('vditorPasteControls');
                        if (!controls) return;
                        controls.style.display = type === 'vditor' ? 'flex' : 'none';
                    }

                    function insertTextAtCursor(target, text) {
                        if (!target) return;
                        var start = target.selectionStart || 0;
                        var end = target.selectionEnd || 0;
                        var value = target.value || '';
                        target.value = value.slice(0, start) + text + value.slice(end);
                        var cursor = start + text.length;
                        target.selectionStart = cursor;
                        target.selectionEnd = cursor;
                    }

                    function getVditorTextarea() {
                        var container = document.getElementById('vditor-container');
                        if (!container) return null;
                        return container.querySelector('.vditor-ir textarea, .vditor-sv textarea, .vditor-wysiwyg textarea');
                    }

                    function attachVditorPasteHandler() {
                        var textarea = getVditorTextarea();
                        if (!textarea || textarea.dataset.pasteBound === 'true') return;

                        textarea.dataset.pasteBound = 'true';
                        textarea.addEventListener('paste', function (event) {
                            vditorPasteMode = getSelectedVditorPasteMode();
                            if (vditorPasteMode !== 'plain') {
                                return;
                            }

                            var clipboard = event.clipboardData || window.clipboardData;
                            if (!clipboard) {
                                return;
                            }

                            var text = clipboard.getData('text/plain');
                            if (typeof text !== 'string') {
                                return;
                            }

                            event.preventDefault();
                            insertTextAtCursor(textarea, text);
                            textarea.dispatchEvent(new Event('input', { bubbles: true }));
                        });
                    }

                    function pastePlainTextToVditor() {
                        if (currentEditor !== 'vditor') {
                            showToast('请先切换到 Vditor 编辑器', 'info');
                            return;
                        }

                        navigator.clipboard.readText().then(function(text) {
                            if (!text) {
                                showToast('剪贴板里没有可粘贴的文本', 'info');
                                return;
                            }

                            var textarea = getVditorTextarea();
                            if (!textarea) {
                                showToast('当前还未找到 Vditor 输入区', 'error');
                                return;
                            }

                            insertTextAtCursor(textarea, text);
                            textarea.dispatchEvent(new Event('input', { bubbles: true }));
                            showToast('已按纯文本粘贴到 Vditor', 'success');
                        }, function() {
                            showToast('浏览器不允许读取剪贴板，请使用 Ctrl+Shift+V 或切换清理格式后直接粘贴', 'info');
                        });
                    }

                     window.pastePlainTextToVditor = pastePlainTextToVditor;

                     document.addEventListener('DOMContentLoaded', function () {
                          bindMissionKindEditorModalEvents();
                          toggleMissionAIPanel(false);
                      });

                    function shouldRestoreSavedMarkdown(currentHtml) {
                        if (lastVditorMarkdown === null) return false;
                        var currentNormalized = normalizeEditorContent(currentHtml);
                        var savedNormalized = normalizeEditorContent(lastVditorHtml);
                        return currentNormalized === '' || currentNormalized === savedNormalized;
                    }

                    function autoSelectInitialEditor() {
                        var selector = document.getElementById('editorSelector');
                        var ta = document.getElementsByName('textareaItem')[0];
                        if (!selector || !ta) return;
                        if (isLikelyMarkdown(ta.value)) {
                            selector.value = 'vditor';
                            switchEditor('vditor');
                        }
                    }

                    function initWangEditor() {
                        if (wangEditorObj) return;
                        const { createEditor, createToolbar } = window.wangEditor;
                        const ta = document.getElementsByName('textareaItem')[0];

                        wangEditorObj = createEditor({
                            selector: '#wangeditor-text',
                            html: kindEditorObj ? kindEditorObj.html() : (ta ? ta.value : ''),
                            config: {
                                placeholder: '请输入内容...',
                                MENU_CONF: {
                                    uploadImage: {
                                        server: upjs,
                                        customInsert(res, insertFn) {
                                            if (res.error === 0) {
                                                insertFn(res.url);
                                            } else {
                                                showToast(res.message || '图片上传失败', 'error');
                                            }
                                        }
                                    },
                                    uploadAttachment: {
                                        server: upjs,
                                        customInsert(res, insertFn) {
                                            if (res.error === 0) {
                                                if (wangEditorObj) {
                                                    LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                                }
                                            } else {
                                                showToast(res.message || '附件上传失败', 'error');
                                            }
                                        }
                                    },
                                    uploadFile: {
                                        server: upjs,
                                        customInsert(res, insertFn) {
                                            if (res.error === 0) {
                                                if (wangEditorObj) {
                                                    LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                                }
                                            } else {
                                                showToast(res.message || '文件上传失败', 'error');
                                            }
                                        }
                                    }
                                }
                            }
                        });

                        createToolbar({
                            editor: wangEditorObj,
                            selector: '#wangeditor-toolbar',
                            config: {}
                        });
                    }

                    let pendingVditorHtml = null;
                    let vditorReady = false;

                    function safeHtml2Md(html) {
                        try {
                            if (vditorObj && vditorObj.vditor && vditorObj.vditor.lute) {
                                return vditorObj.vditor.lute.HTML2Md(html);
                            }
                            var l = Lute.New();
                            return l.HTML2Md(html);
                        } catch (e) {
                            return html;
                        }
                    }

                    function initVditor() {
                        if (vditorObj) return;
                        const ta = document.getElementsByName('textareaItem')[0];
                        let initialContent = getPreferredVditorValue(lastVditorMarkdown !== null ? lastVditorMarkdown : (ta ? ta.value : ''));

                        vditorObj = new Vditor('vditor-container', {
                            height: 400,
                            width: '100%',
                            mode: 'ir',
                            upload: {
                                handler: function (files) {
                                    LearnSiteEditorUploadHelper.handleVditorUpload(vditorObj, upjs, files);
                                }
                            },
                            preview: {
                                mode: 'both'
                            },
                            cache: {
                                enable: false
                            },
                            after: () => {
                                vditorReady = true;
                                let contentToSet = pendingVditorHtml !== null ? getPreferredVditorValue(pendingVditorHtml) : initialContent;
                                vditorObj.setValue(contentToSet || '');
                                rememberVditorState();
                                pendingVditorHtml = null;
                                window.setTimeout(attachVditorPasteHandler, 0);
                            }
                        });
                    }

                    function switchEditor(type) {
                        currentEditor = type;
                        updateVditorPasteControls(type);
                        var kindContainer = document.querySelector('.ke-container');
                        var wangContainer = document.getElementById('wangeditor-wrap');
                        var vditorContainer = document.getElementById('vditor-wrap');

                        var currentHtml = '';
                        if (kindContainer && kindContainer.style.display !== 'none' && kindEditorObj) {
                            currentHtml = kindEditorObj.html();
                        } else if (wangContainer && wangContainer.style.display !== 'none' && wangEditorObj) {
                            currentHtml = wangEditorObj.getHtml();
                        } else if (vditorContainer && vditorContainer.style.display !== 'none' && vditorObj) {
                            rememberVditorState();
                            currentHtml = lastVditorHtml;
                        }

                        if (kindContainer) kindContainer.style.display = 'none';
                        if (wangContainer) wangContainer.style.display = 'none';
                        if (vditorContainer) vditorContainer.style.display = 'none';

                        if (type === 'kindeditor') {
                            if (kindContainer) kindContainer.style.display = 'block';
                            if (kindEditorObj && currentHtml) kindEditorObj.html(currentHtml);
                        } else if (type === 'wangeditor') {
                            if (wangContainer) {
                                wangContainer.style.display = 'block';
                            }
                            initWangEditor();
                            if (wangEditorObj && currentHtml) {
                                wangEditorObj.setHtml(currentHtml);
                            }
                        } else if (type === 'vditor') {
                            if (vditorContainer) {
                                vditorContainer.style.display = 'block';
                            }
                            var vditorContent = shouldRestoreSavedMarkdown(currentHtml) ? lastVditorMarkdown : getPreferredVditorValue(currentHtml);
                            if (!vditorObj) {
                                pendingVditorHtml = vditorContent;
                                initVditor();
                            } else if (vditorReady) {
                                vditorObj.setValue(vditorContent || '');
                                rememberVditorState();
                                window.setTimeout(attachVditorPasteHandler, 0);
                            } else {
                                pendingVditorHtml = vditorContent;
                            }
                        }
                    }

                    function syncContent() {
                        var ta = document.getElementsByName('textareaItem')[0];
                        var payload = document.getElementById('editorContentPayload');
                        if (!ta) {
                            return true;
                        }

                        var content = '';
                        if (currentEditor === 'kindeditor') {
                            if (kindEditorObj) {
                                kindEditorObj.sync();
                                content = kindEditorObj.html() || '';
                            }
                        } else if (currentEditor === 'wangeditor') {
                            if (wangEditorObj) {
                                content = wangEditorObj.getHtml() || '';
                            }
                        } else if (currentEditor === 'vditor') {
                            if (vditorObj) {
                                var liveTextarea = getVditorTextarea();
                                rememberVditorState();
                                content = lastVditorMarkdown || vditorObj.getValue() || ((liveTextarea && liveTextarea.value) ? liveTextarea.value : '') || vditorObj.getHTML() || '';
                            }
                        }

                        ta.value = content;
                        if (payload) {
                            payload.value = content;
                        }
                        return true;
                    }

function setAIProgress(percent, text, note) {
                        var progressWrap = document.getElementById('ai-progress-wrap');
                        var progressBar = document.getElementById('ai-progress-bar');
                        var progressText = document.getElementById('ai-progress-text');
                        var progressPercent = document.getElementById('ai-progress-percent');
                        var progressNote = document.getElementById('ai-progress-note');

                        progressWrap.style.display = 'block';
                        progressBar.style.width = percent + '%';
                        progressText.innerText = text;
                        progressPercent.innerText = percent + '%';
                        progressNote.innerText = note || '';
                    }

                    function resetAIProgress() {
                        var progressWrap = document.getElementById('ai-progress-wrap');
                        var progressBar = document.getElementById('ai-progress-bar');
                        var progressText = document.getElementById('ai-progress-text');
                        var progressPercent = document.getElementById('ai-progress-percent');
                        var progressNote = document.getElementById('ai-progress-note');

                        progressWrap.style.display = 'none';
                        progressBar.style.width = '0%';
                        progressText.innerText = '准备生成';
                        progressPercent.innerText = '0%';
                        progressNote.innerText = '输入提示词后，系统会调用当前默认 AI Provider 生成教学内容。';
                    }

                    function generateAIContent() {
                        var prompt = document.getElementById('ai-prompt').value.trim();
                        if (!prompt) {
                            showToast('请输入提示词', 'info');
                            return;
                        }
                        
                        var btn = document.getElementById('ai-generate-btn');
                        var btnText = document.getElementById('ai-btn-text');
                        var loading = document.getElementById('ai-loading');
                        var resultArea = document.getElementById('ai-result');
                        
                        btn.disabled = true;
                        btnText.innerText = '正在生成...';
                        loading.style.display = 'block';
                        resultArea.innerHTML = '<span style="color:#64748b;">生成中，结果完成后会显示在这里。</span>';
                        setAIProgress(10, '正在提交请求', '已将教学内容需求发送到 AI 服务，请稍候。');
                        
                        var xhr = new XMLHttpRequest();
                        xhr.timeout = 125000;
                        xhr.open("POST", "aiprovider_api.ashx", true);
                        xhr.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
                        xhr.onreadystatechange = function() {
                            if (xhr.readyState === 2) {
                                setAIProgress(45, '服务端处理中', '请求已送达，AI 正在分析提示词并生成内容。');
                                return;
                            }

                            if (xhr.readyState === 3) {
                                setAIProgress(75, '正在整理结果', '已收到返回数据，正在整理生成结果。');
                                return;
                            }

                            if (xhr.readyState === 4) {
                                btn.disabled = false;
                                btnText.innerText = '生成内容';
                                loading.style.display = 'none';
                                
                                if (xhr.status === 200) {
                                    try {
                                        var res = JSON.parse(xhr.responseText);
                                        if (res.success) {
                                            var text = res.data;
                                            resultArea.innerText = text;
                                            setAIProgress(100, '生成完成', 'AI 教学助手已返回内容，可复制或一键插入编辑器。');
                                            showToast('AI 内容生成完成', 'success');
                                        } else {
                                            resultArea.innerHTML = '';
                                            setAIProgress(100, '生成失败', 'AI Provider 已返回错误，请检查默认模型配置或稍后重试。');
                                            showToast(res.msg || '生成失败', 'error');
                                        }
                                    } catch (e) {
                                            resultArea.innerHTML = '';
                                            setAIProgress(100, '解析失败', '已收到响应，但结果格式不符合预期。');
                                        showToast('解析响应失败', 'error');
                                    }
                                } else {
                                    resultArea.innerHTML = '';
                                    setAIProgress(100, '请求失败', '接口请求未成功完成，请检查网络或服务端状态。');
                                    showToast('请求失败，状态码：' + xhr.status, 'error');
                                }
                            }
                        };
                        xhr.onerror = function() {
                            btn.disabled = false;
                            btnText.innerText = '生成内容';
                            loading.style.display = 'none';
                            resultArea.innerHTML = '';
                            setAIProgress(100, '网络异常', '未能连接到 AI Provider 接口，请检查网络或服务器配置。');
                            showToast('网络异常，无法连接 AI 接口', 'error');
                        };
                        xhr.ontimeout = function() {
                            btn.disabled = false;
                            btnText.innerText = '生成内容';
                            loading.style.display = 'none';
                            resultArea.innerHTML = '';
                            setAIProgress(100, '请求超时', 'AI 生成超过 125 秒未返回，可能是模型响应较慢、提示词较长或服务端繁忙。');
                            showToast('请求超时，请稍后重试', 'error');
                        };
                        xhr.send("action=chat&prompt=" + encodeURIComponent(prompt));
                    }
                    
                    function copyAIContent() {
                        var resultArea = document.getElementById('ai-result');
                        var text = resultArea.innerText;
                        if (!text || text.indexOf('生成中，结果完成后会显示在这里。') !== -1 || text.indexOf('错误：') === 0 || text.indexOf('请求失败') === 0 || text.indexOf('网络异常') === 0 || text.indexOf('请求超时') === 0 || text.indexOf('解析响应失败') === 0) {
                            showToast('没有可复制的内容', 'info');
                            return;
                        }
                        
                        navigator.clipboard.writeText(text).then(function() {
                            showToast('已复制到剪贴板', 'success');
                        }, function(err) {
                            showToast('复制失败: ' + err, 'error');
                        });
                    }
                    
                    function formatTextToHtml(text) {
                        return text.replace(/\n/g, '<br/>');
                    }
                    
                    function insertAIContent() {
                        var resultArea = document.getElementById('ai-result');
                        var text = resultArea.innerText;
                        if (!text || text.indexOf('生成中，结果完成后会显示在这里。') !== -1 || text.indexOf('错误：') === 0 || text.indexOf('请求失败') === 0 || text.indexOf('网络异常') === 0 || text.indexOf('请求超时') === 0 || text.indexOf('解析响应失败') === 0) {
                            showToast('没有可插入的内容', 'info');
                            return;
                        }
                        
                        if (currentEditor === 'kindeditor') {
                            if (kindEditorObj) {
                                kindEditorObj.insertHtml(formatTextToHtml(text));
                            }
                        } else if (currentEditor === 'wangeditor') {
                            if (wangEditorObj) {
                                // WangEditor V5
                                wangEditorObj.dangerouslyInsertHtml(formatTextToHtml(text));
                            }
                        } else if (currentEditor === 'vditor') {
                            if (vditorObj) {
                                vditorObj.insertValue(text);
                            }
                        }
                        showToast('已成功插入到编辑器', 'success');
                    }
