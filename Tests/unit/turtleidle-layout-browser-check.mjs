import { chromium } from '@playwright/test';
import fs from 'node:fs';

const css = fs.readFileSync('code/idleturtle.css', 'utf8');

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage();

async function loadLayout(width) {
  await page.setViewportSize({ width, height: 768 });
  await page.setContent(`
<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <style>${css}</style>
</head>
<body>
  <div class="main">
    <div class="description"><h2>Python 绘图</h2><div id="content">说明文字</div></div>
    <div id="editor"><div class="ace_editor">print("hello")</div></div>
    <div class="right"><div id="cv" class="cvdiv"></div></div>
  </div>
</body>
</html>
`);
}

function assertNoHorizontalOverlap(rects) {
  if (rects.description.right > rects.editor.left) {
    throw new Error('Description overlaps editor.');
  }
  if (rects.editor.right > rects.right.left) {
    throw new Error('Editor overlaps drawing panel.');
  }
}

await loadLayout(1366);
const desktopRects = await page.evaluate(() => {
  const read = (selector) => {
    const rect = document.querySelector(selector).getBoundingClientRect();
    return {
      left: rect.left,
      right: rect.right,
      top: rect.top,
      bottom: rect.bottom,
      width: rect.width,
      height: rect.height,
    };
  };
  return {
    description: read('.description'),
    editor: read('#editor'),
    right: read('.right'),
    canvas: read('#cv'),
  };
});

assertNoHorizontalOverlap(desktopRects);
if (desktopRects.editor.width < 360) {
  throw new Error('Desktop editor column is too narrow.');
}
if (desktopRects.canvas.width > 602 || desktopRects.canvas.height > 600) {
  throw new Error('Canvas exceeds the intended drawing panel size.');
}

await loadLayout(1024);
const narrowRects = await page.evaluate(() => {
  const editor = document.querySelector('#editor').getBoundingClientRect();
  const right = document.querySelector('.right').getBoundingClientRect();
  return {
    editorBottom: editor.bottom,
    rightTop: right.top,
    editorWidth: editor.width,
  };
});

if (narrowRects.editorWidth < 360) {
  throw new Error('Narrow editor column is too narrow.');
}
if (narrowRects.rightTop < narrowRects.editorBottom) {
  throw new Error('Narrow drawing panel should move below the editor row.');
}

await browser.close();
console.log('turtleidle-layout-check-ok');
