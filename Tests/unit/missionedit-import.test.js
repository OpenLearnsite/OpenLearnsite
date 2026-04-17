import { beforeEach, describe, expect, it, vi } from 'vitest';

function createKindEditorStub(initialValue) {
  return {
    value: initialValue || '',
    sync() {
      return this.value;
    },
    html(nextValue) {
      if (typeof nextValue === 'undefined') {
        return this.value;
      }

      this.value = nextValue;
      return this.value;
    },
  };
}

function createWangEditorStub(initialValue) {
  return {
    value: initialValue || '',
    getHtml() {
      return this.value;
    },
    setHtml(nextValue) {
      this.value = nextValue;
    },
  };
}

function createVditorStub(initialMarkdown, initialHtml) {
  return {
    markdown: initialMarkdown || '',
    html: initialHtml || '',
    getValue() {
      return this.markdown;
    },
    getHTML() {
      return this.html;
    },
    setValue(nextValue) {
      this.markdown = nextValue;
    },
    vditor: {
      options: {
        preview: {},
      },
      lute: {
        HTML2Md(source) {
          return 'md:' + source;
        },
      },
    },
  };
}

function getMissionField() {
  return document.getElementById('mcontent');
}

async function loadMissionEditHooks() {
  vi.resetModules();

  document.body.innerHTML = [
    '<form id="missionedit-form">',
    '  <select id="editorSelector"><option value="kindeditor">KindEditor</option><option value="wangeditor">WangEditor</option><option value="vditor">Vditor</option></select>',
    '  <div id="vditorPasteControls"></div>',
    '  <div class="ke-container" style="display:block;"></div>',
    '  <div id="wangeditor-wrap" style="display:none;"><div id="wangeditor-toolbar"></div><div id="wangeditor-text"></div></div>',
    '  <div id="vditor-wrap" style="display:none;"><div id="vditor-container"></div></div>',
    '  <textarea id="mcontent"></textarea>',
    '  <input type="hidden" id="editorContentPayload" />',
    '  <input type="hidden" id="editorSyncSource" />',
    '  <input type="hidden" id="editorSyncLength" />',
    '  <input type="file" id="markdownImportInput" />',
    '</form>',
  ].join('');

  window.__missioneditConfig = {
    myCid: '1001',
    mcontentId: 'mcontent',
  };

  const kindEditorStub = createKindEditorStub('<p>kind-initial</p>');
  const wangEditorStub = createWangEditorStub('<p>wang-initial</p>');
  const vditorStub = createVditorStub('# 旧 Markdown', '<h1>旧 Markdown</h1>');

  globalThis.KindEditor = {
    ready(callback) {
      callback({
        create() {
          return kindEditorStub;
        },
      });
    },
  };

  globalThis.Lute = {
    New() {
      return {
        HTML2Md(source) {
          return 'md:' + source;
        },
      };
    },
  };

  globalThis.Vditor = function Vditor(_id, options) {
    if (options && typeof options.after === 'function') {
      options.after();
    }

    return vditorStub;
  };

  window.wangEditor = {
    createEditor() {
      return wangEditorStub;
    },
    createToolbar() {
      return {};
    },
  };

  await import('../../js/missionedit.js?test=' + Date.now());

  return {
    hooks: window.__missioneditTestHooks,
    kindEditorStub,
    wangEditorStub,
    vditorStub,
  };
}

describe('missionedit markdown import contract - Markdown 导入覆盖与保存同步', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    delete window.__missioneditConfig;
    delete window.__missioneditTestHooks;
    delete window.wangEditor;
    delete globalThis.KindEditor;
    delete globalThis.Lute;
    delete globalThis.Vditor;
    delete window.alert;
    delete window.confirm;
  });

  it('选择 Markdown 文件后若用户取消确认，则当前内容、编辑器类型与提交字段保持不变', async () => {
    const { hooks, kindEditorStub, vditorStub } = await loadMissionEditHooks();

    expect(hooks).toBeTruthy();

    hooks.setCurrentEditor('kindeditor');
    hooks.setEditorInstances({ kindEditor: kindEditorStub, vditor: vditorStub });
    getMissionField().value = '<p>原内容</p>';
    kindEditorStub.html('<p>原内容</p>');

    const state = hooks.computeMarkdownImportState({
      confirmed: false,
      importedText: '# 新导入内容',
      currentEditor: 'kindeditor',
      currentFieldValue: '<p>原内容</p>',
      kindHtml: '<p>原内容</p>',
      wangHtml: '<p>wang-stale</p>',
      vditorMarkdown: '# 旧 Markdown',
      vditorHtml: '<h1>旧 Markdown</h1>',
    });

    expect(state.applied).toBe(false);
    expect(state.nextEditor).toBe('kindeditor');
    expect(state.fieldValue).toBe('<p>原内容</p>');
    expect(state.kindEditorValue).toBe('<p>原内容</p>');
  });

  it('用户确认导入后，Markdown 文本整体覆盖原说明并切换到 vditor，同步真实提交字段与隐藏宿主', async () => {
    const { hooks } = await loadMissionEditHooks();

    expect(hooks).toBeTruthy();

    const state = hooks.computeMarkdownImportState({
      confirmed: true,
      importedText: '# 新活动说明\n\n- 步骤一',
      currentEditor: 'wangeditor',
      currentFieldValue: '<p>旧内容</p>',
      kindHtml: '<p>kind-stale</p>',
      wangHtml: '<p>wang-stale</p>',
      vditorMarkdown: '# 旧 Markdown',
      vditorHtml: '<h1>旧 Markdown</h1>',
    });

    expect(state.applied).toBe(true);
    expect(state.nextEditor).toBe('vditor');
    expect(state.canonicalContent).toBe('# 新活动说明\n\n- 步骤一');
    expect(state.fieldValue).toBe('# 新活动说明\n\n- 步骤一');
    expect(state.kindEditorValue).toBe('# 新活动说明\n\n- 步骤一');
    expect(state.vditorMarkdown).toBe('# 新活动说明\n\n- 步骤一');
  });

  it('导入纯 Markdown 后执行 syncContent，仍以导入文本为准，不会被旧 HTML 缓存覆盖', async () => {
    const { hooks, kindEditorStub, wangEditorStub, vditorStub } = await loadMissionEditHooks();

    expect(hooks).toBeTruthy();

    hooks.setCurrentEditor('vditor');
    hooks.setVditorReady(true);
    hooks.setEditorInstances({
      kindEditor: kindEditorStub,
      wangEditor: wangEditorStub,
      vditor: vditorStub,
    });

    kindEditorStub.html('<p>旧 Kind HTML</p>');
    wangEditorStub.setHtml('<p>旧 Wang HTML</p>');
    vditorStub.markdown = '```md\n# 仅 Markdown\n```';
    vditorStub.html = '<h1>旧 HTML 快照</h1>';

    hooks.syncEditorsBeforeSubmit();

    expect(getMissionField().value).toBe('```md\n# 仅 Markdown\n```');
    expect(document.getElementById('editorContentPayload').value).toBe('```md\n# 仅 Markdown\n```');
    expect(kindEditorStub.html()).toBe('```md\n# 仅 Markdown\n```');
  });
});
