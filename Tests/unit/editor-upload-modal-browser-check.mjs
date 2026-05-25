import { chromium } from '@playwright/test';

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage();

await page.route('**/kindeditor/aspnet/file_manager_json.aspx**', async (route) => {
  await route.fulfill({
    status: 200,
    contentType: 'application/json; charset=utf-8',
    body: JSON.stringify({
      moveup_dir_path: '',
      current_dir_path: '',
      current_url: '../store/1001/',
      total_count: 2,
      file_list: [
        {
          is_dir: false,
          has_file: false,
          filesize: 2048,
          is_photo: true,
          filetype: 'png',
          filename: 'board.png',
          datetime: '2026-05-24 10:10:00',
          photo_w: 640,
          photo_h: 360,
        },
        {
          is_dir: false,
          has_file: false,
          filesize: 4096,
          is_photo: false,
          filetype: 'mp4',
          filename: 'demo.mp4',
          datetime: '2026-05-24 10:12:00',
          photo_w: 80,
          photo_h: 80,
        },
      ],
    }),
  });
});

await page.setContent(`
<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <base href="http://localhost/teacher/courseedit.aspx">
  <link rel="stylesheet" href="file:///home/wuxf/Develop/openlearnsite/css/theme/teacher/editor-upload-modal.css">
</head>
<body>
  <main><textarea id="editor"></textarea></main>
</body>
</html>
`);

await page.addScriptTag({ path: '/home/wuxf/Develop/openlearnsite/teacher/editor-upload-modal.js' });
await page.evaluate(() => {
  window.insertedHtml = [];
  window.modal = new window.EditorUploadModal({
    cid: '1001',
    ty: 'Course',
    getCurrentEditor: () => 'vditor',
    vditor: {
      insertValue(value) {
        window.insertedHtml.push(value);
      },
    },
  });
});

await page.evaluate(() => window.modal.open('video'));
await page.click('#EditorUploadVideoBrowse');
await page.waitForSelector('.editor-upload-space__item');
await page.getByText('demo.mp4').click();
await page.click('#EditorUploadModalConfirm');

const videoResult = await page.evaluate(() => ({
  inserted: window.insertedHtml[0] || '',
  modalHidden: document.getElementById('EditorUploadModal').getAttribute('aria-hidden'),
}));

if (!videoResult.inserted.includes('<video') || !videoResult.inserted.includes('../store/1001/demo.mp4')) {
  throw new Error('Uploaded video was not inserted as playable video HTML.');
}
if (videoResult.modalHidden !== 'true') {
  throw new Error('Modal did not close after video insertion.');
}

await page.evaluate(() => window.modal.open('image'));
await page.click('#EditorUploadImageBrowse');
await page.waitForSelector('.editor-upload-space__item');
await page.getByText('board.png').click();
await page.click('#EditorUploadModalConfirm');

const imageResult = await page.evaluate(() => window.insertedHtml[1] || '');
if (!imageResult.includes('<img') || !imageResult.includes('../store/1001/board.png')) {
  throw new Error('Uploaded image was not inserted as image HTML.');
}

await browser.close();
console.log('browser-check-ok');
