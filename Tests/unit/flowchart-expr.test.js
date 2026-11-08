import { describe, it, expect } from 'vitest';
import fs from 'node:fs';
import vm from 'node:vm';

/**
 * 流程图的「运行流程图」用的是页面里的轻量表达式引擎（flowchart/index.html
 * 中 /*==EXPR==*\/ 到 /*==ENDEXPR==*\/ 之间的代码），这里按文件内容取出来单独验证。
 */
function loadExprEngine() {
  const html = fs.readFileSync('flowchart/index.html', 'utf8');
  const start = html.indexOf('/*==EXPR==*/');
  const end = html.indexOf('/*==ENDEXPR==*/');
  expect(start, '缺少 EXPR 起始标记').toBeGreaterThan(-1);
  expect(end, '缺少 EXPR 结束标记').toBeGreaterThan(start);

  const context = vm.createContext({});
  vm.runInContext(html.slice(start, end), context, { filename: 'flowchart/index.html#EXPR' });
  return context;
}

describe('流程图表达式引擎：列表与下标', () => {
  const engine = loadExprEngine();

  it('处理框能写列表赋值', () => {
    const vars = {};
    const result = engine.execStatement('w = [68.4,67.7,66.9,677,68.5,69.2,68.4]', vars);

    expect(result.value).toEqual([68.4, 67.7, 66.9, 677, 68.5, 69.2, 68.4]);
    expect(vars.w.length).toBe(7);
  });

  it('支持 w[i]、w[i+1] 与负数下标', () => {
    const vars = { w: [10, 20, 30], i: 1 };

    expect(engine.evalExpr('w[i]', vars)).toBe(20);
    expect(engine.evalExpr('w[i+1]', vars)).toBe(30);
    expect(engine.evalExpr('w[-1]', vars)).toBe(30);
    expect(engine.evalExpr('[[1,2],[3,4]][1][0]', vars)).toBe(3);
  });

  it('列表元素可以是表达式，也允许末尾多一个逗号', () => {
    const vars = { i: 3 };

    expect(engine.evalExpr('[1, i, w[i]]', { i: 3, w: [7, 8, 9, 10] })).toEqual([1, 3, 10]);
    expect(engine.evalExpr('[1, 2,]', vars)).toEqual([1, 2]);
    expect(engine.evalExpr('[]', vars)).toEqual([]);
  });

  it('字符串也能用下标取字符', () => {
    expect(engine.evalExpr('name[0]', { name: 'abc' })).toBe('a');
  });

  it('下标越界给出看得懂的提示', () => {
    expect(() => engine.evalExpr('w[10]', { w: [1, 2, 3] })).toThrow(
      '下标超出范围了（这个列表只有 3 个元素）'
    );
  });

  it('空列表为假、非空列表为真（与 Python 一致）', () => {
    expect(engine.truthy([])).toBe(false);
    expect(engine.truthy([0])).toBe(true);
  });

  it('支持 Python 的链式比较 26<=w[i]<=130', () => {
    const w = [68.4, 67.7, 66.9, 677];

    expect(engine.evalExpr('26<=w[i]<=130', { w, i: 0 })).toBe(true);
    expect(engine.evalExpr('26<=w[i]<=130', { w, i: 3 })).toBe(false);
    expect(engine.evalExpr('1 < 2 < 3', {})).toBe(true);
    expect(engine.evalExpr('1 < 3 < 2', {})).toBe(false);
  });

  it('支持幂运算 **（右结合，负数按 Python 规则）', () => {
    expect(engine.evalExpr('2**3', {})).toBe(8);
    expect(engine.evalExpr('2**3**2', {})).toBe(512);
    expect(engine.evalExpr('-2**2', {})).toBe(-4);
    expect(engine.evalExpr('2**-2', {})).toBe(0.25);
    expect(engine.evalExpr('(3//2)**2 + 1', {})).toBe(2);
  });

  it('没有比较运算符时仍返回原值，不会变成布尔值', () => {
    expect(engine.evalExpr('i', { i: 3 })).toBe(3);
    expect(engine.evalExpr('w[i]+1', { w: [10, 20], i: 1 })).toBe(21);
  });
});
