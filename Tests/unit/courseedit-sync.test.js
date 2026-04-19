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

function getMcontentField() {
  return document.getElementById('mcontent');
}

async function loadCourseEditHooks() {
  vi.resetModules();

  document.body.innerHTML = [
    '<form id="courseedit-form">',
    '  <select id="editorSelector"><option value="kindeditor">KindEditor</option><option value="wangeditor">WangEditor</option><option value="vditor">Vditor</option></select>',
    '  <select id="grade"><option value="7">七年级</option></select>',
    '  <aside id="courseedit-plan-panel" class="courseedit-plan-panel is-collapsed">',
    '    <button type="button" class="ai-panel-toggle" aria-expanded="false"></button>',
    '    <div class="ai-panel-collapsible" hidden="hidden"></div>',
    '  </aside>',
    '  <div class="ke-container" style="display:block;"></div>',
    '  <div id="wangeditor-wrap" style="display:none;"></div>',
    '  <div id="vditor-wrap" style="display:none;"></div>',
    '  <textarea id="mcontent"></textarea>',
    '</form>',
    '<div id="CourseEditFeedbackModal" aria-hidden="true">',
    '  <div id="CourseEditFeedbackStatus"></div>',
    '  <div id="CourseEditFeedbackMessage"></div>',
    '  <button id="CourseEditFeedbackClose" type="button"></button>',
    '  <button id="CourseEditFeedbackConfirm" type="button"></button>',
    '</div>',
  ].join('');

  window.__courseeditConfig = {
    myCid: '1001',
    mcontentId: 'mcontent',
    gradeId: 'grade',
    feedbackMessage: '',
    feedbackType: 'info',
  };

  globalThis.XMLHttpRequest = function XMLHttpRequestStub() {
    this.readyState = 0;
    this.status = 200;
    this.responseText = JSON.stringify({ success: true, data: { hasDraft: false, updatedAt: '' } });
    this.timeout = 0;
  };
  globalThis.XMLHttpRequest.prototype.open = function open() {};
  globalThis.XMLHttpRequest.prototype.setRequestHeader = function setRequestHeader() {};
  globalThis.XMLHttpRequest.prototype.send = function send() {
    this.readyState = 4;
    if (typeof this.onreadystatechange === 'function') {
      this.onreadystatechange();
    }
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
    delete globalThis.XMLHttpRequest;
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

  it('切换编辑器后直接保存时，统一提交流程会把当前可见编辑器内容落到真实字段', async () => {
    const { hooks, wangEditorStub, kindEditorStub } = await loadCourseEditHooks();

    hooks.wireUnifiedSubmitSync();
    hooks.setCurrentEditor('wangeditor');
    hooks.setEditorInstances({
      wangEditor: wangEditorStub,
      kindEditor: kindEditorStub,
    });
    wangEditorStub.setHtml('<p>switch-then-save</p>');
    kindEditorStub.html('<p>kind-stale</p>');

    const form = document.getElementById('courseedit-form');
    form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    expect(getMcontentField().value).toBe('<p>switch-then-save</p>');
    expect(kindEditorStub.html()).toBe('<p>switch-then-save</p>');
  });

  it('活动计划助手追加正文后立即保存时，当前编辑器与提交字段保持同一份 canonical content', async () => {
    const { hooks, kindEditorStub } = await loadCourseEditHooks();

    hooks.setCurrentEditor('kindeditor');
    hooks.setEditorInstances({
      kindEditor: kindEditorStub,
    });

    getMcontentField().value = '<p>原正文</p>';
    hooks.setCourseEditContentValue('## AI 活动计划\n- 步骤一');
    hooks.syncEditorsBeforeSubmit();

    expect(getMcontentField().value).toBe('## AI 活动计划\n- 步骤一');
    expect(kindEditorStub.html()).toBe('## AI 活动计划\n- 步骤一');
  });

  it('空内容与纯 Markdown 语法内容保存时，不会被旧的隐藏编辑器状态覆盖', async () => {
    const { hooks, vditorStub, kindEditorStub } = await loadCourseEditHooks();

    hooks.setCurrentEditor('vditor');
    hooks.setVditorReady(true);
    hooks.setEditorInstances({
      vditor: vditorStub,
      kindEditor: kindEditorStub,
    });

    vditorStub.markdown = '```js\nconsole.log(1);\n```';
    vditorStub.html = '<pre><code class="language-js">console.log(1);</code></pre>';
    kindEditorStub.html('<p>stale html</p>');

    hooks.syncEditorsBeforeSubmit();

    expect(getMcontentField().value).toBe('```js\nconsole.log(1);\n```');
    expect(kindEditorStub.html()).toBe('```js\nconsole.log(1);\n```');
  });
});
