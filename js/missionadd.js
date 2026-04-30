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
                    var missionKindEditorModes = {
                        file: {
                            title: '插入文件',
                            desc: '上传文件或填写链接后，会直接插入到当前 KindEditor 光标位置。',
                            footNote: '文件模式继续复用现有 KindEditor 上传后端 upload_json.aspx。',
                            confirmText: '确认插入文件'
                        },
                        image: {
                            title: '插入图片',
                            desc: '上传图片或填写链接后，会把图片节点插入当前 KindEditor 光标位置。',
                            footNote: '图片模式继续复用现有 KindEditor 上传后端 upload_json.aspx 的 dir=image 契约。',
                            confirmText: '确认插入图片'
                        },
                        flash: {
                            title: '插入 Flash',
                            desc: '上传 swf 或填写已有 Flash 链接后，会生成 KindEditor 兼容的 Flash 占位节点。',
                            footNote: 'Flash 模式继续复用现有 KindEditor 上传后端 upload_json.aspx 的 dir=flash 契约。',
                            confirmText: '确认插入 Flash'
                        },
                        video: {
                            title: '插入 web 视频',
                            desc: '填写 web 视频地址并确认后，会把嵌入片段写回当前 KindEditor 内容。',
                            footNote: '视频模式只校验并插入当前教师填写的 web 视频地址，不改动其它编辑器。',
                            confirmText: '确认插入视频'
                        },
                        freemind: {
                            title: '插入思维导图',
                            desc: '上传 FreeMind 文件或填写链接后，会生成当前页面既有的思维导图嵌入片段。',
                            footNote: '思维导图模式继续复用现有 KindEditor 上传后端 upload_json.aspx 的 dir=freemind 契约。',
                            confirmText: '确认插入思维导图'
                        }
                    };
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

                    function normalizeMissionUrl(url) {
                        return (url || '').replace(/^\s+|\s+$/g, '');
                    }

                    function parseMissionDimension(value) {
                        return String(value || '').replace(/\D/g, '');
                    }

                    function setMissionKindEditorGenericStatus(fieldId, message, type, defaultMessage) {
                        var status = getMissionKindEditorField(fieldId);
                        if (!status) {
                            return;
                        }

                        status.className = 'mission-kindeditor-modal__status';
                        if (type) {
                            status.className += ' is-' + type;
                        }
                        status.textContent = message || defaultMessage || '';
                    }

                    function isHttpUrl(url) {
                        return /^https?:\/\//i.test(url || '');
                    }

                    function isMissionKindEditorInvalidUrl(url) {
                        return !url || /[<>"]/.test(url);
                    }

                    function formatMissionKindEditorUploadUrl(url) {
                        if (!url || !window.KindEditor || typeof window.KindEditor.formatUrl !== 'function') {
                            return normalizeMissionUrl(url);
                        }

                        return window.KindEditor.formatUrl(url, 'absolute');
                    }

                    function isMissionKindEditorAcceptedUrl(url) {
                        var normalizedUrl = normalizeMissionUrl(url);
                        return normalizedUrl !== 'http://' && !isMissionKindEditorInvalidUrl(normalizedUrl);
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

                    function updateMissionKindEditorImagePreview() {
                        var preview = getMissionKindEditorField('MissionKindEditorImagePreview');
                        var url = normalizeMissionUrl((getMissionKindEditorField('MissionKindEditorImageUrl') || {}).value || '');
                        var title = (getMissionKindEditorField('MissionKindEditorImageTitle') || {}).value || '';
                        var width = parseMissionDimension((getMissionKindEditorField('MissionKindEditorImageWidth') || {}).value || '');
                        var height = parseMissionDimension((getMissionKindEditorField('MissionKindEditorImageHeight') || {}).value || '');
                        var align = (getMissionKindEditorField('MissionKindEditorImageAlign') || {}).value || '';
                        var safeUrl;
                        var safeTitle;
                        var attrs = [];

                        if (!preview) {
                            return;
                        }

                        if (!url) {
                            preview.innerHTML = '上传后会在这里显示将要插入编辑器的图片预览。';
                            return;
                        }

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            preview.textContent = '请输入有效的图片地址。';
                            return;
                        }

                        safeUrl = escapeHtml(url);
                        safeTitle = escapeHtml(title || getMissionKindEditorFileTitle(url) || '图片');
                        if (width) {
                            attrs.push(' width="' + escapeHtml(width) + '"');
                        }
                        if (height) {
                            attrs.push(' height="' + escapeHtml(height) + '"');
                        }
                        if (align) {
                            attrs.push(' align="' + escapeHtml(align) + '"');
                        }
                        preview.innerHTML = '<img src="' + safeUrl + '" data-ke-src="' + safeUrl + '" alt="' + safeTitle + '" title="' + safeTitle + '"' + attrs.join('') + ' />';
                    }

                    function buildMissionFlashHtml(url, width, height) {
                        return KindEditor.mediaImg('../kindeditor/themes/common/blank.gif', {
                            src: url,
                            type: KindEditor.mediaType('.swf'),
                            width: width,
                            height: height,
                            quality: 'high'
                        });
                    }

                    function updateMissionKindEditorFlashPreview() {
                        var preview = getMissionKindEditorField('MissionKindEditorFlashPreview');
                        var url = normalizeMissionUrl((getMissionKindEditorField('MissionKindEditorFlashUrl') || {}).value || '');
                        var width = parseMissionDimension((getMissionKindEditorField('MissionKindEditorFlashWidth') || {}).value || '550');
                        var height = parseMissionDimension((getMissionKindEditorField('MissionKindEditorFlashHeight') || {}).value || '400');

                        if (!preview) {
                            return;
                        }

                        if (!url) {
                            preview.innerHTML = '填写 Flash 地址后，会在这里展示将写入编辑器的占位信息。';
                            return;
                        }

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            preview.textContent = '请输入有效的 Flash 地址。';
                            return;
                        }

                        preview.innerHTML = '<div class="mission-kindeditor-modal__embed-placeholder"><strong>Flash</strong><span>' + escapeHtml(url) + '</span><span>' + escapeHtml(width || '550') + ' x ' + escapeHtml(height || '400') + '</span></div>';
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

                    function buildMissionFreemindHtml(url, height) {
                        var today = new Date();
                        var uniqueId = 'PlayerMind' + today.getTime() + String(Math.floor(Math.random() * 1000));
                        var safeUrl = escapeHtml(url);
                        var safeHeight = escapeHtml(height || '500');
                        var srcjs = '../Plugins/freemind/flashobject.js';

                        return [
                            '<div id="' + uniqueId + '" style="margin: auto; background:#666666;height:' + safeHeight + 'px">FreeMind </br>\r\n',
                            '<script type="text/javascript" src="' + srcjs + '"><\/script>\r\n',
                            '<script type="text/javascript">\r\n',
                            '  var fo = new FlashObject("../Plugins/freemind/visorFreemind.swf", "visorFreeMind", "100%", "' + safeHeight + '", 6, "#9999ff");\r\n',
                            '  fo.addParam("quality", "high");\r\n',
                            '  fo.addParam("bgcolor", "#ffffff");\r\n',
                            '  fo.addVariable("openUrl", "_blank");\r\n',
                            '  fo.addVariable("initLoadFile", "' + safeUrl + '");\r\n',
                            '  fo.addVariable("startCollapsedToLevel","5");\r\n',
                            '  fo.write("' + uniqueId + '");\r\n',
                            '<\/script>\r\n',
                            '</div><br/>\r\n'
                        ].join('');
                    }

                    function updateMissionKindEditorFreemindPreview() {
                        var preview = getMissionKindEditorField('MissionKindEditorFreemindPreview');
                        var url = normalizeMissionUrl((getMissionKindEditorField('MissionKindEditorFreemindUrl') || {}).value || '');
                        var height = parseMissionDimension((getMissionKindEditorField('MissionKindEditorFreemindHeight') || {}).value || '500');

                        if (!preview) {
                            return;
                        }

                        if (!url) {
                            preview.innerHTML = '填写思维导图地址后，会在这里展示将写入编辑器的嵌入信息。';
                            return;
                        }

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            preview.textContent = '请输入有效的思维导图地址。';
                            return;
                        }

                        preview.innerHTML = '<div class="mission-kindeditor-modal__embed-placeholder"><strong>FreeMind</strong><span>' + escapeHtml(url) + '</span><span>高度 ' + escapeHtml(height || '500') + ' px</span></div>';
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

                    function resetMissionKindEditorImageFields() {
                        var url = getMissionKindEditorField('MissionKindEditorImageUrl');
                        var title = getMissionKindEditorField('MissionKindEditorImageTitle');
                        var width = getMissionKindEditorField('MissionKindEditorImageWidth');
                        var height = getMissionKindEditorField('MissionKindEditorImageHeight');
                        var align = getMissionKindEditorField('MissionKindEditorImageAlign');
                        var upload = getMissionKindEditorField('MissionKindEditorImageUpload');

                        if (url) {
                            url.value = '';
                        }
                        if (title) {
                            title.value = '';
                        }
                        if (width) {
                            width.value = '';
                        }
                        if (height) {
                            height.value = '';
                        }
                        if (align) {
                            align.value = '';
                        }
                        if (upload) {
                            upload.value = '';
                        }

                        setMissionKindEditorGenericStatus('MissionKindEditorImageStatus', '', '', '可直接输入已有图片链接，或选择本地图片上传。');
                        updateMissionKindEditorImagePreview();
                    }

                    function resetMissionKindEditorFlashFields() {
                        var url = getMissionKindEditorField('MissionKindEditorFlashUrl');
                        var width = getMissionKindEditorField('MissionKindEditorFlashWidth');
                        var height = getMissionKindEditorField('MissionKindEditorFlashHeight');
                        var upload = getMissionKindEditorField('MissionKindEditorFlashUpload');

                        if (url) {
                            url.value = '';
                        }
                        if (width) {
                            width.value = '550';
                        }
                        if (height) {
                            height.value = '400';
                        }
                        if (upload) {
                            upload.value = '';
                        }

                        setMissionKindEditorGenericStatus('MissionKindEditorFlashStatus', '', '', '可直接输入已有 swf 链接，或上传本地 Flash 文件。');
                        updateMissionKindEditorFlashPreview();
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

                    function resetMissionKindEditorFreemindFields() {
                        var url = getMissionKindEditorField('MissionKindEditorFreemindUrl');
                        var height = getMissionKindEditorField('MissionKindEditorFreemindHeight');
                        var upload = getMissionKindEditorField('MissionKindEditorFreemindUpload');

                        if (url) {
                            url.value = '';
                        }
                        if (height) {
                            height.value = '500';
                        }
                        if (upload) {
                            upload.value = '';
                        }

                        setMissionKindEditorGenericStatus('MissionKindEditorFreemindStatus', '', '', '可直接输入已有思维导图链接，或上传本地导图文件。');
                        updateMissionKindEditorFreemindPreview();
                    }

                    function setMissionKindEditorModalMode(mode) {
                        var modal = getMissionKindEditorModal();
                        var normalizedMode = missionKindEditorModes[mode] ? mode : 'file';
                        var modeConfig = missionKindEditorModes[normalizedMode];
                        var panels = {
                            file: getMissionKindEditorField('MissionKindEditorFilePanel'),
                            image: getMissionKindEditorField('MissionKindEditorImagePanel'),
                            flash: getMissionKindEditorField('MissionKindEditorFlashPanel'),
                            video: getMissionKindEditorField('MissionKindEditorVideoPanel'),
                            freemind: getMissionKindEditorField('MissionKindEditorFreemindPanel')
                        };
                        var tabs = {
                            file: getMissionKindEditorField('MissionKindEditorFileTab'),
                            image: getMissionKindEditorField('MissionKindEditorImageTab'),
                            flash: getMissionKindEditorField('MissionKindEditorFlashTab'),
                            video: getMissionKindEditorField('MissionKindEditorVideoTab'),
                            freemind: getMissionKindEditorField('MissionKindEditorFreemindTab')
                        };
                        var title = getMissionKindEditorField('MissionKindEditorModalTitle');
                        var desc = getMissionKindEditorField('MissionKindEditorModalDesc');
                        var footNote = getMissionKindEditorField('MissionKindEditorModalFootNote');
                        var confirm = getMissionKindEditorField('MissionKindEditorModalConfirm');
                        var key;

                        missionKindEditorModalState.mode = normalizedMode;

                        if (modal) {
                            modal.setAttribute('data-mode', missionKindEditorModalState.mode);
                        }

                        for (key in panels) {
                            if (panels[key]) {
                                panels[key].hidden = key !== normalizedMode;
                                panels[key].className = 'mission-kindeditor-modal__panel' + (key === normalizedMode ? ' is-active' : '');
                            }
                            if (tabs[key]) {
                                tabs[key].className = 'mission-kindeditor-modal__tab' + (key === normalizedMode ? ' is-active' : '');
                                tabs[key].setAttribute('aria-selected', key === normalizedMode ? 'true' : 'false');
                            }
                        }

                        if (title) {
                            title.textContent = modeConfig.title;
                        }

                        if (desc) {
                            desc.textContent = modeConfig.desc;
                        }

                        if (footNote) {
                            footNote.textContent = modeConfig.footNote;
                        }

                        if (confirm) {
                            confirm.textContent = modeConfig.confirmText;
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
                        } else if (missionKindEditorModalState.mode === 'image') {
                            resetMissionKindEditorImageFields();
                            target = getMissionKindEditorField('MissionKindEditorImageUrl');
                        } else if (missionKindEditorModalState.mode === 'flash') {
                            resetMissionKindEditorFlashFields();
                            target = getMissionKindEditorField('MissionKindEditorFlashUrl');
                        } else if (missionKindEditorModalState.mode === 'video') {
                            resetMissionKindEditorVideoFields();
                            target = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        } else {
                            resetMissionKindEditorFreemindFields();
                            target = getMissionKindEditorField('MissionKindEditorFreemindUrl');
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

                    function insertImageIntoKindEditor(url, title, width, height, align) {
                        var normalizedTitle = title || getMissionKindEditorFileTitle(url) || '图片';
                        var attrs = [];

                        attrs.push(' src="' + escapeHtml(url) + '"');
                        attrs.push(' data-ke-src="' + escapeHtml(url) + '"');
                        attrs.push(' alt="' + escapeHtml(normalizedTitle) + '"');
                        attrs.push(' title="' + escapeHtml(normalizedTitle) + '"');
                        if (width) {
                            attrs.push(' width="' + escapeHtml(width) + '"');
                        }
                        if (height) {
                            attrs.push(' height="' + escapeHtml(height) + '"');
                        }
                        if (align) {
                            attrs.push(' align="' + escapeHtml(align) + '"');
                        }

                        return insertHtmlIntoKindEditor('<img' + attrs.join('') + ' />');
                    }

                    function submitMissionKindEditorFile() {
                        var urlField = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var titleField = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var url = (urlField && urlField.value ? urlField.value : '').replace(/^\s+|\s+$/g, '');
                        var title = (titleField && titleField.value ? titleField.value : '').replace(/^\s+|\s+$/g, '');
                        var html;

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            setMissionKindEditorStatus('请输入有效的文件链接。', 'error');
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

                    function submitMissionKindEditorImage() {
                        var urlField = getMissionKindEditorField('MissionKindEditorImageUrl');
                        var titleField = getMissionKindEditorField('MissionKindEditorImageTitle');
                        var widthField = getMissionKindEditorField('MissionKindEditorImageWidth');
                        var heightField = getMissionKindEditorField('MissionKindEditorImageHeight');
                        var alignField = getMissionKindEditorField('MissionKindEditorImageAlign');
                        var url = normalizeMissionUrl(urlField && urlField.value ? urlField.value : '');
                        var title = normalizeMissionUrl(titleField && titleField.value ? titleField.value : '');
                        var width = parseMissionDimension(widthField && widthField.value ? widthField.value : '');
                        var height = parseMissionDimension(heightField && heightField.value ? heightField.value : '');
                        var align = alignField && alignField.value ? alignField.value : '';
                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            setMissionKindEditorGenericStatus('MissionKindEditorImageStatus', '请输入有效的图片链接。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        if (widthField && widthField.value && !width) {
                            setMissionKindEditorGenericStatus('MissionKindEditorImageStatus', '图片宽度必须为数字。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
                            widthField.focus();
                            return false;
                        }

                        if (heightField && heightField.value && !height) {
                            setMissionKindEditorGenericStatus('MissionKindEditorImageStatus', '图片高度必须为数字。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
                            heightField.focus();
                            return false;
                        }

                        title = title || getMissionKindEditorFileTitle(url) || '图片';
                        if (titleField) {
                            titleField.value = title;
                        }

                        if (insertImageIntoKindEditor(url, title, width, height, align)) {
                            showToast('图片已插入 KindEditor', 'success');
                        }
                        return false;
                    }

                    function submitMissionKindEditorFlash() {
                        var urlField = getMissionKindEditorField('MissionKindEditorFlashUrl');
                        var widthField = getMissionKindEditorField('MissionKindEditorFlashWidth');
                        var heightField = getMissionKindEditorField('MissionKindEditorFlashHeight');
                        var url = normalizeMissionUrl(urlField && urlField.value ? urlField.value : '');
                        var width = parseMissionDimension(widthField && widthField.value ? widthField.value : '550');
                        var height = parseMissionDimension(heightField && heightField.value ? heightField.value : '400');
                        var html;

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            setMissionKindEditorGenericStatus('MissionKindEditorFlashStatus', '请输入有效的 Flash 链接。', 'error', '可直接输入已有 swf 链接，或上传本地 Flash 文件。');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        if (!width) {
                            setMissionKindEditorGenericStatus('MissionKindEditorFlashStatus', 'Flash 宽度必须为数字。', 'error', '可直接输入已有 swf 链接，或上传本地 Flash 文件。');
                            if (widthField) {
                                widthField.focus();
                            }
                            return false;
                        }

                        if (!height) {
                            setMissionKindEditorGenericStatus('MissionKindEditorFlashStatus', 'Flash 高度必须为数字。', 'error', '可直接输入已有 swf 链接，或上传本地 Flash 文件。');
                            if (heightField) {
                                heightField.focus();
                            }
                            return false;
                        }

                        html = buildMissionFlashHtml(url, width, height);
                        if (insertHtmlIntoKindEditor(html)) {
                            showToast('Flash 已插入 KindEditor', 'success');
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

                    function submitMissionKindEditorFreemind() {
                        var urlField = getMissionKindEditorField('MissionKindEditorFreemindUrl');
                        var heightField = getMissionKindEditorField('MissionKindEditorFreemindHeight');
                        var url = normalizeMissionUrl(urlField && urlField.value ? urlField.value : '');
                        var height = parseMissionDimension(heightField && heightField.value ? heightField.value : '500');
                        var html;

                        if (!isMissionKindEditorAcceptedUrl(url)) {
                            setMissionKindEditorGenericStatus('MissionKindEditorFreemindStatus', '请输入有效的思维导图链接。', 'error', '可直接输入已有思维导图链接，或上传本地导图文件。');
                            if (urlField) {
                                urlField.focus();
                            }
                            return false;
                        }

                        if (!height) {
                            setMissionKindEditorGenericStatus('MissionKindEditorFreemindStatus', '思维导图高度必须为数字。', 'error', '可直接输入已有思维导图链接，或上传本地导图文件。');
                            if (heightField) {
                                heightField.focus();
                            }
                            return false;
                        }

                        html = buildMissionFreemindHtml(url, height);
                        if (insertHtmlIntoKindEditor(html)) {
                            showToast('思维导图已插入 KindEditor', 'success');
                        }
                        return false;
                    }

                    function uploadMissionKindEditorAsset(file, mode) {
                        var configMap = {
                            file: {
                                urlFieldId: 'MissionKindEditorFileUrl',
                                titleFieldId: 'MissionKindEditorFileTitle',
                                statusFieldId: 'MissionKindEditorFileStatus',
                                previewFn: updateMissionKindEditorFilePreview,
                                dir: 'file',
                                uploadingMessage: '正在上传文件，请稍候...',
                                successMessage: '文件上传成功，确认后会把链接写入 KindEditor。',
                                defaultMessage: '可直接输入已有文件链接，或选择本地文件上传。'
                            },
                            image: {
                                urlFieldId: 'MissionKindEditorImageUrl',
                                titleFieldId: 'MissionKindEditorImageTitle',
                                statusFieldId: 'MissionKindEditorImageStatus',
                                previewFn: updateMissionKindEditorImagePreview,
                                dir: 'image',
                                uploadingMessage: '正在上传图片，请稍候...',
                                successMessage: '图片上传成功，确认后会把图片插入 KindEditor。',
                                defaultMessage: '可直接输入已有图片链接，或选择本地图片上传。'
                            },
                            flash: {
                                urlFieldId: 'MissionKindEditorFlashUrl',
                                titleFieldId: '',
                                statusFieldId: 'MissionKindEditorFlashStatus',
                                previewFn: updateMissionKindEditorFlashPreview,
                                dir: 'flash',
                                uploadingMessage: '正在上传 Flash，请稍候...',
                                successMessage: 'Flash 上传成功，确认后会把占位节点写入 KindEditor。',
                                defaultMessage: '可直接输入已有 swf 链接，或上传本地 Flash 文件。'
                            },
                            freemind: {
                                urlFieldId: 'MissionKindEditorFreemindUrl',
                                titleFieldId: '',
                                statusFieldId: 'MissionKindEditorFreemindStatus',
                                previewFn: updateMissionKindEditorFreemindPreview,
                                dir: 'freemind',
                                uploadingMessage: '正在上传思维导图，请稍候...',
                                successMessage: '思维导图上传成功，确认后会把嵌入片段写入 KindEditor。',
                                defaultMessage: '可直接输入已有思维导图链接，或上传本地导图文件。'
                            }
                        };
                        var config = configMap[mode || 'file'];
                        var fileUrlField = getMissionKindEditorField(config.urlFieldId);
                        var fileTitleField = config.titleFieldId ? getMissionKindEditorField(config.titleFieldId) : null;
                        var imageWidthField = getMissionKindEditorField('MissionKindEditorImageWidth');
                        var imageHeightField = getMissionKindEditorField('MissionKindEditorImageHeight');
                        var imageAlignField = getMissionKindEditorField('MissionKindEditorImageAlign');
                        var uploadUrl = appendQueryParam(upjs, 'dir=' + config.dir);

                        if (!file) {
                            return;
                        }

                        if (missionKindEditorModalState.isUploading) {
                            return;
                        }

                        missionKindEditorModalState.isUploading = true;
                        setMissionKindEditorGenericStatus(config.statusFieldId, config.uploadingMessage, 'info', config.defaultMessage);

                        LearnSiteEditorUploadHelper.uploadToKindEditor(uploadUrl, file, function (res) {
                            var uploadedUrl;
                            missionKindEditorModalState.isUploading = false;
                            if (res && res.error === 0 && res.url) {
                                uploadedUrl = formatMissionKindEditorUploadUrl(res.url);
                                if (fileUrlField) {
                                    fileUrlField.value = uploadedUrl;
                                }
                                if (fileTitleField && !fileTitleField.value) {
                                    fileTitleField.value = res.filename || res.title || file.name || getMissionKindEditorFileTitle(uploadedUrl);
                                }
                                if (mode === 'image') {
                                    if (fileTitleField && res.title) {
                                        fileTitleField.value = res.title;
                                    }
                                    if (imageWidthField && res.width) {
                                        imageWidthField.value = parseMissionDimension(res.width);
                                    }
                                    if (imageHeightField && res.height) {
                                        imageHeightField.value = parseMissionDimension(res.height);
                                    }
                                    if (imageAlignField && res.align) {
                                        imageAlignField.value = res.align;
                                    }
                                }
                                setMissionKindEditorGenericStatus(config.statusFieldId, config.successMessage, 'success', config.defaultMessage);
                                config.previewFn();
                                if (mode === 'image') {
                                    if (insertImageIntoKindEditor(
                                        uploadedUrl,
                                        (fileTitleField && fileTitleField.value) || res.title || '',
                                        parseMissionDimension((res && res.width) || (imageWidthField && imageWidthField.value) || ''),
                                        parseMissionDimension((res && res.height) || (imageHeightField && imageHeightField.value) || ''),
                                        (res && res.align) || (imageAlignField && imageAlignField.value) || ''
                                    )) {
                                        showToast('图片上传成功并已插入 KindEditor', 'success');
                                    }
                                    return;
                                }
                            } else {
                                setMissionKindEditorGenericStatus(config.statusFieldId, (res && res.message) || '上传失败，请重试。', 'error', config.defaultMessage);
                            }
                        });
                    }

                    function uploadMissionKindEditorFile(file) {
                        uploadMissionKindEditorAsset(file, 'file');
                    }

                    function uploadMissionKindEditorImage(file) {
                        uploadMissionKindEditorAsset(file, 'image');
                    }

                    function uploadMissionKindEditorFlash(file) {
                        uploadMissionKindEditorAsset(file, 'flash');
                    }

                    function uploadMissionKindEditorFreemind(file) {
                        uploadMissionKindEditorAsset(file, 'freemind');
                    }

                    function bindMissionKindEditorModalEvents() {
                        var modal = getMissionKindEditorModal();
                        var closeButton = getMissionKindEditorField('MissionKindEditorModalClose');
                        var cancelButton = getMissionKindEditorField('MissionKindEditorModalCancel');
                        var confirmButton = getMissionKindEditorField('MissionKindEditorModalConfirm');
                        var modeTabs = {
                            file: getMissionKindEditorField('MissionKindEditorFileTab'),
                            image: getMissionKindEditorField('MissionKindEditorImageTab'),
                            flash: getMissionKindEditorField('MissionKindEditorFlashTab'),
                            video: getMissionKindEditorField('MissionKindEditorVideoTab'),
                            freemind: getMissionKindEditorField('MissionKindEditorFreemindTab')
                        };
                        var fileUrl = getMissionKindEditorField('MissionKindEditorFileUrl');
                        var fileTitle = getMissionKindEditorField('MissionKindEditorFileTitle');
                        var fileUpload = getMissionKindEditorField('MissionKindEditorFileUpload');
                        var imageUrl = getMissionKindEditorField('MissionKindEditorImageUrl');
                        var imageTitle = getMissionKindEditorField('MissionKindEditorImageTitle');
                        var imageWidth = getMissionKindEditorField('MissionKindEditorImageWidth');
                        var imageHeight = getMissionKindEditorField('MissionKindEditorImageHeight');
                        var imageAlign = getMissionKindEditorField('MissionKindEditorImageAlign');
                        var imageUpload = getMissionKindEditorField('MissionKindEditorImageUpload');
                        var flashUrl = getMissionKindEditorField('MissionKindEditorFlashUrl');
                        var flashWidth = getMissionKindEditorField('MissionKindEditorFlashWidth');
                        var flashHeight = getMissionKindEditorField('MissionKindEditorFlashHeight');
                        var flashUpload = getMissionKindEditorField('MissionKindEditorFlashUpload');
                        var videoUrl = getMissionKindEditorField('MissionKindEditorVideoUrl');
                        var videoWidth = getMissionKindEditorField('MissionKindEditorVideoWidth');
                        var videoTitle = getMissionKindEditorField('MissionKindEditorVideoTitle');
                        var videoHide = getMissionKindEditorField('MissionKindEditorVideoHide');
                        var freemindUrl = getMissionKindEditorField('MissionKindEditorFreemindUrl');
                        var freemindHeight = getMissionKindEditorField('MissionKindEditorFreemindHeight');
                        var freemindUpload = getMissionKindEditorField('MissionKindEditorFreemindUpload');
                        var mode;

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
                                if (missionKindEditorModalState.mode === 'image') {
                                    return submitMissionKindEditorImage();
                                }
                                if (missionKindEditorModalState.mode === 'flash') {
                                    return submitMissionKindEditorFlash();
                                }
                                if (missionKindEditorModalState.mode === 'video') {
                                    return submitMissionKindEditorVideo();
                                }
                                if (missionKindEditorModalState.mode === 'freemind') {
                                    return submitMissionKindEditorFreemind();
                                }
                                return submitMissionKindEditorFile();
                            };
                        }

                        for (mode in modeTabs) {
                            if (modeTabs[mode]) {
                                (function (targetMode) {
                                    modeTabs[targetMode].onclick = function () {
                                        setMissionKindEditorModalMode(targetMode);
                                        return false;
                                    };
                                })(mode);
                            }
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

                        if (imageUrl) {
                            imageUrl.addEventListener('input', updateMissionKindEditorImagePreview);
                        }

                        if (imageTitle) {
                            imageTitle.addEventListener('input', updateMissionKindEditorImagePreview);
                        }

                        if (imageWidth) {
                            imageWidth.addEventListener('input', updateMissionKindEditorImagePreview);
                        }

                        if (imageHeight) {
                            imageHeight.addEventListener('input', updateMissionKindEditorImagePreview);
                        }

                        if (imageAlign) {
                            imageAlign.addEventListener('change', updateMissionKindEditorImagePreview);
                        }

                        if (imageUpload) {
                            imageUpload.addEventListener('change', function () {
                                if (imageUpload.files && imageUpload.files.length) {
                                    uploadMissionKindEditorImage(imageUpload.files[0]);
                                }
                            });
                        }

                        if (flashUrl) {
                            flashUrl.addEventListener('input', updateMissionKindEditorFlashPreview);
                        }

                        if (flashWidth) {
                            flashWidth.addEventListener('input', updateMissionKindEditorFlashPreview);
                        }

                        if (flashHeight) {
                            flashHeight.addEventListener('input', updateMissionKindEditorFlashPreview);
                        }

                        if (flashUpload) {
                            flashUpload.addEventListener('change', function () {
                                if (flashUpload.files && flashUpload.files.length) {
                                    uploadMissionKindEditorFlash(flashUpload.files[0]);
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

                        if (freemindUrl) {
                            freemindUrl.addEventListener('input', updateMissionKindEditorFreemindPreview);
                        }

                        if (freemindHeight) {
                            freemindHeight.addEventListener('input', updateMissionKindEditorFreemindPreview);
                        }

                        if (freemindUpload) {
                            freemindUpload.addEventListener('change', function () {
                                if (freemindUpload.files && freemindUpload.files.length) {
                                    uploadMissionKindEditorFreemind(freemindUpload.files[0]);
                                }
                            });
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
                        editor.clickToolbar('image', function () {
                            return openMissionKindEditorModal('image');
                        });
                        editor.clickToolbar('flash', function () {
                            return openMissionKindEditorModal('flash');
                        });
                        editor.clickToolbar('insertfile', function () {
                            return openMissionKindEditorModal('file');
                        });
                        editor.clickToolbar('flv', function () {
                            return openMissionKindEditorModal('video');
                        });
                        editor.clickToolbar('freemind', function () {
                            return openMissionKindEditorModal('freemind');
                        });
                    }

                    window.openMissionKindEditorModal = openMissionKindEditorModal;
                    window.closeMissionKindEditorModal = closeMissionKindEditorModal;
                    window.submitMissionKindEditorFile = submitMissionKindEditorFile;
                    window.submitMissionKindEditorImage = submitMissionKindEditorImage;
                    window.submitMissionKindEditorFlash = submitMissionKindEditorFlash;
                    window.submitMissionKindEditorVideo = submitMissionKindEditorVideo;
                    window.submitMissionKindEditorFreemind = submitMissionKindEditorFreemind;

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
