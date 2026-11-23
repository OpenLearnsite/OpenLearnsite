import { describe, it, expect } from 'vitest';
import fs from 'node:fs';
import vm from 'node:vm';
import path from 'node:path';

const INDEX = 'mmake/index.html';
const SHELL = 'student/mmake.aspx.cs';
const VIEW = 'student/mmakeview.aspx.cs';
const BRIDGE = 'mmake/host-bridge.js';
const TEXTBOOK = 'mmake/js/textbook-examples.js';
const PY2BLOCKS = 'mmake/js/py2blocks.js';
const XFYUN_JS = 'mmake/js/xfyun.js';

/**
 * 硬件模拟的学生页是一个「薄壳」：student/mmake.aspx.cs 读出 mmake/index.html
 * 原文后注入 window.__MMAKE_CFG，再由 host-bridge.js 接管保存 / 只读 / 入口隐藏。
 * 这里守住三条最容易回归的约定：
 *   1) index.html 必须保留占位注释，否则服务端注入会落空；
 *   2) 薄壳必须注入 <base href=".../mmake/">，否则裸相对路径在 /student/ 下会 404；
 *   3) host-bridge.js 仍然是「读 __MMAKE_CFG + 定时保存 + 载入 mxml」的实现。
 */
function assetsOf(html) {
  const tags = html.match(/<(?:script|link)[^>]*>/g) || [];
  const urls = tags
    .map((tag) => tag.match(/(?:src|href)="([^"]+)"/))
    .filter(Boolean)
    .map((match) => match[1])
    .filter((url) => !/^(https?:)?\/\//.test(url) && !url.startsWith('data:'));

  return urls.map((url) => ({
    url,
    path: new URL(url, 'http://localhost/mmake/index.html').pathname,
  }));
}

describe('硬件模拟静态资源：mmake/ 目录', () => {
  const html = fs.readFileSync(INDEX, 'utf8');

  it('保留了服务端注入用的占位注释', () => {
    expect(html).toContain('<!--MMAKE-CFG-->');
  });

  it('引入了平台宿主桥（脚本与样式）', () => {
    const urls = assetsOf(html).map((item) => item.url);
    expect(urls.some((url) => url.startsWith('host-bridge.js'))).toBe(true);
    expect(urls.some((url) => url.startsWith('host-bridge.css'))).toBe(true);
  });

  it('引用的本地资源在 mmake/ 下真实存在', () => {
    assetsOf(html).forEach((item) => {
      const file = item.path.replace(/^\/mmake\//, 'mmake/');
      expect(fs.existsSync(file), item.url + ' 不存在').toBe(true);
    });
  });

  it('资源路径全部相对 mmake/ 根（配合薄壳注入的 <base>）', () => {
    assetsOf(html).forEach((item) => {
      expect(item.path.startsWith('/mmake/'), item.url + ' 不在 mmake/ 下').toBe(true);
    });
  });
});

describe('学生端薄壳页：student/mmake.aspx.cs 与 mmakeview.aspx.cs', () => {
  it('薄壳注入 <base href> 指向 /mmake/ 并替换占位注释', () => {
    const cs = fs.readFileSync(SHELL, 'utf8');
    expect(cs).toContain('<!--MMAKE-CFG-->');
    expect(cs).toContain('ResolveUrl("~/mmake/")');
    expect(cs).toContain('window.__MMAKE_CFG');
    expect(cs).toContain('Response.Write(tpl)');
  });

  it('学生页暂不放出「同学作品」入口', () => {
    const cs = fs.readFileSync(SHELL, 'utf8');
    expect(cs).not.toContain('mmakegallery.aspx');
    expect(cs).toContain('galleryUrl:');
  });

  it('把教师上传的示例工程透传给工作台「示例」菜单', () => {
    const cs = fs.readFileSync(SHELL, 'utf8');
    expect(cs).toContain('Mexample');
    expect(cs).toContain('exampleXml');
    const js = fs.readFileSync(BRIDGE, 'utf8');
    expect(js).toContain('injectTeacherExample');
    expect(js).toContain('examples-menu');
  });

  it('硬件模拟重复保存覆盖同名文件，不随自动保存累积旧文件', () => {
    const works = fs.readFileSync('App_Code/Bll/Works.cs', 'utf8');
    expect(works).toContain('string OnlyFileName = Wnum + "_" + Wcid + "_" + Wmid;');
  });

  it('只读预览页复用同一份画板并强制只读', () => {
    const cs = fs.readFileSync(VIEW, 'utf8');
    expect(cs).toContain('~/mmake/index.html');
    expect(cs).toContain('readonly:true');
    expect(cs).toContain('saveUrl:\'\'');
  });
});

describe('宿主桥 host-bridge.js', () => {
  const js = fs.readFileSync(BRIDGE, 'utf8');

  it('读取平台配置并按间隔自动保存', () => {
    expect(js).toContain('__MMAKE_CFG');
    expect(js).toContain('autosaveSeconds');
    expect(js).toContain('sendBeacon');
  });

  it('嵌入平台页面时隐藏版权，独立工作台保留', () => {
    const page = fs.readFileSync(INDEX, 'utf8');

    expect(page).toContain('id="status-right"');
    expect(js).toMatch(/function applyHostStatus\(\)[\s\S]*?!global\.__MMAKE_CFG[\s\S]*?status-right/);
  });

  it('载入已有工程时先剥离 mxml 里的 meta 注释', () => {
    expect(js).toContain('ZKB.Project.parse');
    expect(js).toContain('Blockly.getMainWorkspace');
  });

  it('从工作区 SVG 生成缩略图', () => {
    expect(js).toContain('svgToPng');
    expect(js).toContain("toDataURL('image/png')");
  });

  it('AI 能力与 AI 设置入口分别受 allowAI / allowAIConfig 控制', () => {
    expect(js).toContain('allowAIConfig');
    expect(js).toContain('btn-ai-cfg');
    expect(js).toContain('ai-cfg-mask');
  });

  it('教材入口只在有示例数据时放出（.tb-off）', () => {
    expect(js).toContain('TEXTBOOK_GROUPS');
    expect(js).toContain('tb-off');
  });

  it('本地缓存按「身份 + 学案」隔离，只读页不读写缓存', () => {
    const shellSrc = fs.readFileSync(SHELL, 'utf8');
    const storeSrc = fs.readFileSync('mmake/js/store.js', 'utf8');
    const appSrc = fs.readFileSync('mmake/js/app.js', 'utf8');
    expect(shellSrc).toContain('userKey:');
    expect(shellSrc).toContain('cook0.Snum');
    expect(storeSrc).toContain('zkb_ns_');
    expect(storeSrc).toContain('nkey(');
    expect(storeSrc).toContain("zkb_store_' + NS");
    expect(appSrc).toContain('__MMAKE_CFG.readonly');
  });

  it('Web Serial 不可用时区分 file://、非安全上下文与浏览器不支持', () => {
    const ser = fs.readFileSync('mmake/js/serial-link.js', 'utf8');
    expect(ser).toContain('isSecureContext');
    expect(ser).toContain("loc.protocol === 'file:'");
    expect(ser).toContain('此网站非https无法连接设备。');
    expect(js).toContain('unsupportedReason');
  });

  it('空白新工程显示画布引导，放下积木后移除', () => {
    const css = fs.readFileSync('mmake/host-bridge.css', 'utf8');
    expect(js).toContain('showEmptyHint');
    expect(js).toContain('mmake-empty-hint');
    expect(css).toContain('.mmake-empty-hint');
  });
});

/**
 * 第六十轮同步：画笔 / 蓝牙 / MQTT 与舞台存档，均落在同一份工作台，
 * 学生学案、只读预览、帮助中心静态入口都会一起生效。
 */
describe('第六十轮：画笔 / 蓝牙 / MQTT 与舞台存档', () => {
  const page = fs.readFileSync(INDEX, 'utf8');
  const toolbox = fs.readFileSync('mmake/js/toolbox.js', 'utf8');
  const defs = fs.readFileSync('mmake/js/blocks-defs.js', 'utf8');
  const appSrc = fs.readFileSync('mmake/js/app.js', 'utf8');
  const stageSrc = fs.readFileSync('mmake/js/stage.js', 'utf8');

  it('工具箱注册了画笔、蓝牙、MQTT 三个拓展分类', () => {
    expect(toolbox).toContain('pen: {');
    expect(toolbox).toContain('ble: {');
    expect(toolbox).toContain('mqtt: {');
    expect(toolbox).toContain('zk_pen_down');
    expect(toolbox).toContain('zk_ble_hid');
    expect(toolbox).toContain('zk_siot_init');
  });

  it('对应积木定义与设备卡片存在', () => {
    expect(defs).toContain("def('zk_pen_down'");
    expect(defs).toContain("def('zk_ble_hid'");
    expect(defs).toContain("def('zk_mqtt_pub'");
    const devices = fs.readFileSync('mmake/js/devices.js', 'utf8');
    expect(devices).toContain('pen:');
    expect(devices).toContain('ble:');
    expect(devices).toContain('mqtt:');
  });

  it('MQTT 虚拟消息总线随页面一起加载', () => {
    expect(page).toContain('js/mqtt-bus.js');
    expect(fs.existsSync('mmake/js/mqtt-bus.js')).toBe(true);
    expect(fs.readFileSync('mmake/js/mqtt-bus.js', 'utf8')).toContain('ZKB.MqttBus');
  });

  it('舞台元素与画笔轨迹随工程保存 / 恢复', () => {
    expect(stageSrc).toContain('function serialize()');
    expect(stageSrc).toContain('function restore(data)');
    expect(appSrc).toContain('ZKB.Stage.serialize');
    expect(appSrc).toContain('ZKB.Stage.restore');
  });

  it('平台集成未被上游覆盖：宿主桥与只读保护仍在', () => {
    expect(page).toContain('host-bridge.js');
    expect(page).toContain('<!--MMAKE-CFG-->');
    expect(appSrc).toContain('__MMAKE_CFG.readonly');
    expect(appSrc).toContain('unsupportedReason');
    const wire = fs.readFileSync('mmake/js/wirelib.js', 'utf8');
    expect(wire).toContain('mmakeThumb');
    expect(wire).toContain('mmake-fallback');
    expect(wire).not.toContain('hwThumb');
  });
});

/**
 * 教材（湘科版六年级）示例：v2 由项目组自建数据。
 * 关键约定是「每条示例都能被 Py2Blocks 反解成积木」——
 * 数据写错一个语法，学生在课堂上就只能看到一坨代码，所以这里真跑一遍反解。
 */
describe('教材示例：mmake/js/textbook-examples.js', () => {
  const ctx = vm.createContext({ });
  ctx.window = ctx;
  vm.runInContext(fs.readFileSync(TEXTBOOK, 'utf8'), ctx);
  vm.runInContext(fs.readFileSync(PY2BLOCKS, 'utf8'), ctx);
  const ZKB = ctx.ZKB;

  it('导出目录与源码读取接口', () => {
    expect(Array.isArray(ZKB.TEXTBOOK_GROUPS)).toBe(true);
    expect(ZKB.TEXTBOOK_GROUPS.length).toBeGreaterThan(0);
    expect(typeof ZKB.TEXTBOOK_PY).toBe('function');
  });

  it('覆盖六年级上、下册并给出单元与活动', () => {
    const books = ZKB.TEXTBOOK_GROUPS.map((g) => g.book);
    expect(books).toContain('六年级上册');
    expect(books).toContain('六年级下册');
    ZKB.TEXTBOOK_GROUPS.forEach((g) => {
      expect(g.unit).toBeTruthy();
      expect(g.items.length).toBeGreaterThan(0);
      g.items.forEach((it) => {
        expect(it.act).toBeTruthy();
        expect(it.file).toMatch(/\.py$/);
      });
    });
  });

  it('每个活动的源码都存在，且能反解成积木（不降级成整段代码）', () => {
    ZKB.TEXTBOOK_GROUPS.forEach((g) => {
      g.items.forEach((it) => {
        const py = ZKB.TEXTBOOK_PY(it.file);
        expect(py, it.file + ' 源码缺失').toBeTruthy();
        const xml = ZKB.Py2Blocks._xmlOf(py);
        expect(xml.startsWith('ERR'), it.file + ' 反解失败：' + xml).toBe(false);
        expect(xml.length, it.file + ' 没有生成积木').toBeGreaterThan(0);
      });
    });
  });
});

/**
 * 讯飞 AI 凭据：按教师账号存库（Teacher.Txfyun），学生端由服务端注入。
 */
describe('讯飞 AI 凭据：按教师账号', () => {
  const shell = fs.readFileSync(SHELL, 'utf8');
  const view = fs.readFileSync(VIEW, 'utf8');

  it('数据库迁移 1.9.4.29 给 Teacher 增加 Txfyun 列', () => {
    const grade = fs.readFileSync('App_Code/Utility/UpdateGrade.cs', 'utf8');
    expect(grade).toContain('UpdateTable19429');
    expect(grade).toContain('ColumnExists("Teacher", "Txfyun")');
    const migration = fs.readFileSync('App_Code/Utility/DbMigration.cs', 'utf8');
    expect(migration).toContain('"1.9.4.29"');
    expect(migration).toContain('UpdateTable19429');
  });

  it('XfyunTask 走单列按需读写，缺列时安全降级', () => {
    const cs = fs.readFileSync('App_Code/Common/XfyunTask.cs', 'utf8');
    expect(cs).toContain('public static bool Ready()');
    expect(cs).toContain('public static string Get(int hid)');
    expect(cs).toContain('public static bool Save(int hid');
    expect(cs).toContain('public static bool Clear(int hid)');
    expect(cs).toContain('select Txfyun from Teacher where Hid=@hid');
  });

  it('教师端有「讯飞 AI 设置」页面并可保存到本账号', () => {
    const page = fs.readFileSync('teacher/xfyun.aspx', 'utf8');
    const code = fs.readFileSync('teacher/xfyun.aspx.cs', 'utf8');
    expect(page).toContain('TxtAppId');
    expect(page).toContain('TxtSpeechKey');
    expect(page).toContain('TxtTextKey');
    expect(page).toContain('TxtImageKey');
    expect(code).toContain('XfyunTask.Save');
    expect(code).toContain('XfyunTask.Ready');
  });

  it('学生页按授课教师取凭据并注入，同时不显示 AI 设置入口', () => {
    expect(shell).toContain('XfyunTask.Get');
    expect(shell).toContain('Courses().GetModel(cid)');
    expect(shell).toContain('xfyun:');
    expect(shell).toContain('allowAI:true,');
    expect(shell).toContain('allowAIConfig:false,');
    expect(shell).toContain('allowExamples:false,');
    /* 只读展示页仍然不给 AI 调用 */
    expect(view).toContain('allowAI:false,');
  });

  it('前端优先使用宿主注入的教师凭据', () => {
    const js = fs.readFileSync(XFYUN_JS, 'utf8');
    expect(js).toContain('hostCreds');
    expect(js).toContain('__MMAKE_CFG');
    expect(js).toContain('fromHost');
  });
});

/**
 * 工作台与相关页面已经统一改用 Mmake 命名，代码里不允许再出现旧的 hwsim / HW 标识
 * （历史数据库里的 Wtype/Mfiletype 值按约定不做迁移，但代码本身不再写旧名）。
 */
describe('命名收口：代码中不再残留 hwsim / HW', () => {
  const ROOTS = ['student', 'teacher', 'App_Code', 'mmake'];
  const EXTS = /\.(cs|aspx|ashx|js|css)$/i;

  it('业务代码、页面与工作台脚本均无 hwsim 字样', () => {
    const hits = [];
    const walk = (dir) => {
      for (const name of fs.readdirSync(dir)) {
        if (name === 'vendor') { continue; }
        const p = path.join(dir, name);
        const st = fs.statSync(p);
        if (st.isDirectory()) { walk(p); continue; }
        if (EXTS.test(name) && /(hwsim|__HW_CFG|HW-CFG|HwTask)/i.test(fs.readFileSync(p, 'utf8'))) { hits.push(p); }
      }
    };
    ROOTS.forEach(walk);
    expect(hits, '仍残留 hwsim：' + hits.join('、')).toEqual([]);
  });
});
