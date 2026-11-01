import { describe, it, expect } from 'vitest';
import fs from 'node:fs';

const INDEX = 'hwsim/index.html';
const SHELL = 'student/hwsim.aspx.cs';
const VIEW = 'student/hwsimview.aspx.cs';
const BRIDGE = 'hwsim/host-bridge.js';

/**
 * 硬件模拟的学生页是一个「薄壳」：student/hwsim.aspx.cs 读出 hwsim/index.html
 * 原文后注入 window.__HW_CFG，再由 host-bridge.js 接管保存 / 只读 / 入口隐藏。
 * 这里守住三条最容易回归的约定：
 *   1) index.html 必须保留占位注释，否则服务端注入会落空；
 *   2) 薄壳必须注入 <base href=".../hwsim/">，否则裸相对路径在 /student/ 下会 404；
 *   3) host-bridge.js 仍然是「读 __HW_CFG + 定时保存 + 载入 mxml」的实现。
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
    path: new URL(url, 'http://localhost/hwsim/index.html').pathname,
  }));
}

describe('硬件模拟静态资源：hwsim/ 目录', () => {
  const html = fs.readFileSync(INDEX, 'utf8');

  it('保留了服务端注入用的占位注释', () => {
    expect(html).toContain('<!--HW-CFG-->');
  });

  it('引入了平台宿主桥（脚本与样式）', () => {
    const urls = assetsOf(html).map((item) => item.url);
    expect(urls.some((url) => url.startsWith('host-bridge.js'))).toBe(true);
    expect(urls.some((url) => url.startsWith('host-bridge.css'))).toBe(true);
  });

  it('引用的本地资源在 hwsim/ 下真实存在', () => {
    assetsOf(html).forEach((item) => {
      const file = item.path.replace(/^\/hwsim\//, 'hwsim/');
      expect(fs.existsSync(file), item.url + ' 不存在').toBe(true);
    });
  });

  it('资源路径全部相对 hwsim/ 根（配合薄壳注入的 <base>）', () => {
    assetsOf(html).forEach((item) => {
      expect(item.path.startsWith('/hwsim/'), item.url + ' 不在 hwsim/ 下').toBe(true);
    });
  });
});

describe('学生端薄壳页：student/hwsim.aspx.cs 与 hwsimview.aspx.cs', () => {
  it('薄壳注入 <base href> 指向 /hwsim/ 并替换占位注释', () => {
    const cs = fs.readFileSync(SHELL, 'utf8');
    expect(cs).toContain('<!--HW-CFG-->');
    expect(cs).toContain('ResolveUrl("~/hwsim/")');
    expect(cs).toContain('window.__HW_CFG');
    expect(cs).toContain('Response.Write(tpl)');
  });

  it('学生页按教师开关决定是否给「同学作品」入口', () => {
    const cs = fs.readFileSync(SHELL, 'utf8');
    expect(cs).toContain('HwTask.GetShare');
    expect(cs).toContain('hwsimgallery.aspx');
    expect(cs).toContain('galleryUrl');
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
    expect(cs).toContain('~/hwsim/index.html');
    expect(cs).toContain('readonly:true');
    expect(cs).toContain('saveUrl:\'\'');
  });
});

describe('宿主桥 host-bridge.js', () => {
  const js = fs.readFileSync(BRIDGE, 'utf8');

  it('读取平台配置并按间隔自动保存', () => {
    expect(js).toContain('__HW_CFG');
    expect(js).toContain('autosaveSeconds');
    expect(js).toContain('sendBeacon');
  });

  it('载入已有工程时先剥离 mxml 里的 meta 注释', () => {
    expect(js).toContain('ZKB.Project.parse');
    expect(js).toContain('Blockly.getMainWorkspace');
  });

  it('从工作区 SVG 生成缩略图', () => {
    expect(js).toContain('svgToPng');
    expect(js).toContain("toDataURL('image/png')");
  });
});
