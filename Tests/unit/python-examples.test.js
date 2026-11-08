import { describe, it, expect, beforeEach, vi } from 'vitest';
import fs from 'node:fs';
import vm from 'node:vm';

function loadExamplesModule() {
  const source = fs.readFileSync('flowchart/python-examples.js', 'utf8');
  vm.runInThisContext(source, { filename: 'flowchart/python-examples.js' });
  return window.FCPythonExamples;
}

function mountSelect(keys) {
  document.body.innerHTML = [
    '<select id="exampleSelect">',
    '  <option value="">📖 示例…</option>',
    ...keys.map((key) => '<option value="' + key + '">' + key + '</option>'),
    '</select>',
  ].join('');
  return document.getElementById('exampleSelect');
}

function choose(select, value) {
  select.value = value;
  select.dispatchEvent(new Event('change', { bubbles: true }));
}

describe('FCPythonExamples.EXAMPLES', () => {
  beforeEach(() => {
    delete window.FCPythonExamples;
  });

  it('包含 7 个示例，且每个示例代码都是非空字符串', () => {
    const { EXAMPLES } = loadExamplesModule();

    expect(Object.keys(EXAMPLES)).toEqual(['sum', 'odd', 'gcd', 'prime', 'table', 'fib', 'sort']);
    Object.keys(EXAMPLES).forEach((key) => {
      expect(typeof EXAMPLES[key]).toBe('string');
      expect(EXAMPLES[key].trim().length).toBeGreaterThan(0);
    });
  });

  it('可同步成流程图的示例覆盖赋值、while、if/else 与嵌套 for', () => {
    const { EXAMPLES } = loadExamplesModule();

    expect(EXAMPLES.sum).toContain('while i < 5:');
    expect(EXAMPLES.sum).toContain('print(sum)');
    expect(EXAMPLES.odd).toContain('if n % 2 == 0:');
    expect(EXAMPLES.odd).toContain('else:');
    expect(EXAMPLES.gcd).toContain('while a != b:');
    expect(EXAMPLES.table).toContain('for i in range(1, 10):');
    expect(EXAMPLES.table).toContain('for j in range(1, i + 1):');
  });

  it('完整 Python 示例使用 def / 列表 / import，交给 🐍 运行 Python', () => {
    const { EXAMPLES } = loadExamplesModule();

    expect(EXAMPLES.fib).toContain('import math');
    expect(EXAMPLES.fib).toContain('def fib(n):');
    expect(EXAMPLES.sort).toContain('nums = [5, 2, 8, 1, 9, 3]');
    expect(EXAMPLES.sort).toContain("print('排序结果：', nums)");
  });
});

describe('FCPythonExamples.bindExampleSelect', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    delete window.FCPythonExamples;
    delete window.FCPythonLoader;
  });

  it('选中示例后把代码交给 loadCode，并把下拉复位到「示例…」', () => {
    const { bindExampleSelect, EXAMPLES } = loadExamplesModule();
    const select = mountSelect(['sum', 'sort']);
    const loadCode = vi.fn();

    bindExampleSelect(select, loadCode);
    choose(select, 'sum');

    expect(loadCode).toHaveBeenCalledTimes(1);
    expect(loadCode).toHaveBeenCalledWith(EXAMPLES.sum, 'sum');
    expect(select.value).toBe('');
  });

  it('连续选择多个示例都能生效', () => {
    const { bindExampleSelect, EXAMPLES } = loadExamplesModule();
    const select = mountSelect(['sum', 'sort']);
    const loadCode = vi.fn();

    bindExampleSelect(select, loadCode);
    choose(select, 'sum');
    choose(select, 'sort');

    expect(loadCode.mock.calls[1]).toEqual([EXAMPLES.sort, 'sort']);
  });

  it('选择占位项（空值）时不加载任何代码', () => {
    const { bindExampleSelect } = loadExamplesModule();
    const select = mountSelect(['sum']);
    const loadCode = vi.fn();

    bindExampleSelect(select, loadCode);
    choose(select, '');

    expect(loadCode).not.toHaveBeenCalled();
  });

  it('未知 key 被忽略，但下拉仍然复位', () => {
    const { bindExampleSelect } = loadExamplesModule();
    const select = mountSelect(['nope']);
    const loadCode = vi.fn();

    bindExampleSelect(select, loadCode);
    choose(select, 'nope');

    expect(loadCode).not.toHaveBeenCalled();
    expect(select.value).toBe('');
  });

  it('没有下拉框时安全返回 null', () => {
    const { bindExampleSelect } = loadExamplesModule();

    expect(bindExampleSelect(null, vi.fn())).toBeNull();
    expect(bindExampleSelect(undefined, vi.fn())).toBeNull();
  });

  it('可传入自定义示例表，供后续扩展', () => {
    const { bindExampleSelect } = loadExamplesModule();
    const select = mountSelect(['custom']);
    const loadCode = vi.fn();

    bindExampleSelect(select, loadCode, { custom: 'print("hi")' });
    choose(select, 'custom');

    expect(loadCode).toHaveBeenCalledWith('print("hi")', 'custom');
  });
});

describe('flowchart/index.html 与示例库保持一致', () => {
  it('下拉里的每个选项都能在 EXAMPLES 里找到对应代码', () => {
    const html = fs.readFileSync('flowchart/index.html', 'utf8');
    const selectBlock = html.match(/<select[^>]*id="exampleSelect"[\s\S]*?<\/select>/);

    expect(selectBlock).toBeTruthy();

    const options = Array.from(selectBlock[0].matchAll(/<option value="([^"]*)"/g))
      .map((match) => match[1])
      .filter(Boolean);

    const { EXAMPLES } = loadExamplesModule();
    expect(options.sort()).toEqual(Object.keys(EXAMPLES).sort());
  });

  it('页面通过外部脚本引用了示例库', () => {
    const html = fs.readFileSync('flowchart/index.html', 'utf8');

    // 用 ../flowchart/ 前缀：页面既可从 /flowchart/index.html 打开，
    // 也会被 student/newflowchart.aspx 以 /student/ 路径原样输出
    // 允许带版本号查询串（用于避开学生机浏览器缓存的旧脚本）
    expect(html).toMatch(/<script src="\.\.\/flowchart\/python-examples\.js(\?v=[^"]*)?"/);
    expect(html).toContain('FCPythonExamples.bindExampleSelect');
  });
});
