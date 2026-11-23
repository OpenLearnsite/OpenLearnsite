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

  it('卡通画板流程线可以汇合到已有流程线的竖直段（T 型）', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    // 找主干线的竖直段与汇合点
    expect(cartoon).toContain('function applySegOff');
    expect(cartoon).toContain('function verticalSegsOf');
    expect(cartoon).toContain('function mergeJunctionOn');
    expect(cartoon).toContain('function mergePoints');
    expect(cartoon).toContain('function findMergeTarget');
    expect(cartoon).toContain('mergeJunctionOn(te, +ed.mergeY || p2.y)');
    // 判断框左右端口先出线再竖直绕到汇合点，不经过目标图形端口
    expect(cartoon).toContain('左右端口：先水平出线，再竖直转到汇合高度');
    expect(cartoon).toContain('handles[mr.handles.length - 1].mergeLast = true;');

    // 汇合线和标准画板一致：末端也画箭头，箭头落在汇合点上
    expect(cartoon).not.toContain("(g.merge && ed.mergeId) ? 'none'");
    expect(cartoon).toContain('var arrow = ed.arrow || \'end\';');
    expect(cartoon).toContain("(arrow === 'none' ? '' : 'marker-end=\"url(#ar-' + key + ')\" ')");
    expect(cartoon).not.toContain("(connect.mergeId ? '' : 'marker-end=\"url(#ar-3b82f6)\" ')");
    expect(cartoon).toContain('data-merge-last');
    expect(cartoon).toContain('bendDrag.mergeLast && bendDrag.axis');
    expect(cartoon).toContain('ed0.mergeId = hitM.e.id;');

    // 拖端口 / 拖终点都能建立汇合；改接回图形会清除汇合
    expect(cartoon).toContain('med.mergeId = mte.id;');
    expect(cartoon).toContain('red.mergeId = rme.id;');
    expect(cartoon).toContain('delete red.mergeId;');

    // 存档保持汇合关系
    expect(cartoon).toMatch(/merge="' \+ thumbEsc\(ed\.mergeId \|\| ''\) \+ '"/);
    expect(cartoon).toMatch(/mergeY="' \+ r2\(\+ed\.mergeY \|\| 0\) \+/);
    expect(cartoon).toContain("b.getAttribute('merge') || null");
  });

  it('卡通画板判断框左右端口向上可连到竖直流程线（落点优先级与走线）', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    // 落点优先级与 flowchart/index.html 一致：
    // 精确落在图形 / 圆点上 → 连图形；否则先判断汇合；再否则才用 90px 就近吸附
    expect(cartoon).toContain('function nodeUnderPoint');
    const pm = cartoon.indexOf('var over = nodeUnderPoint(q.x, q.y, connect.fromId);');
    const mm = cartoon.indexOf('? findMergeTarget(q.x, q.y, connect.rewire', pm);
    const nm = cartoon.indexOf('? nearNodeForConnect(q.x, q.y, connect.fromId)', pm);
    expect(pm).toBeGreaterThan(-1);
    expect(mm).toBeGreaterThan(pm);
    expect(nm).toBeGreaterThan(mm);

    // 判断框左右端口向上连线：先沿端口方向出线，绕到出发图形外侧再进目标，
    // 中段不折回穿过判断框本体；约束不冲突（上下相邻）时仍走直线
    expect(cartoon).toContain('两端约束冲突，中段落回出发端口后方');
    expect(cartoon).toContain('var byY = (p2.y < p1.y) ? srcNode.y - 26 : srcNode.y + srcNode.h + 26;');
    expect(cartoon).toContain('var backV = (d1.y > 0 && midY < p1.y) || (d1.y < 0 && midY > p1.y);');
    expect(cartoon).toContain('orthRoute(p1, d1, p2, d2, ed.segOff || {}, a)');
    expect(cartoon).toContain('orthRoute(p1, d1, portPos(target, tp), PORT_DIR[tp], 0, from)');
  });

  it('卡通画板流程线可以锁定，锁定后删除两端图形流程线仍保留', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    // 流程线设置里有锁定按钮，点击切换锁定状态
    expect(cartoon).toContain('data-act="edge-lock"');
    expect(cartoon).toContain("else if (act === 'edge-lock')");
    expect(cartoon).toContain('ed.lock = !ed.lock;');
    expect(cartoon).toContain("lockBtn.textContent = ed.lock ? '🔓 已锁定（点击解锁）' : '🔒 锁定';");

    // 删除图形时先给锁定的线记录当前位置，再保留这条线
    expect(cartoon).toContain('function freezeEdge');
    expect(cartoon).toContain('edges.forEach(function (ed) {');
    expect(cartoon).toContain('if ((ed.from === nid || ed.to === nid) && ed.lock) freezeEdge(ed);');
    expect(cartoon).toContain('return !((ed.from === nid || ed.to === nid) && !ed.lock);');

    // 两端图形不在了，用删除前的位置继续显示；仍可选中、可删除
    expect(cartoon).toContain('function frozenGeometry');
    expect(cartoon).toContain('function edgeRenderGeom');
    expect(cartoon).toContain('return edgeGeometry(ed) || frozenGeometry(ed);');
    expect(cartoon).toContain('var g = edgeRenderGeom(ed);');
    expect(cartoon).toContain('if (!g.frozen) {');

    // 锁定状态与固定折点随存档保存
    expect(cartoon).toContain('function frozenText');
    expect(cartoon).toContain('function parseFrozenText');
    expect(cartoon).toContain("'\" lock=\"' + (ed.lock ? 1 : 0) +");
    expect(cartoon).toContain("'\" frozen=\"' + thumbEsc(frozenText(ed.frozen)) + '\">' +");
    expect(cartoon).toContain("lock: b.getAttribute('lock') === '1',");
    expect(cartoon).toContain("frozen: parseFrozenText(b.getAttribute('frozen'),");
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

  it('判断框左右出线统一 40px 水平段（绘制、拖动预览与汇合线三处）', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 16 + 24 = 40，嵌套循环再按层数各加 26
    expect((standard.match(/\?24:0/g) || []).length).toBe(3);
    expect(standard).toContain("((a.type==='decision')?24:0)+26*nestDepth(a)");
  });

  it('代码生成的流程图按嵌套层级使用相近底色（经典与彩色配色都生效）', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 生成时记录嵌套层数：循环体、if/else 分支内部逐层 +1
    expect(standard).toContain('function layoutItem(it,cx,y,exits,nest,loop)');
    expect(standard).toContain('if(nest)n.nest=nest;');
    expect(standard).toContain('layoutBlock(it.body,cx,y+D.h+BRANCH_GAP,[],nest+1,wctx)');
    expect(standard).toContain('layoutBlock(it.then,cx-col,top2,[],nest+1,loop)');
    expect(standard).toContain('layoutBlock(it.els,cx+col,top2,[],nest+1,loop)');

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

  it('「运行流程图」的表达式与内置函数走 Pyodide，加载失败才退回简易引擎', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 页面内置的 Python 助手：求值 / 转换输入 / 导出变量表
    expect(standard).toContain('var pyFlow={ready:false,off:false,promise:null,py:null,ns:null,fns:null};');
    expect(standard).toContain('def __fc_run__(mode, code, ns):');
    expect(standard).toContain('def __fc_input__(raw, conv, name, ns):');
    expect(standard).toContain('def __fc_vars__(ns):');
    expect(standard).toContain('function pyFlowSetup(py)');
    // 首次运行才加载引擎；加载失败整轮退回旧 JS 引擎
    expect(standard).toContain('if(!pyRT.loaded)logLine');
    expect(standard).toContain('if(pyFlow.off)return false;');
    expect(standard).toContain('pyFlow.off=true');

    // 三类图形都改用 Python 求值：处理框、输出、判断
    expect(standard).toContain('function execProcessPy(text)');
    expect(standard).toContain('var rp=execProcessPy(txt);');
    expect(standard).toContain("pyFlowRun('str',sa)");
    expect(standard).toContain("pyFlowRun('str',io.expr)");
    expect(standard).toContain("pyFlowRun('bool',cond)");
    // 每次开始运行换干净命名空间，变量不带到下一次
    expect(standard).toContain('function pyFlowReset()');
    expect(standard).toContain('pyFlowReset();run.vars={};run.steps=0;run.cur=findStart();');
  });

  it('输入框按 int/float/str 转换，并随存档保存', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 代码生成：x = int(input()) / float(...) / input() 记住各自的转换方式
    expect(standard).toContain('hint:inputHint(m[3]),conv:m[2]');
    expect(standard).toContain("hint:inputHint(m[2]),conv:'str'");
    expect(standard).toContain('if(it.conv)n.conv=it.conv;');
    // 运行时按 Python 规则转换（手画输入框没写转换时自动识别数字）
    expect(standard).toContain('function pyFlowAskInput(n,io)');
    expect(standard).toContain('pyFlowInput(v,n.conv,io.varName)');
    // 存档保存 / 还原
    expect(standard).toContain("'fcInConv='+n.conv+';'");
    expect(standard).toContain("mxProp(st0,'fcInConv')");
  });

  it('方法调用语句能画成处理框，输入转换方式能还原成 Python 代码', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // name_list.append(x) 这类语句：代码转流程图认它，生成代码也原样保留
    expect(standard).toContain('/* 方法 / 函数调用语句（如 name_list.append(x)）：交给 Python 执行，画成处理框 */');
    expect(standard).toContain('/* 方法 / 函数调用语句（如 name_list.append(x)）原样保留，让 Python 直接执行 */');
    expect(standard).toContain('if(m)return {kind:\'stmt\',type:\'process\',text:t,no:no};');

    // 生成的 Python 代码按输入框的 conv 还原：int / float / 纯 input()
    expect(standard).toContain("var cv=(n.conv==='str')?'':(n.conv==='float'?'float':'int');");
    expect(standard).toContain('var call="input(\'"+pl+"\')";');
  });

  it('结构性语法（def / import / break / continue）能画进流程图并运行', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 解析：import 画成处理框；def 整段跳过并把原始源码存进节点；break/continue 只能在循环里
    expect(standard).toContain('if(/^(import|from)\\s+[\\s\\S]+$/.test(t))return {kind:\'stmt\',type:\'process\',text:t,no:no};');
    expect(standard).toContain('if(/^(import|from)\\s+[\\s\\S]+$/.test(t))return t;');
    expect(standard).toContain('var defSrc=raw.slice(L.no-1,defEnd)');
    expect(standard).toContain('只能写在 while / for 循环里面');
    expect(standard).toContain("if(it.kind==='def')");
    expect(standard).toContain('dn.funcSrc=it.src;');

    // 布局：break / continue 记录所属循环；循环判断框和 for 自增框各带一个循环标记
    expect(standard).toContain("jn.jumpKind=it.brk?'break':'continue';");
    expect(standard).toContain('D.loopTok=wctx.tok;');
    expect(standard).toContain('fIncr.loopTok=fctx.tok;fIncr.loopInc=true;');
    expect(standard).toContain('function resolveJumps(list,elist)');
    expect(standard).toContain('n.jumpTarget=(incs[n.jumpTok]||d).id;');
    expect(standard).toContain('n.jumpTarget=hit?hit.to:null;');

    // 生成代码：break / continue 原样输出，def 的函数体整段输出
    expect(standard).toContain("push(n.id,n.jumpKind==='break'?'break':'continue',indent);");
    expect(standard).toContain('var fsrc=String(n.funcSrc).split');

    // 运行流程图：break / continue 直接跳转，def 交给 Python 执行
    expect(standard).toContain('跳出循环');
    expect(standard).toContain('next={id:null,to:jt.id};');
    expect(standard).toContain("pyFlowRun('exec',n.funcSrc)");
    // 直接跳转没有经过连线，不能去闪一条不存在的线
    expect(standard).toContain('if(next.id)flashEdge(next.id);');

    // 存档保存 / 还原：循环标记、跳转标记与函数体源码
    expect(standard).toContain("'fcLoop='+n.loopTok+';'");
    expect(standard).toContain("'fcJump='+n.jumpTok+';'");
    expect(standard).toContain("'fcFuncSrc='+b64enc(n.funcSrc)+';'");
    expect(standard).toContain("mxProp(st0,'fcLoop')");
    expect(standard).toContain("mxProp(st0,'fcFuncSrc')");
    expect(standard).toContain('nodes=N;edges=E;resolveJumps(N,E);fixLoopPorts(N,E);');
  });

  it('运行 Python 时输入框显示代码里 input 的提示语', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // input('请输入身高：') 的提示语先写到 stdout（没有换行），输入弹窗拿这段文字当提示
    expect(standard).toContain("var tip=String(outPending||'').replace(/\\s+$/,'');");
    expect(standard).toContain('if(cut>=0)tip=tip.slice(cut+1);');
    expect(standard).toContain("var v=window.prompt(tip||'Python 需要输入（input）：');");
  });

  it('列表的下标赋值、del、解包与迭代 for 都能画成流程图', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 下标 / 属性赋值：lst[0] = 5、d['k'] = v
    expect(standard).toContain('m[1].replace(/\\s+/g,\'\')+\' \'+m[2]+\' \'+m[3].trim(),no:no};');
    // 多目标赋值：a, b = b, a
    expect(standard).toContain("m[1].split(',').map(function(s){return s.trim();}).join(', ')+' = '+m[2].trim()");
    // del 不再被拒绝，画成处理框
    expect(standard).toContain('if(/^del\\s+[\\s\\S]+$/.test(t))return {kind:\'stmt\',type:\'process\',text:t,no:no};');
    expect(standard).not.toContain('|assert|del|');

    // 生成 Python 时这些语句原样保留，不会变成注释
    expect(standard).toContain('if(/^del\\s+[\\s\\S]+$/.test(t))return t;');

    // 变量表能定位到被修改的容器 / 被删对象
    expect(standard).toContain("var m=s.match(/^del\\s+([A-Za-z_\\u4e00-\\u9fa5][\\w\\u4e00-\\u9fa5]*)/);");

    // 迭代 for：解析成 iter 项，画成「还有元素?」判断框
    expect(standard).toContain("items.push({kind:'iter',targets:ftg,src:fsrc,body:ifbody,no:L.no});");
    expect(standard).toContain('iD.iterInfo={targets:it.targets,src:it.src,tok:iD.loopTok};');
    expect(standard).toContain("nd('decision',cx,y,'还有元素（'+it.src+'）?',nest)");

    // 迭代型 for 生成 for x in ...: 而不是 while
    expect(standard).toContain("push(n.id,'for '+ii.targets.join(', ')+' in '+ii.src+':',indent);");

    // 运行时用 Python 迭代器逐项取值
    expect(standard).toContain("'def __fc_iter_next__(tok, src, names_json, ns):'");
    expect(standard).toContain("iterNext:py.globals.get('__fc_iter_next__'),");
    expect(standard).toContain('function pyFlowIterNext(info)');
    expect(standard).toContain('res=ir.more;');

    // 循环变量要算进已知变量，输出框才不会把 n 当成文字
    expect(standard).toContain('for(var ti=0;ti<n.iterInfo.targets.length;ti++)v[n.iterInfo.targets[ti]]=1;');

    // 迭代信息随 mxGraph 存档保存与恢复
    expect(standard).toContain("fcIter='+b64enc(JSON.stringify({t:n.iterInfo.targets,s:n.iterInfo.src}))");
    expect(standard).toContain('n.iterInfo={targets:io2.t||[],src:io2.s,tok:n.loopTok||\'\'};');
  });

  it('代码面板支持字号放大缩小、全屏与隐藏', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 字号统一走 CSS 变量：普通代码行、行号、编辑框一起缩放
    expect(standard).toContain('--code-fs:13px');
    expect(standard).toContain('font-size:var(--code-fs,13px)');
    expect(standard).toContain('font-size:calc(var(--code-fs,13px) - 2px)');
    expect(standard).toContain('<button id="codeFontMinus" class="code-mini"');
    expect(standard).toContain('<button id="codeFontPlus" class="code-mini"');

    // 字号变化同步到 Ace 编辑器，并记住上次的选择
    expect(standard).toContain('function setCodeFontSize(px,quiet)');
    expect(standard).toContain("aceEd.setFontSize(codeFontSize+'px')");
    expect(standard).toContain("fontSize:codeFontSize+'px'");
    expect(standard).toContain("localStorage.setItem('fc-code-fs'");

    // 全屏：fixed 铺满，退出后恢复原来的右侧窄栏
    expect(standard).toContain('.code-panel.full{position:fixed;inset:0;width:auto');
    expect(standard).toContain('function setCodeFull(on)');
    expect(standard).toContain("$('codeFullBtn').onclick=function(){setCodeFull(!$('codePanel').classList.contains('full'));};");

    // 隐藏 / 显示：面板里的「隐藏」和顶部「Python 代码」按钮都能切换
    expect(standard).toContain('function hideCodePanel()');
    expect(standard).toContain("$('codeHideBtn').onclick=hideCodePanel;");
    expect(standard).toContain("$('codePanel').classList.remove('hidden');");
  });

  it('判断框左右端口向上连线时不会折回穿过判断框', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 中段候选把出发图形也纳入碰撞检测（目标仍跳过，末段要贴到端口）
    expect(standard).toContain('var skipMid={};skipMid[b.id]=1;');
    expect(standard).toContain('routeMids(S,e.fromPort,T,e.toPort,skipMid)');
    expect(standard).toContain('var mids=routeMids(S,fp,T,tp,skipMid);');
  });

  it('流程线可以汇合到已有流程线的竖直段（T 型）', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 找主干线的竖直段与汇合点
    expect(standard).toContain('function verticalSegs(pts)');
    expect(standard).toContain('function mergeJunction(te,wy,wx)');
    expect(standard).toContain('function mergePts(a,fromPort,J,depth)');

    // 汇合边只画到汇合点，末端同样画箭头；主干线被删 / 改接时退回普通连线
    expect(standard).toContain('if(e.mergeId){');
    expect(standard).toContain('var mr=applySegOffsets(mpts,e.segOff||{});');
    expect(standard).toContain('return {d:roundedOrtho(mr.pts,0),pts:mr.pts,handles:mr.handles,merge:true};');
    expect(standard).toContain("if(h.mergeLast)ha['data-merge-last']='1';");
    expect(standard).toContain("drag.mergeLast&&drag.axis==='y'&&se.mergeId");
    expect(standard).toContain('se.mergeId=hitM.e.id;se.mergeY=hitM.y;');
    expect(standard).not.toContain("if(e.mergeId&&rg.merge)arrowMode='none';");
    expect(standard).toContain("if(arrowMode!=='none')mAttrs['marker-end']='url(#'+mk2+')';");

    // 拖端口 / 拖端点松手时都能建立汇合关系
    expect(standard).toContain('mergeId:teM.id,mergeY:mjM.y');
    expect(standard).toContain('ee1.mergeId=te2.id;ee1.mergeY=mj2.y;');
    expect(standard).toContain('delete ee1.mergeId;delete ee1.mergeY;');

    // 存档导出 / 导入保持汇合关系
    expect(standard).toContain("st+='fcMerge='");
    expect(standard).toContain("var fmg=mxProp(st,'fcMerge');");
    expect(standard).toContain('e.mergeId=tm.id;e.mergeY=e._mergeY||0;');
  });

  it('循环回边汇合到判断框上方的流程线，不直接戳判断框端点', () => {
    const standard = fs.readFileSync('flowchart/index.html', 'utf8');

    // 回边走 T 型汇合：mergeId 指向「进入判断框」的那条线，落点在主干线竖直段的中点
    expect(standard).toContain('function edBack(a,fp,dec,trunk,label){');
    expect(standard).toContain('be.mergeId=trunk.id;be.mergeY=trunkMidY(trunk,dec);');
    expect(standard).toContain('return Math.round((N[i].y+N[i].h+dec.y)/2);');
    expect(standard).toContain("return exits.map(function(p){return ed(p.node,p.port,node,'top',p.label);});");

    // while / for-in / for-range 三种循环都用汇合回边
    expect(standard).toContain('var ins=connectAll(exits,D);');
    expect(standard).toContain('b.exits.forEach(function(p){edBack(p.node,p.port,D,trunk,p.label);});');
    expect(standard).toContain('ib.exits.forEach(function(p){edBack(p.node,p.port,iD,iTrunk,p.label);});');
    expect(standard).toContain("edBack(fIncr,'bottom',fD,fTrunk);");

    // 回边车道放在所有图形外侧，和图形保持 30px；嵌套循环各走各的车道
    expect(standard).toContain('var MERGE_CLEAR=30;');
    expect(standard).toContain('function laneBounds(y0,y1)');
    expect(standard).toContain('var off=MERGE_CLEAR+26*(maxLoopNest()-(depth||0));');
    expect(standard).toContain('var lanes=(S.x<=J.x)?[b.minX-off,b.maxX+off]:[b.maxX+off,b.minX-off];');
    expect(standard).toContain('mergePts(a,e.fromPort,mj,(dn&&dn.nest)||0)');
    // 主干线被端点短段切开的几截接成一整条，汇合点才落在中间
    expect(standard).toContain('out.splice(j,1);changed=true;break;');
    // 循环判断框前多留 20px，汇合点到上下图形都有 30px
    expect(standard).toContain('LOOP_TAIL=40,LOOP_DROP=20;');
    expect(standard).toContain('y+=LOOP_DROP;');
    expect(standard).toContain('y+fn0.h+GAP+LOOP_DROP');
  });

  it('卡通画板顶部「自动对齐」右侧有示例下拉，可载入顺序 / 分支 / 循环三个示例', () => {
    const cartoon = fs.readFileSync('flowchart/cartoon.html', 'utf8');

    // 位置：紧挨在「自动对齐」右侧
    expect(cartoon.indexOf('id="btn-snap"')).toBeLessThan(cartoon.indexOf('id="exampleSelect"'));
    expect(cartoon.indexOf('id="exampleSelect"')).toBeLessThan(cartoon.indexOf('id="btn-run"'));
    expect(cartoon).toContain('<select class="example-select" id="exampleSelect"');
    expect(cartoon).toContain('<option value="sequence">顺序结构</option>');
    expect(cartoon).toContain('<option value="branch">分支结构</option>');
    expect(cartoon).toContain('<option value="loop">循环结构</option>');

    // 三个示例的图形与连线与 fix/liu.html 一致
    expect(cartoon).toContain('var EXAMPLES = {');
    expect(cartoon).toContain('function buildExample(key)');
    expect(cartoon).toContain('function loadExample(key)');
    expect(cartoon).toContain("var s2 = N('process', CX, 160, '起床');");
    expect(cartoon).toContain("E(b3, 'left', b4, 'top', '是', 30, -18);");
    expect(cartoon).toContain("E(b3, 'right', b5, 'top', '否', -30, -18);");
    expect(cartoon).toContain("E(l3, 'left', l2, 'left', '否', -42, 0);");
    // 循环结构的「否」汇合到「开始 → 做一道题」竖线高处，从上方落进上方图形
    expect(cartoon).toContain('if (back && trunk) { back.mergeId = trunk.id; back.mergeY = l2.y - 26; }');

    // 载入示例前会确认替换画布，载入后重置历史并居中
    expect(cartoon).toContain("!confirm('载入「' + ex.name + '」示例会替换当前画布，继续吗？')");
    expect(cartoon).toContain('centerContent();');
    expect(cartoon).toContain("exampleSelect.addEventListener('change'");
  });
});
