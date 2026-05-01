var kindEditorObj;
var wangEditorObj;
var vditorObj;
var currentEditor = 'kindeditor';
var lastVditorMarkdown = null;
var lastVditorHtml = '';
var vditorPasteMode = 'keep';
var pendingVditorHtml = null;
var vditorReady = false;

var cid = window.__missioneditConfig.myCid;
var ty = 'Course';
var upjs = '../kindeditor/aspnet/upload_json.aspx?cid=' + cid + '&Ty=' + ty;
var fmjs = '../kindeditor/aspnet/file_manager_json.aspx?cid=' + cid + '&Ty=' + ty;
var missionEditKindEditorModes = {
  image: {
    title: '插入图片',
    desc: '上传图片或填写链接后，会把图片节点插入当前 KindEditor 光标位置。',
    footNote: '图片模式继续复用现有 KindEditor 上传后端 upload_json.aspx 的 dir=image 契约。',
    confirmText: '确认插入图片'
  },
  video: {
    title: '插入 web 视频',
    desc: '填写 web 视频地址并确认后，会把嵌入片段写回当前 KindEditor 内容。',
    footNote: '视频模式只校验并插入当前教师填写的 web 视频地址，不改动其它编辑器。',
    confirmText: '确认插入视频'
  }
};
var missionEditKindEditorModalState = {
  mode: 'image',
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

function getMissionEditKindEditorModal() {
  return document.getElementById('MissionEditKindEditorModal');
}

function getMissionEditKindEditorField(id) {
  return document.getElementById(id);
}

function getMissionEditKindEditorFileTitle(url) {
  if (!url) {
    return '';
  }

  var cleaned = url.split('#')[0].split('?')[0];
  var segments = cleaned.split('/');
  return segments.length ? decodeURIComponent(segments[segments.length - 1]) : url;
}

function normalizeMissionEditUrl(url) {
  return (url || '').replace(/^\s+|\s+$/g, '');
}

function normalizeMissionEditVideoUrl(url) {
  return normalizeMissionEditUrl(url);
}

function parseMissionEditDimension(value) {
  return String(value || '').replace(/\D/g, '');
}

function setMissionEditKindEditorStatus(message, type, defaultMessage) {
  var statusFieldId = missionEditKindEditorModalState.mode === 'video'
    ? 'MissionEditKindEditorModalFootNote'
    : 'MissionEditKindEditorImageStatus';
  var status = getMissionEditKindEditorField(statusFieldId);
  if (!status) {
    return;
  }

  status.className = statusFieldId === 'MissionEditKindEditorImageStatus'
    ? 'missionedit-kindeditor-modal__status'
    : 'missionedit-kindeditor-modal__footnote';
  if (type && statusFieldId === 'MissionEditKindEditorImageStatus') {
    status.className += ' is-' + type;
  }
  status.textContent = message || defaultMessage || '';
}

function isMissionEditHttpUrl(url) {
  return /^https?:\/\//i.test(url || '');
}

function isMissionEditKindEditorInvalidUrl(url) {
  return !url || /[<>"]/g.test(url);
}

function formatMissionEditKindEditorUploadUrl(url) {
  if (!url || !window.KindEditor || typeof window.KindEditor.formatUrl !== 'function') {
    return normalizeMissionEditUrl(url);
  }

  return window.KindEditor.formatUrl(url, 'absolute');
}

function isMissionEditKindEditorAcceptedUrl(url) {
  var normalizedUrl = normalizeMissionEditUrl(url);
  return normalizedUrl !== 'http://' && !isMissionEditKindEditorInvalidUrl(normalizedUrl);
}

function isSupportedMissionEditVideoUrl(url) {
  return /\.(mp4|flv|f4v|m3u8)(\?.*)?(#.*)?$/i.test(url || '');
}

function updateMissionEditKindEditorImagePreview() {
  var preview = getMissionEditKindEditorField('MissionEditKindEditorImagePreview');
  var url = normalizeMissionEditUrl((getMissionEditKindEditorField('MissionEditKindEditorImageUrl') || {}).value || '');
  var title = (getMissionEditKindEditorField('MissionEditKindEditorImageTitle') || {}).value || '';
  var width = parseMissionEditDimension((getMissionEditKindEditorField('MissionEditKindEditorImageWidth') || {}).value || '');
  var height = parseMissionEditDimension((getMissionEditKindEditorField('MissionEditKindEditorImageHeight') || {}).value || '');
  var align = (getMissionEditKindEditorField('MissionEditKindEditorImageAlign') || {}).value || '';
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

  if (!isMissionEditKindEditorAcceptedUrl(url)) {
    preview.textContent = '请输入有效的图片地址。';
    return;
  }

  safeUrl = escapeHtml(url);
  safeTitle = escapeHtml(title || getMissionEditKindEditorFileTitle(url) || '图片');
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

function buildMissionEditVideoHtml(url, width, title, hideByDefault) {
  var uniqueId = String(new Date().getTime()) + String(Math.floor(Math.random() * 1000));
  var safeUrl = escapeHtml(url);
  var safeWidth = escapeHtml(width || '800');
  var safeTitle = escapeHtml(title || 'web视频');
  var display = hideByDefault ? 'none' : 'block';
  var icon = '../kindeditor/themes/default/flvshow.gif';

  return [
    '<link rel="stylesheet" href="../kindeditor/plugins/video/video-js.css" />',
    '<div class="mission-kindeditor-video" data-mission-kindeditor-video="true">',
    '<img id="missionEditVideoToggle' + uniqueId + '" src="' + icon + '" alt="显示/隐藏视频" />',
    '<div id="missionEditVideoWrap' + uniqueId + '" style="display:' + display + ';">',
    '<script type="text/javascript">$(document).ready(function(){ $("#missionEditVideoToggle' + uniqueId + '").off("click.missionEditVideo").on("click.missionEditVideo", function(){ $("#missionEditVideoWrap' + uniqueId + '").toggle(); }); });<\/script>',
    '<script type="text/javascript" src="../kindeditor/plugins/video/video.js"><\/script>',
    '<div class="mission-kindeditor-video__inner">',
    '<p><a href="' + safeUrl + '" target="_blank">' + safeTitle + '</a></p>',
    '<video width="' + safeWidth + '" class="video-js vjs-big-play-centered" preload="auto" controls="" data-setup="{}"><source type="video/mp4" src="' + safeUrl + '"></video>',
    '</div>',
    '</div>',
    '</div><br/>'
  ].join('');
}

function updateMissionEditKindEditorVideoPreview() {
  var preview = getMissionEditKindEditorField('MissionEditKindEditorVideoPreview');
  var url = normalizeMissionEditVideoUrl((getMissionEditKindEditorField('MissionEditKindEditorVideoUrl') || {}).value || '');
  var width = ((getMissionEditKindEditorField('MissionEditKindEditorVideoWidth') || {}).value || '800').replace(/\D/g, '');
  var title = (getMissionEditKindEditorField('MissionEditKindEditorVideoTitle') || {}).value || '';
  var hideToggle = !!((getMissionEditKindEditorField('MissionEditKindEditorVideoHide') || {}).checked);

  if (!preview) {
    return;
  }

  if (!url) {
    preview.innerHTML = '输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。';
    return;
  }

  if (!isMissionEditHttpUrl(url)) {
    preview.textContent = '仅支持 http:// 或 https:// 开头的视频地址。';
    return;
  }

  if (!isSupportedMissionEditVideoUrl(url)) {
    preview.textContent = '仅支持 mp4、flv、f4v、m3u8 这几种 web 视频地址。';
    return;
  }

  preview.innerHTML = buildMissionEditVideoHtml(url, width || '800', title, hideToggle);
}

function captureMissionEditKindEditorSelection() {
  if (!kindEditorObj || currentEditor !== 'kindeditor' || !kindEditorObj.cmd || !kindEditorObj.cmd.range) {
    missionEditKindEditorModalState.selectionBookmark = null;
    return;
  }

  kindEditorObj.focus();
  missionEditKindEditorModalState.selectionBookmark = kindEditorObj.cmd.range.createBookmark(true);
}

function restoreMissionEditKindEditorSelection() {
  if (!kindEditorObj) {
    return;
  }

  kindEditorObj.focus();
  if (missionEditKindEditorModalState.selectionBookmark && kindEditorObj.cmd && kindEditorObj.cmd.range) {
    kindEditorObj.cmd.range.moveToBookmark(missionEditKindEditorModalState.selectionBookmark);
    kindEditorObj.select();
  }
}

function resetMissionEditKindEditorImageFields() {
  var url = getMissionEditKindEditorField('MissionEditKindEditorImageUrl');
  var title = getMissionEditKindEditorField('MissionEditKindEditorImageTitle');
  var width = getMissionEditKindEditorField('MissionEditKindEditorImageWidth');
  var height = getMissionEditKindEditorField('MissionEditKindEditorImageHeight');
  var align = getMissionEditKindEditorField('MissionEditKindEditorImageAlign');
  var upload = getMissionEditKindEditorField('MissionEditKindEditorImageUpload');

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

  setMissionEditKindEditorStatus('', '', '可直接输入已有图片链接，或选择本地图片上传。');
  updateMissionEditKindEditorImagePreview();
}

function resetMissionEditKindEditorVideoFields() {
  var url = getMissionEditKindEditorField('MissionEditKindEditorVideoUrl');
  var width = getMissionEditKindEditorField('MissionEditKindEditorVideoWidth');
  var title = getMissionEditKindEditorField('MissionEditKindEditorVideoTitle');
  var hide = getMissionEditKindEditorField('MissionEditKindEditorVideoHide');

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

  setMissionEditKindEditorStatus(missionEditKindEditorModes.video.footNote, '', missionEditKindEditorModes.video.footNote);
  updateMissionEditKindEditorVideoPreview();
}

function setMissionEditKindEditorModalMode(mode) {
  var modal = getMissionEditKindEditorModal();
  var normalizedMode = missionEditKindEditorModes[mode] ? mode : 'image';
  var modeConfig = missionEditKindEditorModes[normalizedMode];
  var imagePanel = getMissionEditKindEditorField('MissionEditKindEditorImagePanel');
  var videoPanel = getMissionEditKindEditorField('MissionEditKindEditorVideoPanel');
  var title = getMissionEditKindEditorField('MissionEditKindEditorModalTitle');
  var desc = getMissionEditKindEditorField('MissionEditKindEditorModalDesc');
  var footNote = getMissionEditKindEditorField('MissionEditKindEditorModalFootNote');
  var confirm = getMissionEditKindEditorField('MissionEditKindEditorModalConfirm');

  missionEditKindEditorModalState.mode = normalizedMode;

  if (modal) {
    modal.setAttribute('data-mode', normalizedMode);
  }

  if (imagePanel) {
    imagePanel.hidden = normalizedMode !== 'image';
    imagePanel.className = 'missionedit-kindeditor-modal__panel' + (normalizedMode === 'image' ? ' is-active' : '');
  }

  if (videoPanel) {
    videoPanel.hidden = normalizedMode !== 'video';
    videoPanel.className = 'missionedit-kindeditor-modal__panel' + (normalizedMode === 'video' ? ' is-active' : '');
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

function openMissionEditKindEditorModal(mode) {
  var modal = getMissionEditKindEditorModal();
  var target;

  if (!modal) {
    return false;
  }

  if (currentEditor !== 'kindeditor') {
    window.alert('请先切换到 KindEditor，再使用图片或 web 视频插入。');
    return false;
  }

  if (modal.getAttribute('data-bound') !== 'true') {
    bindMissionEditKindEditorModalEvents();
  }

  captureMissionEditKindEditorSelection();
  setMissionEditKindEditorModalMode(mode || 'image');
  modal.className = 'missionedit-kindeditor-modal is-open';
  modal.setAttribute('aria-hidden', 'false');
  document.body.style.overflow = 'hidden';

  if (missionEditKindEditorModalState.mode === 'video') {
    resetMissionEditKindEditorVideoFields();
    target = getMissionEditKindEditorField('MissionEditKindEditorVideoUrl');
  } else {
    resetMissionEditKindEditorImageFields();
    target = getMissionEditKindEditorField('MissionEditKindEditorImageUrl');
  }

  if (target) {
    window.setTimeout(function () {
      target.focus();
    }, 0);
  }

  return false;
}

function closeMissionEditKindEditorModal() {
  var modal = getMissionEditKindEditorModal();
  if (!modal) {
    return false;
  }

  modal.className = 'missionedit-kindeditor-modal';
  modal.setAttribute('aria-hidden', 'true');
  document.body.style.overflow = '';
  missionEditKindEditorModalState.isUploading = false;
  restoreMissionEditKindEditorSelection();
  return false;
}

function insertHtmlIntoMissionEditKindEditor(html) {
  if (!kindEditorObj || !html) {
    return false;
  }

  restoreMissionEditKindEditorSelection();
  kindEditorObj.insertHtml(html);
  missionEditKindEditorModalState.selectionBookmark = null;
  closeMissionEditKindEditorModal();
  return true;
}

function insertImageIntoMissionEditKindEditor(url, title, width, height, align) {
  var normalizedTitle = title || getMissionEditKindEditorFileTitle(url) || '图片';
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

  return insertHtmlIntoMissionEditKindEditor('<img' + attrs.join('') + ' />');
}

function submitMissionEditKindEditorImage() {
  var urlField = getMissionEditKindEditorField('MissionEditKindEditorImageUrl');
  var titleField = getMissionEditKindEditorField('MissionEditKindEditorImageTitle');
  var widthField = getMissionEditKindEditorField('MissionEditKindEditorImageWidth');
  var heightField = getMissionEditKindEditorField('MissionEditKindEditorImageHeight');
  var alignField = getMissionEditKindEditorField('MissionEditKindEditorImageAlign');
  var url = normalizeMissionEditUrl(urlField && urlField.value ? urlField.value : '');
  var title = normalizeMissionEditUrl(titleField && titleField.value ? titleField.value : '');
  var width = parseMissionEditDimension(widthField && widthField.value ? widthField.value : '');
  var height = parseMissionEditDimension(heightField && heightField.value ? heightField.value : '');
  var align = alignField && alignField.value ? alignField.value : '';

  if (!isMissionEditKindEditorAcceptedUrl(url)) {
    setMissionEditKindEditorStatus('请输入有效的图片链接。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
    if (urlField) {
      urlField.focus();
    }
    return false;
  }

  if (widthField && widthField.value && !width) {
    setMissionEditKindEditorStatus('图片宽度必须为数字。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
    widthField.focus();
    return false;
  }

  if (heightField && heightField.value && !height) {
    setMissionEditKindEditorStatus('图片高度必须为数字。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
    heightField.focus();
    return false;
  }

  title = title || getMissionEditKindEditorFileTitle(url) || '图片';
  if (titleField) {
    titleField.value = title;
  }

  insertImageIntoMissionEditKindEditor(url, title, width, height, align);
  return false;
}

function submitMissionEditKindEditorVideo() {
  var urlField = getMissionEditKindEditorField('MissionEditKindEditorVideoUrl');
  var widthField = getMissionEditKindEditorField('MissionEditKindEditorVideoWidth');
  var titleField = getMissionEditKindEditorField('MissionEditKindEditorVideoTitle');
  var hideField = getMissionEditKindEditorField('MissionEditKindEditorVideoHide');
  var url = normalizeMissionEditVideoUrl(urlField && urlField.value ? urlField.value : '');
  var width = (widthField && widthField.value ? widthField.value : '800').replace(/\D/g, '');
  var title = (titleField && titleField.value ? titleField.value : '').replace(/^\s+|\s+$/g, '');
  var html;

  if (!isMissionEditHttpUrl(url)) {
    window.alert('web 视频地址必须以 http:// 或 https:// 开头');
    if (urlField) {
      urlField.focus();
    }
    return false;
  }

  if (!isSupportedMissionEditVideoUrl(url)) {
    window.alert('当前仅支持 mp4、flv、f4v、m3u8 格式的 web 视频地址');
    if (urlField) {
      urlField.focus();
    }
    return false;
  }

  if (!width) {
    window.alert('请输入有效的视频宽度');
    if (widthField) {
      widthField.focus();
    }
    return false;
  }

  html = buildMissionEditVideoHtml(url, width, title || 'web视频', !!(hideField && hideField.checked));
  insertHtmlIntoMissionEditKindEditor(html);
  return false;
}

function uploadMissionEditKindEditorImage(file) {
  var imageUrlField = getMissionEditKindEditorField('MissionEditKindEditorImageUrl');
  var imageTitleField = getMissionEditKindEditorField('MissionEditKindEditorImageTitle');
  var imageWidthField = getMissionEditKindEditorField('MissionEditKindEditorImageWidth');
  var imageHeightField = getMissionEditKindEditorField('MissionEditKindEditorImageHeight');
  var imageAlignField = getMissionEditKindEditorField('MissionEditKindEditorImageAlign');
  var uploadUrl = appendQueryParam(upjs, 'dir=image');

  if (!file || missionEditKindEditorModalState.isUploading) {
    return;
  }

  missionEditKindEditorModalState.isUploading = true;
  setMissionEditKindEditorStatus('正在上传图片，请稍候...', 'info', '可直接输入已有图片链接，或选择本地图片上传。');

  LearnSiteEditorUploadHelper.uploadToKindEditor(uploadUrl, file, function (res) {
    var uploadedUrl;
    missionEditKindEditorModalState.isUploading = false;
    if (res && res.error === 0 && res.url) {
      uploadedUrl = formatMissionEditKindEditorUploadUrl(res.url);
      if (imageUrlField) {
        imageUrlField.value = uploadedUrl;
      }
      if (imageTitleField && !imageTitleField.value) {
        imageTitleField.value = res.filename || res.title || file.name || getMissionEditKindEditorFileTitle(uploadedUrl);
      }
      if (imageWidthField && res.width) {
        imageWidthField.value = parseMissionEditDimension(res.width);
      }
      if (imageHeightField && res.height) {
        imageHeightField.value = parseMissionEditDimension(res.height);
      }
      if (imageAlignField && res.align) {
        imageAlignField.value = res.align;
      }
      setMissionEditKindEditorStatus('图片上传成功，确认后会把图片插入 KindEditor。', 'success', '可直接输入已有图片链接，或选择本地图片上传。');
      updateMissionEditKindEditorImagePreview();
    } else {
      setMissionEditKindEditorStatus((res && res.message) || '上传失败，请重试。', 'error', '可直接输入已有图片链接，或选择本地图片上传。');
    }
  });
}

function bindMissionEditKindEditorModalEvents() {
  var modal = getMissionEditKindEditorModal();
  var closeButton = getMissionEditKindEditorField('MissionEditKindEditorModalClose');
  var cancelButton = getMissionEditKindEditorField('MissionEditKindEditorModalCancel');
  var confirmButton = getMissionEditKindEditorField('MissionEditKindEditorModalConfirm');
  var imageUrl = getMissionEditKindEditorField('MissionEditKindEditorImageUrl');
  var imageTitle = getMissionEditKindEditorField('MissionEditKindEditorImageTitle');
  var imageWidth = getMissionEditKindEditorField('MissionEditKindEditorImageWidth');
  var imageHeight = getMissionEditKindEditorField('MissionEditKindEditorImageHeight');
  var imageAlign = getMissionEditKindEditorField('MissionEditKindEditorImageAlign');
  var imageUpload = getMissionEditKindEditorField('MissionEditKindEditorImageUpload');
  var videoUrl = getMissionEditKindEditorField('MissionEditKindEditorVideoUrl');
  var videoWidth = getMissionEditKindEditorField('MissionEditKindEditorVideoWidth');
  var videoTitle = getMissionEditKindEditorField('MissionEditKindEditorVideoTitle');
  var videoHide = getMissionEditKindEditorField('MissionEditKindEditorVideoHide');

  if (!modal || modal.getAttribute('data-bound') === 'true') {
    return;
  }

  modal.setAttribute('data-bound', 'true');

  if (closeButton) {
    closeButton.onclick = closeMissionEditKindEditorModal;
  }
  if (cancelButton) {
    cancelButton.onclick = closeMissionEditKindEditorModal;
  }
  if (confirmButton) {
    confirmButton.onclick = function () {
      if (missionEditKindEditorModalState.mode === 'video') {
        return submitMissionEditKindEditorVideo();
      }
      return submitMissionEditKindEditorImage();
    };
  }

  if (imageUrl) {
    imageUrl.addEventListener('input', updateMissionEditKindEditorImagePreview);
  }
  if (imageTitle) {
    imageTitle.addEventListener('input', updateMissionEditKindEditorImagePreview);
  }
  if (imageWidth) {
    imageWidth.addEventListener('input', updateMissionEditKindEditorImagePreview);
  }
  if (imageHeight) {
    imageHeight.addEventListener('input', updateMissionEditKindEditorImagePreview);
  }
  if (imageAlign) {
    imageAlign.addEventListener('change', updateMissionEditKindEditorImagePreview);
  }
  if (imageUpload) {
    imageUpload.addEventListener('change', function () {
      if (imageUpload.files && imageUpload.files.length) {
        uploadMissionEditKindEditorImage(imageUpload.files[0]);
      }
    });
  }

  if (videoUrl) {
    videoUrl.addEventListener('input', updateMissionEditKindEditorVideoPreview);
  }
  if (videoWidth) {
    videoWidth.addEventListener('input', updateMissionEditKindEditorVideoPreview);
  }
  if (videoTitle) {
    videoTitle.addEventListener('input', updateMissionEditKindEditorVideoPreview);
  }
  if (videoHide) {
    videoHide.addEventListener('change', updateMissionEditKindEditorVideoPreview);
  }

  modal.onclick = function (event) {
    if (!event.target.closest('.missionedit-kindeditor-modal__dialog')) {
      closeMissionEditKindEditorModal();
    }
  };
}

function initializeMissionEditKindEditorToolbarHooks(editor) {
  if (!editor || editor.__missionEditKindEditorHooksBound) {
    return;
  }

  editor.__missionEditKindEditorHooksBound = true;
  editor.clickToolbar('image', function () {
    return openMissionEditKindEditorModal('image');
  });
  editor.clickToolbar('flv', function () {
    return openMissionEditKindEditorModal('video');
  });
}

KindEditor.ready(function (K) {
  kindEditorObj = K.create('textarea[name="ctl00$Content$mcontent"]', {
    resizeType: 1,
    newlineTag: 'br',
    uploadJson: upjs,
    fileManagerJson: fmjs,
    allowFileManager: true,
    filterMode: false,
    afterCreate: function () {
      this.loadPlugin('autoheight');
      initializeMissionEditKindEditorToolbarHooks(this);
      window.setTimeout(autoSelectInitialEditor, 0);
    }
  });
});

function isProbablyHtml(content) {
  return /<\/?[a-z][\s\S]*>/i.test(content || '');
}

function isLikelyMarkdown(content) {
  if (!content) {
    return false;
  }

  return /```/.test(content)
    || /^#{1,6}\s/m.test(content)
    || /^\s*[-*+]\s/m.test(content)
    || /^\s*\d+\.\s/m.test(content)
    || /\[[^\]]+\]\([^)]+\)/.test(content);
}

function normalizeEditorContent(content) {
  return (content || '').replace(/\s+/g, ' ').trim();
}

function safeHtml2Md(html) {
  try {
    if (vditorObj && vditorObj.vditor && vditorObj.vditor.lute) {
      return vditorObj.vditor.lute.HTML2Md(html);
    }

    var lute = Lute.New();
    return lute.HTML2Md(html);
  } catch (e) {
    return html;
  }
}

function getPreferredVditorValue(content) {
  if (!content) {
    return '';
  }

  return isProbablyHtml(content) ? safeHtml2Md(content) : content;
}

function rememberVditorState() {
  if (!vditorObj) {
    return;
  }

  lastVditorMarkdown = vditorObj.getValue() || '';
  lastVditorHtml = vditorObj.getHTML() || '';
  if (!lastVditorMarkdown && lastVditorHtml) {
    lastVditorMarkdown = safeHtml2Md(lastVditorHtml);
  }
}

function shouldRestoreSavedMarkdown(currentHtml) {
  if (lastVditorMarkdown === null) {
    return false;
  }

  var currentNormalized = normalizeEditorContent(currentHtml);
  var savedNormalized = normalizeEditorContent(lastVditorHtml);
  return currentNormalized === '' || currentNormalized === savedNormalized;
}

function getSelectedVditorPasteMode() {
  var checked = document.querySelector('input[name="vditorPasteMode"]:checked');
  return checked ? checked.value : 'keep';
}

function updateVditorPasteControls(type) {
  var controls = document.getElementById('vditorPasteControls');
  if (!controls) {
    return;
  }

  controls.style.display = type === 'vditor' ? 'inline-flex' : 'none';
}

function insertTextAtCursor(target, text) {
  if (!target) {
    return;
  }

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
  if (!container) {
    return null;
  }

  return container.querySelector('.vditor-ir textarea, .vditor-sv textarea, .vditor-wysiwyg textarea');
}

function attachVditorPasteHandler() {
  var textarea = getVditorTextarea();
  if (!textarea || textarea.dataset.pasteBound === 'true') {
    return;
  }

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
    return;
  }

  navigator.clipboard.readText().then(function (text) {
    if (!text) {
      return;
    }

    var textarea = getVditorTextarea();
    if (!textarea) {
      return;
    }

    insertTextAtCursor(textarea, text);
    textarea.dispatchEvent(new Event('input', { bubbles: true }));
  }, function () {
  });
}

window.pastePlainTextToVditor = pastePlainTextToVditor;

function autoSelectInitialEditor() {
  var selector = document.getElementById('editorSelector');
  var mcontent = document.getElementById(window.__missioneditConfig.mcontentId);
  if (!selector || !mcontent) {
    return;
  }

  if (isLikelyMarkdown(mcontent.value)) {
    selector.value = 'vditor';
    switchEditor('vditor');
  }
}

function initWangEditor() {
  if (wangEditorObj) {
    return;
  }

  var editorFactory = window.wangEditor || {};
  var mcontent = document.getElementById(window.__missioneditConfig.mcontentId);
  wangEditorObj = editorFactory.createEditor({
    selector: '#wangeditor-text',
    html: kindEditorObj ? kindEditorObj.html() : mcontent.value,
    config: {
      placeholder: '请输入内容...',
      MENU_CONF: {
        uploadImage: {
          server: upjs,
          customInsert: function (res, insertFn) {
            if (res.error === 0) {
              insertFn(res.url);
            } else {
              alert(res.message || '图片上传失败');
            }
          }
        },
        uploadAttachment: {
          server: upjs,
          customInsert: function (res) {
            if (res.error === 0) {
              if (wangEditorObj) {
                LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
              }
            } else {
              alert(res.message || '附件上传失败');
            }
          }
        },
        uploadFile: {
          server: upjs,
          customInsert: function (res) {
            if (res.error === 0) {
              if (wangEditorObj) {
                LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
              }
            } else {
              alert(res.message || '文件上传失败');
            }
          }
        }
      }
    }
  });

  editorFactory.createToolbar({
    editor: wangEditorObj,
    selector: '#wangeditor-toolbar',
    config: {}
  });
}

function initVditor() {
  if (vditorObj) {
    return;
  }

  var mcontent = document.getElementById(window.__missioneditConfig.mcontentId);
  var initialContent = getPreferredVditorValue(lastVditorMarkdown !== null ? lastVditorMarkdown : mcontent.value);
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
    after: function () {
      vditorReady = true;
      var contentToSet = pendingVditorHtml !== null ? getPreferredVditorValue(pendingVditorHtml) : initialContent;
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

  if (kindContainer) {
    kindContainer.style.display = 'none';
  }
  if (wangContainer) {
    wangContainer.style.display = 'none';
  }
  if (vditorContainer) {
    vditorContainer.style.display = 'none';
  }

  if (type === 'kindeditor') {
    if (kindContainer) {
      kindContainer.style.display = 'block';
    }
    if (kindEditorObj && currentHtml) {
      kindEditorObj.html(currentHtml);
    }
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

function computeEditorSyncState(options) {
  var currentMode = options && options.currentEditor ? options.currentEditor : 'kindeditor';
  var fieldValue = options && typeof options.currentFieldValue === 'string' ? options.currentFieldValue : '';
  var kindHtml = options && typeof options.kindHtml === 'string' ? options.kindHtml : '';
  var wangHtml = options && typeof options.wangHtml === 'string' ? options.wangHtml : '';
  var vditorMarkdown = options && typeof options.vditorMarkdown === 'string' ? options.vditorMarkdown : '';
  var vditorHtml = options && typeof options.vditorHtml === 'string' ? options.vditorHtml : '';
  var canonicalContent = fieldValue;
  var syncSource = currentMode + '-empty';

  if (currentMode === 'kindeditor') {
    canonicalContent = kindHtml;
    syncSource = 'kindeditor-html';
  } else if (currentMode === 'wangeditor') {
    canonicalContent = wangHtml;
    syncSource = 'wangeditor-html';
  } else if (currentMode === 'vditor') {
    canonicalContent = vditorMarkdown || vditorHtml || fieldValue;
    syncSource = vditorMarkdown ? 'vditor-markdown' : 'vditor-html';
  }

  canonicalContent = canonicalContent || '';
  return {
    canonicalContent: canonicalContent,
    fieldValue: canonicalContent,
    payloadValue: canonicalContent,
    kindEditorValue: canonicalContent,
    wangEditorValue: currentMode === 'wangeditor' ? canonicalContent : wangHtml,
    vditorMarkdown: currentMode === 'vditor' ? canonicalContent : vditorMarkdown,
    vditorHtml: currentMode === 'vditor' ? (vditorHtml || '') : lastVditorHtml,
    syncSource: syncSource,
    syncLength: String(canonicalContent.length)
  };
}

function applyEditorSyncState(syncState) {
  var mcontent = document.getElementById(window.__missioneditConfig.mcontentId);
  var payload = document.getElementById('editorContentPayload');
  var syncSourceField = document.getElementById('editorSyncSource');
  var syncLengthField = document.getElementById('editorSyncLength');
  if (!mcontent || !syncState) {
    return true;
  }

  mcontent.value = syncState.fieldValue || '';
  if (payload) {
    payload.value = syncState.payloadValue || '';
  }
  if (syncSourceField) {
    syncSourceField.value = syncState.syncSource || '';
  }
  if (syncLengthField) {
    syncLengthField.value = syncState.syncLength || '0';
  }
  if (kindEditorObj) {
    kindEditorObj.html(syncState.kindEditorValue || '');
  }
  if (wangEditorObj && typeof syncState.wangEditorValue === 'string') {
    wangEditorObj.setHtml(syncState.wangEditorValue || '');
  }

  lastVditorMarkdown = typeof syncState.vditorMarkdown === 'string' ? syncState.vditorMarkdown : '';
  lastVditorHtml = typeof syncState.vditorHtml === 'string' ? syncState.vditorHtml : '';
  if (vditorObj) {
    if (vditorReady) {
      vditorObj.setValue(lastVditorMarkdown || '');
      if (!lastVditorHtml && lastVditorMarkdown) {
        lastVditorHtml = vditorObj.getHTML() || '';
      }
    } else {
      pendingVditorHtml = lastVditorMarkdown;
    }
  }

  return true;
}

function collectEditorSyncState() {
  var mcontent = document.getElementById(window.__missioneditConfig.mcontentId);
  if (!mcontent) {
    return null;
  }

  var kindHtml = kindEditorObj ? kindEditorObj.html() : mcontent.value;
  var wangHtml = wangEditorObj ? wangEditorObj.getHtml() : mcontent.value;
  var vditorMarkdown = lastVditorMarkdown || '';
  var vditorHtml = lastVditorHtml || '';

  if (currentEditor === 'vditor' && vditorObj) {
    rememberVditorState();
    vditorMarkdown = lastVditorMarkdown || '';
    vditorHtml = lastVditorHtml || '';
  }

  return computeEditorSyncState({
    currentEditor: currentEditor,
    currentFieldValue: mcontent.value || '',
    kindHtml: kindHtml,
    wangHtml: wangHtml,
    vditorMarkdown: vditorMarkdown,
    vditorHtml: vditorHtml
  });
}

function syncEditorsBeforeSubmit() {
  var syncState = collectEditorSyncState();
  if (!syncState) {
    return true;
  }

  return applyEditorSyncState(syncState);
}

function syncContent() {
  return syncEditorsBeforeSubmit();
}

function computeMarkdownImportState(options) {
  var confirmed = !!(options && options.confirmed);
  var importedText = options && typeof options.importedText === 'string' ? options.importedText : '';
  var currentMode = options && options.currentEditor ? options.currentEditor : 'kindeditor';
  var currentFieldValue = options && typeof options.currentFieldValue === 'string' ? options.currentFieldValue : '';
  var kindHtml = options && typeof options.kindHtml === 'string' ? options.kindHtml : currentFieldValue;
  var wangHtml = options && typeof options.wangHtml === 'string' ? options.wangHtml : currentFieldValue;
  var vditorMarkdown = options && typeof options.vditorMarkdown === 'string' ? options.vditorMarkdown : '';
  var vditorHtml = options && typeof options.vditorHtml === 'string' ? options.vditorHtml : '';

  if (!confirmed || !importedText) {
    return {
      applied: false,
      nextEditor: currentMode,
      canonicalContent: currentFieldValue,
      fieldValue: currentFieldValue,
      payloadValue: currentFieldValue,
      kindEditorValue: kindHtml,
      wangEditorValue: wangHtml,
      vditorMarkdown: vditorMarkdown,
      vditorHtml: vditorHtml,
      syncSource: '',
      syncLength: String((currentFieldValue || '').length)
    };
  }

  return {
    applied: true,
    nextEditor: 'vditor',
    canonicalContent: importedText,
    fieldValue: importedText,
    payloadValue: importedText,
    kindEditorValue: importedText,
    wangEditorValue: wangHtml,
    vditorMarkdown: importedText,
    vditorHtml: '',
    syncSource: 'markdown-import',
    syncLength: String(importedText.length)
  };
}

function applyMarkdownImportState(importState) {
  if (!importState) {
    return false;
  }

  if (!importState.applied) {
    return false;
  }

  applyEditorSyncState(importState);
  var selector = document.getElementById('editorSelector');
  if (selector) {
    selector.value = importState.nextEditor;
  }
  switchEditor(importState.nextEditor);
  return true;
}

function readMarkdownFile(file) {
  return new Promise(function (resolve, reject) {
    if (!file) {
      reject(new Error('no-file'));
      return;
    }

    if (typeof file.text === 'function') {
      file.text().then(resolve, reject);
      return;
    }

    var reader = new FileReader();
    reader.onload = function () {
      resolve(typeof reader.result === 'string' ? reader.result : '');
    };
    reader.onerror = function () {
      reject(reader.error || new Error('read-failed'));
    };
    reader.readAsText(file, 'utf-8');
  });
}

function handleMarkdownImportSelection(file) {
  if (!file) {
    return Promise.resolve(false);
  }

  var confirmed = window.confirm('导入 Markdown 文档会整体覆盖当前活动说明内容，是否继续？');
  if (!confirmed) {
    return Promise.resolve(false);
  }

  return readMarkdownFile(file).then(function (markdownText) {
    var importState = computeMarkdownImportState({
      confirmed: true,
      importedText: markdownText,
      currentEditor: currentEditor,
      currentFieldValue: getCurrentFieldValue(),
      kindHtml: kindEditorObj ? kindEditorObj.html() : getCurrentFieldValue(),
      wangHtml: wangEditorObj ? wangEditorObj.getHtml() : getCurrentFieldValue(),
      vditorMarkdown: lastVditorMarkdown || '',
      vditorHtml: lastVditorHtml || ''
    });
    return applyMarkdownImportState(importState);
  }).catch(function () {
    window.alert('Markdown 文档读取失败，请确认文件编码或重试。');
    return false;
  });
}

function getCurrentFieldValue() {
  var field = document.getElementById(window.__missioneditConfig.mcontentId);
  return field ? (field.value || '') : '';
}

function bindMarkdownImport() {
  var input = document.getElementById('markdownImportInput');
  if (!input || input.dataset.missioneditImportBound === 'true') {
    return;
  }

  input.dataset.missioneditImportBound = 'true';
  input.addEventListener('change', function () {
    var file = input.files && input.files.length ? input.files[0] : null;
    handleMarkdownImportSelection(file).finally(function () {
      input.value = '';
    });
  });
}

function wireUnifiedSubmitSync() {
  var form = document.forms && document.forms.length ? document.forms[0] : null;
  if (form && !form.__missioneditSyncBound) {
    form.addEventListener('submit', function () {
      syncEditorsBeforeSubmit();
    }, true);
    form.__missioneditSyncBound = true;
  }
}

bindMarkdownImport();
wireUnifiedSubmitSync();
bindMissionEditKindEditorModalEvents();

window.switchEditor = switchEditor;
window.syncContent = syncContent;
window.openMissionEditKindEditorModal = openMissionEditKindEditorModal;
window.closeMissionEditKindEditorModal = closeMissionEditKindEditorModal;
window.submitMissionEditKindEditorImage = submitMissionEditKindEditorImage;
window.submitMissionEditKindEditorVideo = submitMissionEditKindEditorVideo;

window.__missioneditTestHooks = {
  computeEditorSyncState: computeEditorSyncState,
  applyEditorSyncState: applyEditorSyncState,
  syncEditorsBeforeSubmit: syncEditorsBeforeSubmit,
  computeMarkdownImportState: computeMarkdownImportState,
  applyMarkdownImportState: applyMarkdownImportState,
  handleMarkdownImportSelection: handleMarkdownImportSelection,
  setCurrentEditor: function (nextEditor) {
    currentEditor = nextEditor;
  },
  setEditorInstances: function (instances) {
    if (instances && Object.prototype.hasOwnProperty.call(instances, 'kindEditor')) {
      kindEditorObj = instances.kindEditor;
    }
    if (instances && Object.prototype.hasOwnProperty.call(instances, 'wangEditor')) {
      wangEditorObj = instances.wangEditor;
    }
    if (instances && Object.prototype.hasOwnProperty.call(instances, 'vditor')) {
      vditorObj = instances.vditor;
    }
  },
  setVditorReady: function (ready) {
    vditorReady = !!ready;
  },
  getCurrentEditor: function () {
    return currentEditor;
  },
  openMissionEditKindEditorModal: openMissionEditKindEditorModal,
  closeMissionEditKindEditorModal: closeMissionEditKindEditorModal,
  submitMissionEditKindEditorImage: submitMissionEditKindEditorImage,
  submitMissionEditKindEditorVideo: submitMissionEditKindEditorVideo,
  uploadMissionEditKindEditorImage: uploadMissionEditKindEditorImage,
  initializeMissionEditKindEditorToolbarHooks: initializeMissionEditKindEditorToolbarHooks
};
