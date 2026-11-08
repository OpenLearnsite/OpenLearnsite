import { describe, it, expect } from 'vitest';
import fs from 'node:fs';

const BOARD_PAGE = 'flowchart/index.html';
const HOST_PAGE = 'student/newflowchart.aspx';

/**
 * student/newflowchart.aspx.cs 会把 flowchart/index.html 读成文本，
 * 在 /student/newflowchart.aspx 这个 URL 下原样输出（只替换 <!--FC-CFG-->）。
 * 因此页面里每个相对路径都必须同时适配两种打开方式：
 *   - 直接访问 /flowchart/index.html
 *   - 学生端渲染在 /student/newflowchart.aspx
 */
function resolveScripts(html, pagePath) {
  const srcs = Array.from(html.matchAll(/<script[^>]*\bsrc="([^"]+)"/g)).map((match) => match[1]);
  return srcs.map((src) => ({
    src,
    path: new URL(src, 'http://localhost' + pagePath).pathname,
  }));
}

function repoFile(sitePath) {
  return sitePath.replace(/^\/+/, '');
}

describe('流程图画板的脚本路径：/flowchart/ 与 /student/ 两种打开方式', () => {
  const html = fs.readFileSync(BOARD_PAGE, 'utf8');

  it('所有本地脚本在两种打开方式下都解析到同一个站点路径', () => {
    const fromBoard = resolveScripts(html, '/flowchart/index.html');
    const fromStudent = resolveScripts(html, '/student/newflowchart.aspx');

    expect(fromBoard.length).toBeGreaterThan(0);
    expect(fromBoard.map((item) => item.src)).toEqual(fromStudent.map((item) => item.src));

    fromBoard.forEach((item, index) => {
      // 曾经这里写成 src="pyodide-loader.js"，在学生端被解析成 /student/... 而 404
      expect(item.path, item.src + ' 在学生端解析不一致').toBe(fromStudent[index].path);
    });
  });

  it('pyodide-loader.js 与 python-examples.js 解析到 /flowchart/ 目录', () => {
    const scripts = resolveScripts(html, '/student/newflowchart.aspx');

    const loader = scripts.find((item) => item.src.indexOf('pyodide-loader.js') >= 0);
    const examples = scripts.find((item) => item.src.indexOf('python-examples.js') >= 0);

    expect(loader).toBeTruthy();
    expect(examples).toBeTruthy();
    expect(loader.path).toBe('/flowchart/pyodide-loader.js');
    expect(examples.path).toBe('/flowchart/python-examples.js');
  });

  it('脚本引用的文件在仓库里真实存在', () => {
    resolveScripts(html, '/flowchart/index.html').forEach((item) => {
      expect(fs.existsSync(repoFile(item.path)), item.path + ' 不存在').toBe(true);
    });
  });

  it('Pyodide 引擎目录默认路径在两种打开方式下一致，且引擎文件存在', () => {
    const match = html.match(/pyBase\)\|\|'([^']+)'/);
    expect(match).toBeTruthy();

    const pyBase = match[1];
    const fromBoard = new URL(pyBase, 'http://localhost/flowchart/index.html').pathname;
    const fromStudent = new URL(pyBase, 'http://localhost/student/newflowchart.aspx').pathname;

    expect(fromBoard).toBe(fromStudent);
    expect(fs.existsSync(repoFile(fromBoard) + 'pyodide.js')).toBe(true);
  });

  it('解析器能识别出会把学生端带偏的裸相对路径', () => {
    // 回归样例：以前写成 src="pyodide-loader.js"，
    // 直接打开时是 /flowchart/pyodide-loader.js，学生端却变成 /student/pyodide-loader.js
    const broken = '<script src="pyodide-loader.js"></script>';
    const fromBoard = resolveScripts(broken, '/flowchart/index.html')[0].path;
    const fromStudent = resolveScripts(broken, '/student/newflowchart.aspx')[0].path;

    expect(fromBoard).toBe('/flowchart/pyodide-loader.js');
    expect(fromStudent).toBe('/student/pyodide-loader.js');
    expect(fromBoard).not.toBe(fromStudent);
  });

  it('卡通画板顶部「运行流程图」只展开面板，等待手动播放', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('先不运行，等待手动操作。');
    expect(cartoon).not.toContain('再放一次');
    expect(cartoon).toMatch(/btnRun\.addEventListener\('click', function \(\) \{\s*if[\s\S]*?else startRun\(false\);/);
  });

  it('有教师范例时「清空」变为「恢复范例」', () => {
    const cs = fs.readFileSync('student/newflowchart.aspx.cs', 'utf8');
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cs).toContain('exampleXml');
    expect(standard).toContain('HOST.exampleXml');
    expect(standard).toContain("textContent='恢复范例'");
    expect(cartoon).toContain('restoreHostExample');
    expect(cartoon).toContain("textContent = '恢复范例'");
  });

  it('说明文字覆盖到图形后播放闪光特效', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('flashAbsorbNode');
    expect(cartoon).toContain('.absorb-flash');
    expect(cartoon).toMatch(/absorbedId = absorbTextNode\(drag\.id\);[\s\S]*?flashAbsorbNode\(absorbedId\);/);
  });

  it('说明文字拖到图形上方、未松手时高亮目标图形', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('absorbTargetId');
    expect(cartoon).toContain('.node.absorb-target .node-shape');
    expect(cartoon).toMatch(/var dt = dropTargetFor\(n\);[\s\S]*?absorbTargetId = dt \? dt\.id : null;/);
  });

  it('手动判断选错时提示「选择正确么？」并留在弹窗', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('expectedBranch');
    expect(cartoon).toContain('选择正确么？');
    expect(cartoon).toMatch(/expectedBranch\(p\)[\s\S]*?请重新选择。[\s\S]*?return;/);

    const standard = fs.readFileSync('flowchart/index.html', 'utf8');
    expect(standard).toContain('选择正确么？');
    expect(standard).toMatch(/known&&\(\(lbl==='是'\)!==expected\)[\s\S]*?continue;/);
  });

  it('运行处理框时支持 input(...) 让学生输入变量值', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('function readInput');
    expect(cartoon).toMatch(/function readInput[\s\S]*?prompt\(tip, ''\)/);
    expect(cartoon).toMatch(/\/input\\s\*\\\(\/\.test\(rhs\) \? readInput\(rhs\)/);
  });

  it('判断条件支持中文比较词与全角符号', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    expect(standard).toContain('大于等于|大于或等于|不小于|不低于|不少于');
    expect(cartoon).toContain('大于等于|大于或等于|不小于|不低于|不少于');
    expect(cartoon).toContain('小于等于|小于或等于|不大于|不高于|不超过|不多于');
    expect(cartoon).toContain('是否|是不是');
  });

  it('单步模式选完判断分支后不会自动继续运行', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('runState.playing = !runState.stepMode;');
    expect(cartoon).toMatch(/runState\.stepMode = true;[\s\S]*?runNextStep\(\);/);
  });

  it('输入输出图形的上下端口垂直对齐', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 卡通画板：平行四边形上下端口都取中轴线，左右端口取斜边中点
    expect(cartoon).toMatch(/if \(shape === 'para'\) \{[\s\S]*?if \(p === 'top'\)\s*base = \{ x: cx, y: n\.y \};[\s\S]*?else if \(p === 'bottom'\) base = \{ x: cx, y: n\.y \+ n\.h \};/);
    expect(cartoon).not.toContain('x: cx + k / 2, y: n.y');
    expect(cartoon).not.toContain('x: cx - k / 2, y: n.y + n.h');

    // 标准画板上下端口本来就同 x
    expect(standard).toMatch(/if\(port==='top'\)return \{x:n\.x\+n\.w\/2,y:n\.y\};/);
    expect(standard).toMatch(/if\(port==='bottom'\)return \{x:n\.x\+n\.w\/2,y:n\.y\+n\.h\};/);
  });

  it('卡通画板同一端口的多条流程线合并在一起（出发与汇入都合并）', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('function attachPoint(n, side)');
    expect(cartoon).toContain('var p1 = attachPoint(a, s.fp);');
    expect(cartoon).toContain('var p2 = attachPoint(b, s.tp);');
    expect(cartoon).not.toContain('SPREAD_SHAPES');
  });

  it('卡通画板每一段都能沿主轴拖动（含贴端口的首尾段）', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    expect(cartoon).toContain('handles: handles');
    expect(cartoon).toContain('水平段上下移动');
    expect(cartoon).toContain('垂直段左右移动');
    expect(cartoon).toContain('data-seg="');
    expect(cartoon).toContain('data-axis="');
    expect(cartoon).toMatch(/bendDrag\.startOff \+ delta/);
    expect(cartoon).toContain('data-axis="y"');
    expect(cartoon).toContain('parseSegOffText');
    // 贴着端口的首尾段拖动时端口位置固定，用短板接出
    expect(cartoon).toContain('首段贴着端口：端口固定');
    expect(cartoon).toContain('末段贴着端口：端口固定');
    expect(cartoon).toContain('整条线只有一段、两端都连着端口：两端都固定');
  });

  it('标准画板与卡通画板一致：删除 / 缩放标识、分段拖动、点空白保存、覆盖特效', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 选中图形：右上角删除、右下角缩放
    expect(standard).toContain('del-btn');
    expect(standard).toContain('resize-handle');
    expect(standard).toContain("drag={type:'resize'");

    // 流程线每一段沿主轴拖动
    expect(standard).toContain('function applySegOffsets');
    expect(standard).toContain("'data-seg':h.seg");
    expect(standard).toContain('data-axis');
    expect(standard).toContain("drag={type:'seg'");

    // 编辑文字后点画布空白处直接保存
    expect(standard).toContain('editingCommit');
    expect(standard).toMatch(/if\(editing&&editingCommit\)editingCommit\(\);/);

    // 说明文字拖到图形上：悬停高亮 + 松手闪光
    expect(standard).toContain('absorbHoverId');
    expect(standard).toContain('flashAbsorbNode');
    expect(standard).toContain('.absorb-flash');
    expect(standard).toMatch(/absorbedId=absorbTextNode\(drag\.id\);[\s\S]*?flashAbsorbNode\(absorbedId\);/);

    // 手调过的线形随 mxGraph 存档一起保存
    expect(standard).toContain('fcSegs=');
  });

  it('print 的多参数随存档保存：学生端重新打开学案后代码与输出不退化', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 存档写入：用 URL 安全 base64，存档链路要过服务端 UrlDecode，不能出现 % 和 +
    expect(standard).toContain('b64enc(JSON.stringify(n.outArgs))');
    expect(standard).toContain('window.btoa');
    // 读档还原
    expect(standard).toContain("mxProp(st0,'fcOutArgs')");
    expect(standard).toContain('JSON.parse(b64dec(foa))');
  });

  it('外部脚本带版本号：学生端不会继续使用缓存里的旧加载器', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    expect(standard).toMatch(/pyodide-loader\.js\?v=\d+/);
    expect(standard).toMatch(/python-examples\.js\?v=\d+/);
  });

  it('学生端壳页确实按 /student/ 路径输出画板 HTML（本约定的前提）', () => {
    const cs = fs.readFileSync('student/newflowchart.aspx.cs', 'utf8');

    expect(cs).toContain('~/flowchart/index.html');
    expect(cs).toContain('<!--FC-CFG-->');
    expect(cs).toContain('Response.Write(tpl)');
  });

  it('顶部「运行流程图」先打开窗口并暂停，由学生选择播放或单步', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');
    const block = standard.match(/btn-run'\)\.onclick=function\(\)\{[\s\S]*?\n\};/);

    expect(block).toBeTruthy();
    // 打开后停在起点，给出操作提示
    expect(block[0]).toContain('已就绪：点「▶ 播放」或「⏭ 单步」开始');
    // 不能一打开就自动播放
    expect(block[0]).not.toContain('startRun(true)');
  });

  it('水平折向下的箭头前保留更长的竖直流程线', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    expect(standard).toContain('function inStub(p,tp,S)');
    expect(standard).toContain('var len=Math.min(30,Math.max(16,room-8))');
    // 实际绘制与拖动预览都走同一规则
    expect(standard).toContain('var T=inStub(pb,e.toPort,S)');
    expect(standard).toContain('var T=inStub(p2,tp,S)');
  });

  it('选中流程线与卡通画板一致：高亮 + 分段柄 + 两端改接方块 + 删除按钮', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 选中时线条变蓝加粗
    expect(standard).toContain("stroke:edgeSel?'#3b82f6'");
    // 每段中点一个拖动柄
    expect(standard).toContain("'class':'bend-handle'");
    // 两端方块，可拖动改接
    expect(standard).toContain("'class':'end-handle'");
    expect(standard).toContain("type:'end'");
    // 删除按钮
    expect(standard).toContain("'class':'edge-del'");
    // 点中线条要立刻重绘，否则拖动柄不会出现
    expect(standard).toMatch(/sel=\{kind:'edge',id:eid2\};applySel\(\);positionFab\(\);[\s\S]{0,80}render\(\);/);
  });

  it('每个处理框执行后刷新变量表', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');
    const at = standard.indexOf("logLine('','【处理】'+txt.replace(/\\n/g,' ')+'  →  '+r.name");
    expect(at).toBeGreaterThan(-1);
    // 赋值成功的分支里紧跟 updateVarsUI，变量表才会随单步变化
    expect(standard.slice(at, at + 260)).toContain('updateVarsUI()');
  });

  it('循环回边与「否」分支的线不重叠', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 循环块底部预留空间，回边拐弯与「否」分支顶入的拐点错开
    expect(standard).toContain('LOOP_TAIL=40');
    expect(standard).toContain('bottom:bottom+LOOP_TAIL');
    expect(standard).toContain('fIncr.y+fIncr.h+LOOP_TAIL');
    // 旧存档导入时仍保留同侧进入的兜底
    expect(standard).toContain('function fixLoopPorts(list,elist)');
    expect(standard).toContain('fixLoopPorts(N,E)');
    expect(standard).toContain("e.toPort=(e.fromPort==='right')?'right':'left';");
    expect(standard).toContain("e.fromPort===e.toPort&&(e.fromPort==='right'||e.fromPort==='left')");
  });

  it('嵌套循环的每条回边 / 分支线分到不同车道', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 回边车道：被几层回边包住就往外让 26px
    expect(standard).toContain('function backLaneDepth(p1,T,selfId)');
    expect(standard).toContain('var off=40+26*backLaneDepth(p1,T,selfId)');
    // 分支线车道：判断框被循环包住时，横向出线同样往外错开
    expect(standard).toContain('function nestDepth(node)');
    expect(standard).toContain('26*nestDepth(a)');
    // 回边从目标自身底部出发时，不算占用目标上方
    expect(standard).toContain('if(u.y+u.h>b.y-8)return false;');
  });

  it('「清空」同时清空画布和 Python 代码区', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 画布为空但代码区有内容时也要能清空
    expect(standard).toContain('if(!nodes.length&&!hasCode)return;');
    // 编辑框与 Ace 编辑器都清掉，并复位「有改动」标记，退出编辑不会重建流程图
    expect(standard).toContain("if(aceEd)aceEd.setValue('',-1);");
    expect(standard).toContain('codeEditDirty=false;');
    expect(standard).toContain('userCode=null;chartCode=null;');
  });

  it('判断框左右出线统一 40px 水平段（绘制与拖动预览两处）', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 16 + 24 = 40，嵌套循环再按层数各加 26
    expect((standard.match(/\?24:0/g) || []).length).toBe(2);
    expect(standard).toContain("((a.type==='decision')?24:0)+26*nestDepth(a)");
  });

  it('代码生成的流程图按嵌套层级使用相近底色（经典与彩色配色都生效）', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 生成时记录嵌套层数：循环体、if/else 分支内部逐层 +1
    expect(standard).toContain('function layoutItem(it,cx,y,exits,nest)');
    expect(standard).toContain('if(nest)n.nest=nest;');
    expect(standard).toContain('layoutBlock(it.body,cx,y+D.h+BRANCH_GAP,[],nest+1)');
    expect(standard).toContain('layoutBlock(it.then,cx-col,top2,[],nest+1)');
    expect(standard).toContain('layoutBlock(it.els,cx+col,top2,[],nest+1)');

    // 经典配色与彩色配色各有一套相近底色，按层数循环取色
    expect(standard).toContain('var NEST_FILL={');
    expect(standard).toContain("classic:['#BBD7EE','#86B4DB']");
    expect(standard).toContain("process:['#dbeafe','#bfdbfe']");
    expect(standard).toContain("decision:['#fef3c7','#fde68a']");
    expect(standard).toContain('function nestFillOf(n)');
    expect(standard).toContain('var idx=(d-1)%2;');

    // 所有图形（不只分支图形）都走同一个填充色选择；手动改色优先
    expect(standard).toContain('function fillOf(n)');
    expect(standard).toContain('var fill=fillOf(n);');
    expect(standard).toContain('if(n.color)return n.color;');

    // 嵌套层数随 mxGraph 存档保存 / 还原，重新打开仍保留底色
    expect(standard).toContain("if(n.nest)s+='fcNest='+n.nest+';'");
    expect(standard).toContain("var fne=mxProp(st0,'fcNest')");
  });
});
