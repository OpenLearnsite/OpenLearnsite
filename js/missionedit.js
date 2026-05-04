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
var uploadModal;

function initializeEditorUploadModal() {
  if (uploadModal) return;
  
  uploadModal = new EditorUploadModal({
    cid: cid,
    ty: ty,
    getCurrentEditor: function() {
      return currentEditor;
    }
  });
}

function initializeMissionEditKindEditorToolbarHooks(editor) {
  if (!editor || editor.__missionEditKindEditorHooksBound) {
    return;
  }
  
  initializeEditorUploadModal();
  editor.__missionEditKindEditorHooksBound = true;
  
  editor.clickToolbar('image', function () {
    uploadModal.open('image');
  });
  editor.clickToolbar('flv', function () {
    uploadModal.open('video');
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
      initializeEditorUploadModal();
      uploadModal.config.kindEditor = this;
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

  initializeEditorUploadModal();
  uploadModal.config.wangEditor = wangEditorObj;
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
  initializeEditorUploadModal();
  uploadModal.config.vditor = vditorObj;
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
