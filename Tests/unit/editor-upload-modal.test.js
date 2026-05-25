import { describe, it, expect, beforeEach, vi } from 'vitest';
import fs from 'node:fs';
import vm from 'node:vm';

function loadEditorUploadModal() {
  const source = fs.readFileSync('teacher/editor-upload-modal.js', 'utf8');
  vm.runInThisContext(source, { filename: 'teacher/editor-upload-modal.js' });
  return window.EditorUploadModal;
}

function createModal(config = {}) {
  const EditorUploadModal = loadEditorUploadModal();
  return new EditorUploadModal({
    cid: '1001',
    ty: 'Course',
    getCurrentEditor: () => 'vditor',
    vditor: { insertValue: vi.fn() },
    ...config,
  });
}

describe('EditorUploadModal upload space', () => {
  beforeEach(() => {
    document.body.innerHTML = '';
    delete window.EditorUploadModal;
    delete globalThis.XMLHttpRequest;
  });

  it('maps video uploads to the backend flv directory', () => {
    const modal = createModal();

    expect(modal.getUploadDir('video')).toBe('flv');
    expect(modal.getUploadDir('image')).toBe('image');
    expect(modal.getUploadDir('file')).toBe('file');
  });

  it('builds upload-space URLs for the current course and mode', () => {
    const modal = createModal({
      fileManagerUrl: '../kindeditor/aspnet/file_manager_json.aspx?cid=legacy',
    });

    modal.state.uploadSpaceMode = 'video';
    modal.state.uploadSpaceOrder = 'type';

    const url = modal.buildFileManagerUrl('media/');

    expect(url).toContain('cid=1001');
    expect(url).toContain('ty=Course');
    expect(url).toContain('dir=flv');
    expect(url).toContain('path=media%2F');
    expect(url).toContain('order=type');
  });

  it('selects an existing uploaded video into the video fields', () => {
    const modal = createModal();

    modal.open('video');
    modal.state.uploadSpaceMode = 'video';
    modal.renderUploadSpace({
      current_dir_path: '',
      current_url: '../store/1001/',
      file_list: [
        {
          is_dir: false,
          filename: 'demo.mp4',
          filesize: 2048,
          datetime: '2026-05-24 10:00:00',
        },
      ],
    });

    document.querySelector('.editor-upload-space__item').click();

    expect(modal.elements.EditorUploadVideoUrl.value).toBe('../store/1001/demo.mp4');
    expect(modal.elements.EditorUploadVideoTitle.value).toBe('demo.mp4');
    expect(modal.elements.EditorUploadVideoPreview.innerHTML).toContain('<video');
    expect(modal.elements.EditorUploadVideoPreview.innerHTML).toContain('video/mp4');
  });

  it('selects an existing uploaded image into the image fields', () => {
    const modal = createModal();

    modal.open('image');
    modal.state.uploadSpaceMode = 'image';
    modal.renderUploadSpace({
      current_dir_path: '',
      current_url: '../store/1001/',
      file_list: [
        {
          is_dir: false,
          is_photo: true,
          filename: 'board.png',
          filesize: 1024,
          datetime: '2026-05-24 10:10:00',
        },
      ],
    });

    document.querySelector('.editor-upload-space__item').click();

    expect(modal.elements.EditorUploadImageUrl.value).toBe('../store/1001/board.png');
    expect(modal.elements.EditorUploadImageTitle.value).toBe('board.png');
    expect(modal.elements.EditorUploadImagePreview.innerHTML).toContain('<img');
    expect(modal.elements.EditorUploadImagePreview.innerHTML).toContain('../store/1001/board.png');
  });

  it('hides stale upload-space results when switching insertion types', () => {
    const modal = createModal();

    modal.open('video');
    modal.state.uploadSpaceMode = 'video';
    modal.elements.EditorUploadSpace.hidden = false;

    modal.setMode('image');

    expect(modal.elements.EditorUploadSpace.hidden).toBe(true);
    expect(modal.state.uploadSpacePath).toBe('');
  });
});
