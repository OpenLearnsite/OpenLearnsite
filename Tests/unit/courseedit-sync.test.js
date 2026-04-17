import { describe, it, expect, beforeEach, vi } from 'vitest';

function createKindEditorStub(initialValue) {
  return {
    value: initialValue || '',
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

async function loadCourseEditHooks() {
  vi.resetModules();

  document.body.innerHTML = [
    '<form id="courseedit-form">',
    '  <select id="editorSelector"><option value="kindeditor">KindEditor</option><option value="wangeditor">WangEditor</option><option value="vditor">Vditor</option></select>',
    '  <select id="grade"><option value="7">七年级</option></select>',
    '  <div class="ke-container" style="display:block;"></div>',
    '  <div id="wangeditor-wrap" style="display:none;"></div>',
    '  <div id="vditor-wrap" style="display:none;"></div>',
    '  <textarea id="mcontent"></textarea>',
    '</form>',
  ].join('');

  window.__courseeditConfig = {
    myCid: '1001',
    mcontentId: 'mcontent',
    gradeId: 'grade',
  };

  const kindEditorStub = createKindEditorStub('<p>kind-initial</p>');
  const wangEditorStub = createWangEditorStub('<p>wang-initial</p>');
  const vditorStub = createVditorStub('# 标题', '<h1>标题</h1>');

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

  globalThis.Vditor = function Vditor() {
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

  await import('../../js/courseedit.js?test=' + Date.now());

  return {
    hooks: window.__courseeditTestHooks,
    kindEditorStub,
    wangEditorStub,
    vditorStub,
  };
}

describe('courseedit sync contract - 三编辑器统一保存契约', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    delete window.__courseeditTestHooks;
    delete window.__courseeditConfig;
    delete window.wangEditor;
    delete window.__doPostBack;
    delete globalThis.KindEditor;
    delete globalThis.Lute;
    delete globalThis.Vditor;
  });

  it('KindEditor 为当前编辑器时，提交前使用最新 HTML 作为 canonical content', async () => {
    const { hooks } = await loadCourseEditHooks();

    expect(hooks).toBeTruthy();

    const result = hooks.computeEditorSyncState({
      currentEditor: 'kindeditor',
      currentFieldValue: '<p>old</p>',
      kindHtml: '<p>kind-latest</p>',
      wangHtml: '<p>wang-stale</p>',
      vditorMarkdown: '# stale markdown',
      vditorHtml: '<h1>stale markdown</h1>',
      htmlToMarkdown: (source) => 'md:' + source,
    });

    expect(result.canonicalContent).toBe('<p>kind-latest</p>');
    expect(result.fieldValue).toBe('<p>kind-latest</p>');
    expect(result.kindEditorValue).toBe('<p>kind-latest</p>');
  });

  it('WangEditor 为当前编辑器时，保存前同步 mcontent 与隐藏 KindEditor 宿主，避免旧值回写', async () => {
    const { hooks } = await loadCourseEditHooks();

    expect(hooks).toBeTruthy();

    const result = hooks.computeEditorSyncState({
      currentEditor: 'wangeditor',
      currentFieldValue: '<p>old</p>',
      kindHtml: '<p>kind-stale</p>',
      wangHtml: '<p>wang-latest</p>',
      vditorMarkdown: '# stale markdown',
      vditorHtml: '<h1>stale markdown</h1>',
      htmlToMarkdown: (source) => 'md:' + source,
    });

    expect(result.canonicalContent).toBe('<p>wang-latest</p>');
    expect(result.fieldValue).toBe('<p>wang-latest</p>');
    expect(result.kindEditorValue).toBe('<p>wang-latest</p>');
    expect(result.wangEditorValue).toBe('<p>wang-latest</p>');
  });

  it('Vditor 为当前编辑器时，保存前保留 Markdown 并同步到底层提交字段和隐藏宿主', async () => {
    const { hooks } = await loadCourseEditHooks();

    expect(hooks).toBeTruthy();

    const result = hooks.computeEditorSyncState({
      currentEditor: 'vditor',
      currentFieldValue: '<p>old</p>',
      kindHtml: '<p>kind-stale</p>',
      wangHtml: '<p>wang-stale</p>',
      vditorMarkdown: '## 最新 Markdown\n- 要点',
      vditorHtml: '<h2>最新 Markdown</h2><ul><li>要点</li></ul>',
      htmlToMarkdown: (source) => 'md:' + source,
    });

    expect(result.canonicalContent).toBe('## 最新 Markdown\n- 要点');
    expect(result.fieldValue).toBe('## 最新 Markdown\n- 要点');
    expect(result.kindEditorValue).toBe('## 最新 Markdown\n- 要点');
    expect(result.vditorMarkdown).toBe('## 最新 Markdown\n- 要点');
    expect(result.vditorHtml).toBe('<h2>最新 Markdown</h2><ul><li>要点</li></ul>');
  });
});
