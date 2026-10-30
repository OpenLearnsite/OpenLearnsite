/**
 * Shared Editor Upload Modal for OpenLearnSite
 * Supports File, Image, Flash, Video, and FreeMind uploads for KindEditor, WangEditor, and Vditor.
 */

(function (window, document) {
    'use strict';

    var EditorUploadModal = function (config) {
        this.config = Object.assign({
            cid: '',
            ty: 'Course',
            uploadUrl: '../kindeditor/aspnet/upload_json.aspx',
            fileManagerUrl: '../kindeditor/aspnet/file_manager_json.aspx',
            kindEditor: null,
            wangEditor: null,
            vditor: null,
            getCurrentEditor: function () { return 'kindeditor'; }
        }, config);

        this.state = {
            mode: 'file',
            selectionBookmark: null,
            isUploading: false,
            toastTimer: null,
            activeFileManagerDialog: null,
            uploadSpaceMode: 'file',
            uploadSpacePath: '',
            uploadSpaceOrder: 'name'
        };

        this.elements = {};
        this.init();
    };

    EditorUploadModal.prototype.init = function () {
        this.injectHtml();
        this.bindElements();
        this.bindEvents();
    };

    EditorUploadModal.prototype.injectHtml = function () {
        if (document.getElementById('EditorUploadModal')) return;

        var html = `
        <div id="EditorUploadModal" class="editor-upload-modal" aria-hidden="true" data-mode="file">
            <div class="editor-upload-modal__dialog" role="dialog" aria-modal="true" aria-labelledby="EditorUploadModalTitle">
                <div class="editor-upload-modal__header">
                    <div>
                        <h2 id="EditorUploadModalTitle" class="editor-upload-modal__title">插入文件</h2>
                        <p id="EditorUploadModalDesc" class="editor-upload-modal__desc">上传文件或填写链接后，会直接插入到当前编辑器光标位置。</p>
                    </div>
                    <button type="button" id="EditorUploadModalClose" class="editor-upload-modal__close" aria-label="关闭弹窗">
                        <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M6 6l12 12" stroke="currentColor" stroke-width="2"></path><path d="M18 6l-12 12" stroke="currentColor" stroke-width="2"></path></svg>
                    </button>
                </div>
                <div class="editor-upload-modal__body">
                    <div class="editor-upload-modal__tabs" role="tablist" aria-label="插入类型选择">
                        <button type="button" id="EditorUploadFileTab" class="editor-upload-modal__tab is-active" data-tab="file" aria-selected="true">插入文件</button>
                        <button type="button" id="EditorUploadImageTab" class="editor-upload-modal__tab" data-tab="image" aria-selected="false">图片</button>
                        <button type="button" id="EditorUploadFlashTab" class="editor-upload-modal__tab" data-tab="flash" aria-selected="false">Flash</button>
                        <button type="button" id="EditorUploadVideoTab" class="editor-upload-modal__tab" data-tab="video" aria-selected="false">web视频</button>
                        <button type="button" id="EditorUploadFreemindTab" class="editor-upload-modal__tab" data-tab="freemind" aria-selected="false">思维导图</button>
                        <button type="button" id="EditorUploadTableTab" class="editor-upload-modal__tab" data-tab="table" aria-selected="false">表格</button>
                    </div>
                    <div class="editor-upload-modal__content">
                        <!-- File Panel -->
                        <section id="EditorUploadFilePanel" class="editor-upload-modal__panel is-active" data-panel="file">
                            <div class="editor-upload-modal__grid">
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">文件链接</span>
                                    <input type="text" id="EditorUploadFileUrl" class="editor-upload-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有链接" />
                                </label>
                                <div class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">文件说明</span>
                                    <div style="display:flex; gap:8px; align-items:center;">
                                        <input type="text" id="EditorUploadFileTitle" class="editor-upload-modal__input" style="flex:1 1 auto; min-width:0;" placeholder="默认使用文件名或链接末尾名称" />
                                        <button type="button" id="EditorUploadFileIframe" class="editor-upload-modal__secondary-btn" style="flex:0 0 auto; white-space:nowrap;" title="文件链接为 .html 网页地址时，直接按 iframe 结构插入编辑器">iframe结构</button>
                                    </div>
                                </div>
                            </div>
                            <div class="editor-upload-modal__upload-row">
                                <label for="EditorUploadFileUpload" class="editor-upload-modal__upload-btn">选择文件并上传</label>
                                <button type="button" id="EditorUploadFileBrowse" class="editor-upload-modal__secondary-btn">从上传空间选择</button>
                                <label for="EditorUploadFolderUpload" class="editor-upload-modal__secondary-btn" title="选择整个文件夹，上传到上传空间当前目录并保留子目录结构">上传文件夹</label>
                                <input type="file" id="EditorUploadFileUpload" class="editor-upload-modal__file-input" />
                                <input type="file" id="EditorUploadFolderUpload" class="editor-upload-modal__file-input" webkitdirectory="" multiple="" />
                                <span id="EditorUploadFileStatus" class="editor-upload-modal__status" aria-live="polite">可直接输入已有文件链接，或选择本地文件上传。</span>
                            </div>
                            <div class="editor-upload-modal__preview-card">
                                <span class="editor-upload-modal__preview-label">插入预览</span>
                                <div id="EditorUploadFilePreview" class="editor-upload-modal__preview">上传后会在这里显示将要插入编辑器的文件链接。</div>
                            </div>
                        </section>

                        <!-- Image Panel -->
                        <section id="EditorUploadImagePanel" class="editor-upload-modal__panel" data-panel="image" hidden="hidden">
                            <div class="editor-upload-modal__grid">
                                <label class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">图片地址</span>
                                    <input type="text" id="EditorUploadImageUrl" class="editor-upload-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有图片链接" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">图片说明</span>
                                    <input type="text" id="EditorUploadImageTitle" class="editor-upload-modal__input" placeholder="可选，默认使用文件名" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">对齐方式</span>
                                    <select id="EditorUploadImageAlign" class="editor-upload-modal__input">
                                        <option value="">默认方式</option>
                                        <option value="left">左对齐</option>
                                        <option value="right">右对齐</option>
                                    </select>
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">图片宽度</span>
                                    <input type="text" id="EditorUploadImageWidth" class="editor-upload-modal__input" maxlength="4" placeholder="可选，例如 800" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">图片高度</span>
                                    <input type="text" id="EditorUploadImageHeight" class="editor-upload-modal__input" maxlength="4" placeholder="可选，例如 600" />
                                </label>
                            </div>
                            <div class="editor-upload-modal__upload-row">
                                <label for="EditorUploadImageUpload" class="editor-upload-modal__upload-btn">选择图片并上传</label>
                                <button type="button" id="EditorUploadImageBrowse" class="editor-upload-modal__secondary-btn">从上传空间选择</button>
                                <input type="file" id="EditorUploadImageUpload" class="editor-upload-modal__file-input" accept="image/*" />
                                <span id="EditorUploadImageStatus" class="editor-upload-modal__status" aria-live="polite">可直接输入已有图片链接，或选择本地图片上传。</span>
                            </div>
                            <div class="editor-upload-modal__preview-card">
                                <span class="editor-upload-modal__preview-label">插入预览</span>
                                <div id="EditorUploadImagePreview" class="editor-upload-modal__preview">上传后会在这里显示将要插入编辑器的图片预览。</div>
                            </div>
                        </section>

                        <!-- Flash Panel -->
                        <section id="EditorUploadFlashPanel" class="editor-upload-modal__panel" data-panel="flash" hidden="hidden">
                            <div class="editor-upload-modal__grid">
                                <label class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">Flash 地址</span>
                                    <input type="text" id="EditorUploadFlashUrl" class="editor-upload-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有 swf 链接" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">显示宽度</span>
                                    <input type="text" id="EditorUploadFlashWidth" class="editor-upload-modal__input" value="550" maxlength="4" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">显示高度</span>
                                    <input type="text" id="EditorUploadFlashHeight" class="editor-upload-modal__input" value="400" maxlength="4" />
                                </label>
                            </div>
                            <div class="editor-upload-modal__upload-row">
                                <label for="EditorUploadFlashUpload" class="editor-upload-modal__upload-btn">选择 Flash 并上传</label>
                                <button type="button" id="EditorUploadFlashBrowse" class="editor-upload-modal__secondary-btn">从上传空间选择</button>
                                <input type="file" id="EditorUploadFlashUpload" class="editor-upload-modal__file-input" accept=".swf" />
                                <span id="EditorUploadFlashStatus" class="editor-upload-modal__status" aria-live="polite">可直接输入已有 swf 链接，或上传本地 Flash 文件。</span>
                            </div>
                            <div class="editor-upload-modal__preview-card">
                                <span class="editor-upload-modal__preview-label">插入预览</span>
                                <div id="EditorUploadFlashPreview" class="editor-upload-modal__preview">填写 Flash 地址后，会在这里展示将写入编辑器的占位信息。</div>
                            </div>
                        </section>

                        <!-- Video Panel -->
                        <section id="EditorUploadVideoPanel" class="editor-upload-modal__panel" data-panel="video" hidden="hidden">
                            <div class="editor-upload-modal__grid editor-upload-modal__grid--video">
                                <label class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">视频地址</span>
                                    <input type="text" id="EditorUploadVideoUrl" class="editor-upload-modal__input" placeholder="可填写视频链接，也可选择当前学案上传空间中的视频" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">显示宽度</span>
                                    <input type="text" id="EditorUploadVideoWidth" class="editor-upload-modal__input" value="800" maxlength="4" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">视频标题</span>
                                    <input type="text" id="EditorUploadVideoTitle" class="editor-upload-modal__input" placeholder="可选，插入时显示为说明文字" />
                                </label>
                            </div>
                            <div class="editor-upload-modal__upload-row">
                                <label for="EditorUploadVideoUpload" class="editor-upload-modal__upload-btn">选择视频并上传</label>
                                <button type="button" id="EditorUploadVideoBrowse" class="editor-upload-modal__secondary-btn">从上传空间选择</button>
                                <input type="file" id="EditorUploadVideoUpload" class="editor-upload-modal__file-input" accept=".mp4,.flv,.f4v,video/mp4,video/x-flv" />
                                <span id="EditorUploadVideoStatus" class="editor-upload-modal__status" aria-live="polite">可直接填写已有视频链接，也可上传或从当前课程资源中选择。</span>
                            </div>
                            <label class="editor-upload-modal__checkbox" style="margin-top: 10px;">
                                <input type="checkbox" id="EditorUploadVideoHide" />
                                <span>插入后先折叠视频，仅显示展开入口</span>
                            </label>
                            <div class="editor-upload-modal__preview-card">
                                <span class="editor-upload-modal__preview-label">嵌入预览</span>
                                <div id="EditorUploadVideoPreview" class="editor-upload-modal__preview">输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。</div>
                            </div>
                        </section>

                        <!-- Freemind Panel -->
                        <section id="EditorUploadFreemindPanel" class="editor-upload-modal__panel" data-panel="freemind" hidden="hidden">
                            <div class="editor-upload-modal__grid">
                                <label class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">思维导图地址</span>
                                    <input type="text" id="EditorUploadFreemindUrl" class="editor-upload-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有 FreeMind 文件链接" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">显示高度</span>
                                    <input type="text" id="EditorUploadFreemindHeight" class="editor-upload-modal__input" value="500" maxlength="4" />
                                </label>
                                <div class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">兼容说明</span>
                                    <div class="editor-upload-modal__preview editor-upload-modal__preview--compact">沿用 KindEditor 原有 FreeMind 嵌入方式，继续写入播放器脚本。</div>
                                </div>
                            </div>
                            <div class="editor-upload-modal__upload-row">
                                <label for="EditorUploadFreemindUpload" class="editor-upload-modal__upload-btn">选择思维导图并上传</label>
                                <button type="button" id="EditorUploadFreemindBrowse" class="editor-upload-modal__secondary-btn">从上传空间选择</button>
                                <input type="file" id="EditorUploadFreemindUpload" class="editor-upload-modal__file-input" accept=".mm,.xml" />
                                <span id="EditorUploadFreemindStatus" class="editor-upload-modal__status" aria-live="polite">可直接输入已有思维导图链接，或上传本地导图文件。</span>
                            </div>
                            <div class="editor-upload-modal__preview-card">
                                <span class="editor-upload-modal__preview-label">插入预览</span>
                                <div id="EditorUploadFreemindPreview" class="editor-upload-modal__preview">填写思维导图地址后，会在这里展示将写入编辑器的嵌入信息。</div>
                            </div>
                        </section>

                        <!-- Table Panel -->
                        <section id="EditorUploadTablePanel" class="editor-upload-modal__panel" data-panel="table" hidden="hidden">
                            <div class="editor-upload-modal__grid">
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">表格行数</span>
                                    <input type="number" id="EditorUploadTableRows" class="editor-upload-modal__input" value="3" min="1" max="30" />
                                </label>
                                <label class="editor-upload-modal__field">
                                    <span class="editor-upload-modal__label">表格列数</span>
                                    <input type="number" id="EditorUploadTableCols" class="editor-upload-modal__input" value="3" min="1" max="12" />
                                </label>
                                <label class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">表格宽度</span>
                                    <input type="text" id="EditorUploadTableWidth" class="editor-upload-modal__input" placeholder="可选，如 80；留空默认 100%" />
                                </label>
                                <div class="editor-upload-modal__field editor-upload-modal__field--wide">
                                    <span class="editor-upload-modal__label">插入预览</span>
                                    <div id="EditorUploadTablePreview" class="editor-upload-modal__preview">设置行列数后，会在这里展示将插入的表格结构。</div>
                                </div>
                            </div>
                        </section>

                        <section id="EditorUploadSpace" class="editor-upload-space" aria-live="polite" hidden="hidden">
                            <div class="editor-upload-space__head">
                                <div>
                                    <h3 id="EditorUploadSpaceTitle" class="editor-upload-space__title">上传空间</h3>
                                    <p id="EditorUploadSpacePath" class="editor-upload-space__path">当前学案已上传资源</p>
                                </div>
                                <div class="editor-upload-space__tools">
                                    <button type="button" id="EditorUploadSpaceUp" class="editor-upload-modal__secondary-btn">返回上级</button>
                                    <button type="button" id="EditorUploadSpaceRefresh" class="editor-upload-modal__secondary-btn">刷新</button>
                                    <select id="EditorUploadSpaceOrder" class="editor-upload-modal__input editor-upload-space__order" aria-label="排序方式">
                                        <option value="name">按名称</option>
                                        <option value="size">按大小</option>
                                        <option value="type">按类型</option>
                                    </select>
                                </div>
                            </div>
                            <div id="EditorUploadSpaceStatus" class="editor-upload-space__status">点击“从上传空间选择”查看当前学案资源。</div>
                            <div id="EditorUploadSpaceList" class="editor-upload-space__list"></div>
                        </section>
                    </div>
                </div>
                <div class="editor-upload-modal__footer">
                    <div id="EditorUploadModalFootNote" class="editor-upload-modal__footnote">统一上传组件，支持多种文件格式插入。</div>
                    <div class="editor-upload-modal__actions">
                        <button type="button" id="EditorUploadModalCancel" class="editor-upload-modal__action">取消</button>
                        <button type="button" id="EditorUploadModalConfirm" class="editor-upload-modal__action editor-upload-modal__action--primary">确认插入</button>
                    </div>
                </div>
            </div>
        </div>

        <div id="EditorToast" class="editor-toast" aria-live="polite">
            <span id="EditorToastIcon" class="editor-toast-icon"></span>
            <span id="EditorToastMessage" class="editor-toast-message"></span>
        </div>
        `;

        var div = document.createElement('div');
        div.innerHTML = html;
        while (div.children.length > 0) {
            document.body.appendChild(div.children[0]);
        }
    };

    EditorUploadModal.prototype.bindElements = function () {
        var self = this;
        var ids = [
            'EditorUploadModal', 'EditorUploadModalClose', 'EditorUploadModalCancel', 'EditorUploadModalConfirm',
            'EditorUploadModalTitle', 'EditorUploadModalDesc', 'EditorUploadModalFootNote',
            'EditorUploadFileTab', 'EditorUploadImageTab', 'EditorUploadFlashTab', 'EditorUploadVideoTab', 'EditorUploadFreemindTab', 'EditorUploadTableTab',
            'EditorUploadFilePanel', 'EditorUploadImagePanel', 'EditorUploadFlashPanel', 'EditorUploadVideoPanel', 'EditorUploadFreemindPanel', 'EditorUploadTablePanel',
            'EditorUploadFileUrl', 'EditorUploadFileTitle', 'EditorUploadFileIframe', 'EditorUploadFileUpload', 'EditorUploadFolderUpload', 'EditorUploadFileBrowse', 'EditorUploadFileStatus', 'EditorUploadFilePreview',
            'EditorUploadImageUrl', 'EditorUploadImageTitle', 'EditorUploadImageWidth', 'EditorUploadImageHeight', 'EditorUploadImageAlign', 'EditorUploadImageUpload', 'EditorUploadImageBrowse', 'EditorUploadImageStatus', 'EditorUploadImagePreview',
            'EditorUploadFlashUrl', 'EditorUploadFlashWidth', 'EditorUploadFlashHeight', 'EditorUploadFlashUpload', 'EditorUploadFlashBrowse', 'EditorUploadFlashStatus', 'EditorUploadFlashPreview',
            'EditorUploadVideoUrl', 'EditorUploadVideoWidth', 'EditorUploadVideoTitle', 'EditorUploadVideoHide', 'EditorUploadVideoUpload', 'EditorUploadVideoBrowse', 'EditorUploadVideoStatus', 'EditorUploadVideoPreview',
            'EditorUploadFreemindUrl', 'EditorUploadFreemindHeight', 'EditorUploadFreemindUpload', 'EditorUploadFreemindBrowse', 'EditorUploadFreemindStatus', 'EditorUploadFreemindPreview',
            'EditorUploadTableRows', 'EditorUploadTableCols', 'EditorUploadTableWidth', 'EditorUploadTablePreview',
            'EditorUploadSpace', 'EditorUploadSpaceTitle', 'EditorUploadSpacePath', 'EditorUploadSpaceUp', 'EditorUploadSpaceRefresh', 'EditorUploadSpaceOrder', 'EditorUploadSpaceStatus', 'EditorUploadSpaceList',
            'EditorToast', 'EditorToastIcon', 'EditorToastMessage'
        ];

        ids.forEach(function (id) {
            self.elements[id] = document.getElementById(id);
        });
    };

    EditorUploadModal.prototype.bindEvents = function () {
        var self = this;

        // Close events
        this.elements.EditorUploadModalClose.onclick = function () { self.close(); };
        this.elements.EditorUploadModalCancel.onclick = function () { self.close(); };
        this.elements.EditorUploadModal.onclick = function (e) {
            if (e.target === self.elements.EditorUploadModal) self.close();
        };

        // Tab events
        var tabs = [
            this.elements.EditorUploadFileTab, this.elements.EditorUploadImageTab,
            this.elements.EditorUploadFlashTab, this.elements.EditorUploadVideoTab,
            this.elements.EditorUploadFreemindTab, this.elements.EditorUploadTableTab
        ];
        tabs.forEach(function (tab) {
            if (tab) {
                tab.onclick = function () { self.setMode(this.getAttribute('data-tab')); };
            }
        });

        // Confirm event
        this.elements.EditorUploadModalConfirm.onclick = function () { self.submit(); };

        // Real-time preview events
        this.bindPreviewEvent('EditorUploadFileUrl', 'updateFilePreview');
        this.bindPreviewEvent('EditorUploadFileTitle', 'updateFilePreview');
        this.bindPreviewEvent('EditorUploadImageUrl', 'updateImagePreview');
        this.bindPreviewEvent('EditorUploadImageTitle', 'updateImagePreview');
        this.bindPreviewEvent('EditorUploadImageWidth', 'updateImagePreview');
        this.bindPreviewEvent('EditorUploadImageHeight', 'updateImagePreview');
        this.bindPreviewEvent('EditorUploadImageAlign', 'updateImagePreview');
        this.bindPreviewEvent('EditorUploadFlashUrl', 'updateFlashPreview');
        this.bindPreviewEvent('EditorUploadFlashWidth', 'updateFlashPreview');
        this.bindPreviewEvent('EditorUploadFlashHeight', 'updateFlashPreview');
        this.bindPreviewEvent('EditorUploadVideoUrl', 'updateVideoPreview');
        this.bindPreviewEvent('EditorUploadVideoWidth', 'updateVideoPreview');
        this.bindPreviewEvent('EditorUploadVideoTitle', 'updateVideoPreview');
        this.elements.EditorUploadVideoHide.onchange = function() { self.updateVideoPreview(); };
        this.bindPreviewEvent('EditorUploadFreemindUrl', 'updateFreemindPreview');
        this.bindPreviewEvent('EditorUploadFreemindHeight', 'updateFreemindPreview');
        this.bindPreviewEvent('EditorUploadTableRows', 'updateTablePreview');
        this.bindPreviewEvent('EditorUploadTableCols', 'updateTablePreview');
        this.bindPreviewEvent('EditorUploadTableWidth', 'updateTablePreview');

        // Upload events
        this.bindUploadEvent('EditorUploadFileUpload', 'file');
        this.bindUploadEvent('EditorUploadImageUpload', 'image');
        this.bindUploadEvent('EditorUploadFlashUpload', 'flash');
        this.bindUploadEvent('EditorUploadVideoUpload', 'video');
        this.bindUploadEvent('EditorUploadFreemindUpload', 'freemind');

        if (this.elements.EditorUploadFolderUpload) {
            this.elements.EditorUploadFolderUpload.onchange = function () {
                self.uploadFolderSelected();
            };
        }

        this.bindBrowseEvent('EditorUploadFileBrowse', 'file');
        if (this.elements.EditorUploadFileIframe) {
            this.elements.EditorUploadFileIframe.onclick = function () {
                self.insertIframeStruct();
            };
        }
        this.bindBrowseEvent('EditorUploadImageBrowse', 'image');
        this.bindBrowseEvent('EditorUploadFlashBrowse', 'flash');
        this.bindBrowseEvent('EditorUploadVideoBrowse', 'video');
        this.bindBrowseEvent('EditorUploadFreemindBrowse', 'freemind');

        if (this.elements.EditorUploadSpaceRefresh) {
            this.elements.EditorUploadSpaceRefresh.onclick = function () {
                self.loadUploadSpace(self.state.uploadSpacePath);
            };
        }
        if (this.elements.EditorUploadSpaceUp) {
            this.elements.EditorUploadSpaceUp.onclick = function () {
                var path = self.state.uploadSpacePath || '';
                var parentPath = path.replace(/[^\/]+\/$/, '');
                self.loadUploadSpace(parentPath);
            };
        }
        if (this.elements.EditorUploadSpaceOrder) {
            this.elements.EditorUploadSpaceOrder.onchange = function () {
                self.state.uploadSpaceOrder = this.value || 'name';
                self.loadUploadSpace(self.state.uploadSpacePath);
            };
        }
    };

    EditorUploadModal.prototype.bindPreviewEvent = function (id, methodName) {
        var self = this;
        var el = this.elements[id];
        if (el) {
            el.oninput = function () { self[methodName](); };
        }
    };

    EditorUploadModal.prototype.bindUploadEvent = function (id, dir) {
        var self = this;
        var el = this.elements[id];
        if (el) {
            el.onchange = function () { self.uploadFile(this, dir); };
        }
    };

    EditorUploadModal.prototype.bindBrowseEvent = function (id, mode) {
        var self = this;
        var el = this.elements[id];
        if (el) {
            el.onclick = function () {
                self.openFileManager(mode);
            };
        }
    };

    // --- Logic Methods ---

    EditorUploadModal.prototype.setMode = function (mode) {
        var self = this;
        this.state.mode = mode;
        this.elements.EditorUploadModal.setAttribute('data-mode', mode);

        var panels = ['file', 'image', 'flash', 'video', 'freemind', 'table'];
        panels.forEach(function (p) {
            var panelEl = self.elements['EditorUpload' + p.charAt(0).toUpperCase() + p.slice(1) + 'Panel'];
            var tabEl = self.elements['EditorUpload' + p.charAt(0).toUpperCase() + p.slice(1) + 'Tab'];
            if (panelEl) {
                panelEl.hidden = p !== mode;
                panelEl.classList.toggle('is-active', p === mode);
            }
            if (tabEl) {
                tabEl.classList.toggle('is-active', p === mode);
                tabEl.setAttribute('aria-selected', p === mode ? 'true' : 'false');
            }
        });

        if (this.elements.EditorUploadSpace && this.state.uploadSpaceMode !== mode) {
            this.elements.EditorUploadSpace.hidden = true;
            this.state.uploadSpacePath = '';
        }

        // Update titles and buttons based on mode
        var modesConfig = {
            file: { title: '插入文件', desc: '上传文件或填写链接后，会直接插入到当前光标位置。', confirm: '确认插入文件' },
            image: { title: '插入图片', desc: '上传图片或填写链接后，会把图片节点插入当前光标位置。', confirm: '确认插入图片' },
            flash: { title: '插入 Flash', desc: '上传 swf 或填写已有 Flash 链接后，会生成兼容的 Flash 占位节点。', confirm: '确认插入 Flash' },
            video: { title: '插入 web 视频', desc: '填写 web 视频地址并确认后，会把嵌入片段写回当前内容。', confirm: '确认插入视频' },
            freemind: { title: '插入思维导图', desc: '上传 FreeMind 文件或填写链接后，会生成思维导图嵌入片段。', confirm: '确认插入思维导图' },
            table: { title: '插入表格', desc: '设置行列数并确认后，会把表格插入当前光标位置。', confirm: '确认插入表格' }
        };

        var cfg = modesConfig[mode] || modesConfig.file;
        this.elements.EditorUploadModalTitle.textContent = cfg.title;
        this.elements.EditorUploadModalDesc.textContent = cfg.desc;
        this.elements.EditorUploadModalConfirm.textContent = cfg.confirm;
    };

    EditorUploadModal.prototype.open = function (mode) {
        var editorType = this.config.getCurrentEditor();
        // In this project, KindEditor is the primary target for these specific insertions
        // but we can extend it to WangEditor/Vditor later if needed.

        try {
            this.captureSelection();
            this.setMode(mode || 'file');
            this.resetFields(mode || 'file');

            this.elements.EditorUploadModal.classList.add('is-open');
            this.elements.EditorUploadModal.setAttribute('aria-hidden', 'false');
            document.body.style.overflow = 'hidden';

            var focusTarget = this.elements['EditorUpload' + (mode || 'file').charAt(0).toUpperCase() + (mode || 'file').slice(1) + 'Url'];
            if (focusTarget) {
                setTimeout(function() { focusTarget.focus(); }, 100);
            }
        } catch (e) {
            // 任一环节异常都不能让遮罩卡住整页
            this.elements.EditorUploadModal.classList.remove('is-open');
            this.elements.EditorUploadModal.setAttribute('aria-hidden', 'true');
            document.body.style.overflow = '';
            if (window.console && console.warn) console.warn('编辑器插入弹窗打开失败：' + (e && e.message));
        }
    };

    EditorUploadModal.prototype.close = function () {
        this.elements.EditorUploadModal.classList.remove('is-open');
        this.elements.EditorUploadModal.setAttribute('aria-hidden', 'true');
        document.body.style.overflow = '';
        this.state.isUploading = false;
        this.closeFileManagerDialog();
        this.restoreSelection();
    };

    EditorUploadModal.prototype.resetFields = function (mode) {
        // Implementation similar to missionadd.js reset functions
        if (mode === 'file' || !mode) {
            this.elements.EditorUploadFileUrl.value = '';
            this.elements.EditorUploadFileTitle.value = '';
            this.elements.EditorUploadFileUpload.value = '';
            this.setStatus('file', '', '');
            this.updateFilePreview();
        } else if (mode === 'image') {
            this.elements.EditorUploadImageUrl.value = '';
            this.elements.EditorUploadImageTitle.value = '';
            this.elements.EditorUploadImageWidth.value = '';
            this.elements.EditorUploadImageHeight.value = '';
            this.elements.EditorUploadImageAlign.value = '';
            this.elements.EditorUploadImageUpload.value = '';
            this.setStatus('image', '', '');
            this.updateImagePreview();
        } else if (mode === 'flash') {
            this.elements.EditorUploadFlashUrl.value = '';
            this.elements.EditorUploadFlashWidth.value = '550';
            this.elements.EditorUploadFlashHeight.value = '400';
            this.elements.EditorUploadFlashUpload.value = '';
            this.setStatus('flash', '', '');
            this.updateFlashPreview();
        } else if (mode === 'video') {
            this.elements.EditorUploadVideoUrl.value = '';
            this.elements.EditorUploadVideoWidth.value = '800';
            this.elements.EditorUploadVideoTitle.value = '';
            this.elements.EditorUploadVideoHide.checked = false;
            this.elements.EditorUploadVideoUpload.value = '';
            this.setStatus('video', '', '');
            this.updateVideoPreview();
        } else if (mode === 'freemind') {
            this.elements.EditorUploadFreemindUrl.value = '';
            this.elements.EditorUploadFreemindHeight.value = '500';
            this.elements.EditorUploadFreemindUpload.value = '';
            this.setStatus('freemind', '', '');
            this.updateFreemindPreview();
        } else if (mode === 'table') {
            this.elements.EditorUploadTableRows.value = '3';
            this.elements.EditorUploadTableCols.value = '3';
            this.elements.EditorUploadTableWidth.value = '';
            this.updateTablePreview();
        }
    };

    EditorUploadModal.prototype.setStatus = function (mode, message, type) {
        var el = this.elements['EditorUpload' + mode.charAt(0).toUpperCase() + mode.slice(1) + 'Status'];
        if (!el) return;

        el.className = 'editor-upload-modal__status';
        if (type) el.classList.add('is-' + type);
        
        var defaultMessages = {
            file: '可直接输入已有文件链接，或选择本地文件上传。',
            image: '可直接输入已有图片链接，或选择本地图片上传。',
            flash: '可直接输入已有 swf 链接，或上传本地 Flash 文件。',
            video: '可直接填写已有视频链接，也可上传或从当前课程资源中选择。',
            freemind: '可直接输入已有思维导图链接，或上传本地导图文件。',
            table: '设置行列数后确认，表格将插入当前光标位置。'
        };
        el.textContent = message || defaultMessages[mode] || '';
    };

    EditorUploadModal.prototype.getFileManagerDir = function (mode) {
        switch (mode) {
            case 'image':
                return 'image';
            case 'flash':
                return 'flash';
            case 'video':
                return 'flv';
            case 'freemind':
                return 'freemind';
            case 'file':
            default:
                return 'file';
        }
    };

    EditorUploadModal.prototype.getUploadDir = function (mode) {
        return this.getFileManagerDir(mode);
    };

    EditorUploadModal.prototype.closeFileManagerDialog = function () {
        var dialog = this.state.activeFileManagerDialog;
        this.state.activeFileManagerDialog = null;
        if (!dialog) {
            return;
        }

        // 页面弹窗主动关闭时，不要触发 beforeRemove 里的「恢复弹窗」逻辑
        if (dialog.options && dialog.options.beforeRemove) {
            dialog.options.beforeRemove = null;
        }

        // 必须走 KindEditor 的 hideDialog()：它会把对话框从内部 dialogs 栈弹出并移除遮罩。
        // 直接 dialog.remove() 会留下栈残留，使后续 createDialog 走「堆叠分支」
        // （showMask=false、z = 上一个对话框 z + 3），造成遮罩缺失与层级错位。
        var editor = this.config.kindEditor;
        if (editor && typeof editor.hideDialog === 'function' && editor.dialogs && editor.dialogs.length > 0) {
            var top = editor.dialogs[editor.dialogs.length - 1];
            if (top === dialog) {
                editor.hideDialog();
                return;
            }
        }

        if (typeof dialog.remove === 'function') {
            dialog.remove();
        }
    };

    EditorUploadModal.prototype.openFileManager = function (mode) {
        this.openUploadSpace(mode);
    };

    EditorUploadModal.prototype.openKindEditorFileManager = function (mode) {
        var self = this;
        var editor = this.config.kindEditor;
        var dirName = this.getFileManagerDir(mode);

        if (!editor || typeof editor.loadPlugin !== 'function') {
            this.showToast('请先切换到 KindEditor，再从上传空间选择资源。', 'info');
            return;
        }

        editor.focus();
        editor.loadPlugin('filemanager', function () {
            var dialog = editor.plugin.filemanagerDialog({
                viewType: mode === 'image' ? 'VIEW' : 'LIST',
                dirName: dirName,
                clickFn: function (url, title) {
                    self.state.activeFileManagerDialog = null;
                    self.onBrowseSuccess(mode, url, title || self.getFileName(url));
                    editor.hideDialog();
                    self.elements.EditorUploadModal.classList.add('is-open');
                    self.elements.EditorUploadModal.setAttribute('aria-hidden', 'false');
                    document.body.style.overflow = 'hidden';
                }
            });

            // 无论从哪个入口关闭（选择素材、右上角 × 取消），都统一清理状态并恢复页面弹窗，
            // 避免 activeFileManagerDialog 残留、弹窗不再显示、body 滚动被锁死。
            if (dialog && dialog.options) {
                dialog.options.beforeRemove = function () {
                    self.state.activeFileManagerDialog = null;
                    self.elements.EditorUploadModal.classList.add('is-open');
                    self.elements.EditorUploadModal.setAttribute('aria-hidden', 'false');
                    document.body.style.overflow = 'hidden';
                };
            }

            self.state.activeFileManagerDialog = dialog || null;
            self.elements.EditorUploadModal.classList.remove('is-open');
            self.elements.EditorUploadModal.setAttribute('aria-hidden', 'true');
        });
    };

    EditorUploadModal.prototype.openUploadSpace = function (mode) {
        this.state.uploadSpaceMode = mode || this.state.mode || 'file';
        this.state.uploadSpacePath = '';

        if (this.elements.EditorUploadSpace) {
            this.elements.EditorUploadSpace.hidden = false;
        }
        if (this.elements.EditorUploadSpaceOrder) {
            this.elements.EditorUploadSpaceOrder.value = this.state.uploadSpaceOrder;
        }
        if (this.elements.EditorUploadSpaceTitle) {
            this.elements.EditorUploadSpaceTitle.textContent = this.getUploadSpaceTitle(this.state.uploadSpaceMode);
        }

        this.loadUploadSpace('');
    };

    EditorUploadModal.prototype.getUploadSpaceTitle = function (mode) {
        var titles = {
            file: '上传空间 - 选择文件',
            image: '上传空间 - 选择图片',
            flash: '上传空间 - 选择 Flash',
            video: '上传空间 - 选择视频',
            freemind: '上传空间 - 选择思维导图'
        };
        return titles[mode] || titles.file;
    };

    EditorUploadModal.prototype.buildFileManagerUrl = function (path) {
        var url = this.config.fileManagerUrl || '../kindeditor/aspnet/file_manager_json.aspx';
        var params = [
            'cid=' + encodeURIComponent(this.config.cid || ''),
            'ty=' + encodeURIComponent(this.config.ty || 'Course'),
            'dir=' + encodeURIComponent(this.getFileManagerDir(this.state.uploadSpaceMode)),
            'path=' + encodeURIComponent(path || ''),
            'order=' + encodeURIComponent(this.state.uploadSpaceOrder || 'name'),
            '_=' + Date.now()
        ];
        return url + (url.indexOf('?') === -1 ? '?' : '&') + params.join('&');
    };

    EditorUploadModal.prototype.loadUploadSpace = function (path) {
        var self = this;
        var nextPath = path || '';
        var xhr = new XMLHttpRequest();

        this.state.uploadSpacePath = nextPath;
        this.setUploadSpaceStatus('正在读取上传空间...', 'info');
        if (this.elements.EditorUploadSpaceList) {
            this.elements.EditorUploadSpaceList.innerHTML = '';
        }

        xhr.open('GET', this.buildFileManagerUrl(nextPath), true);
        xhr.onload = function () {
            if (xhr.status !== 200) {
                self.setUploadSpaceStatus('上传空间读取失败，状态码: ' + xhr.status, 'error');
                return;
            }

            try {
                var data = JSON.parse(xhr.responseText);
                self.renderUploadSpace(data);
            } catch (e) {
                self.setUploadSpaceStatus('上传空间响应格式错误。', 'error');
            }
        };
        xhr.onerror = function () {
            self.setUploadSpaceStatus('网络错误，无法读取上传空间。', 'error');
        };
        xhr.send();
    };

    EditorUploadModal.prototype.renderUploadSpace = function (data) {
        var list = this.elements.EditorUploadSpaceList;
        var currentPath = data.current_dir_path || '';
        var files = data.file_list || [];
        var currentUrl = data.current_url || '';
        var selectableCount = 0;

        this.state.uploadSpacePath = currentPath;
        if (this.elements.EditorUploadSpacePath) {
            this.elements.EditorUploadSpacePath.textContent = currentPath ? ('当前目录: ' + currentPath) : '当前学案已上传资源';
        }
        if (this.elements.EditorUploadSpaceUp) {
            this.elements.EditorUploadSpaceUp.disabled = !currentPath;
        }
        if (!list) {
            return;
        }

        list.innerHTML = '';
        if (!files.length) {
            this.setUploadSpaceStatus('上传空间里还没有文件。', 'info');
            return;
        }

        for (var i = 0; i < files.length; i++) {
            var item = files[i];
            var node = this.createUploadSpaceItem(item, currentUrl, currentPath);
            if (!item.is_dir && this.isSelectableForMode(item.filename, this.state.uploadSpaceMode)) {
                selectableCount++;
            }
            list.appendChild(node);
        }

        this.setUploadSpaceStatus('共 ' + files.length + ' 项，当前类型可选 ' + selectableCount + ' 个。', 'success');
    };

    EditorUploadModal.prototype.createUploadSpaceItem = function (item, currentUrl, currentPath) {
        var self = this;
        var isDir = !!item.is_dir;
        var fileName = item.filename || '';
        var ext = this.getExtension(fileName);
        var isSelectable = isDir || this.isSelectableForMode(fileName, this.state.uploadSpaceMode);
        var node = document.createElement('button');
        var meta = isDir ? '文件夹' : ((item.filesize ? Math.ceil(item.filesize / 1024) + 'KB' : '文件') + (item.datetime ? ' · ' + item.datetime : ''));

        node.type = 'button';
        node.className = 'editor-upload-space__item' + (isDir ? ' is-dir' : '') + (!isSelectable ? ' is-disabled' : '');
        node.disabled = !isSelectable;
        node.innerHTML =
            '<span class="editor-upload-space__thumb">' + this.getUploadSpaceThumb(item, currentUrl) + '</span>' +
            '<span class="editor-upload-space__meta">' +
                '<strong>' + this.escapeHtml(fileName) + '</strong>' +
                '<small>' + this.escapeHtml(meta) + '</small>' +
            '</span>';

        node.onclick = function () {
            if (isDir) {
                self.loadUploadSpace((currentPath || '') + encodeURIComponent(fileName) + '/');
                return;
            }

            var url = (currentUrl || '') + fileName;
            self.onBrowseSuccess(self.state.uploadSpaceMode, url, fileName);
        };

        if (!isDir && !isSelectable) {
            node.title = '当前插入类型不支持 .' + ext + ' 文件';
        }

        return node;
    };

    EditorUploadModal.prototype.getUploadSpaceThumb = function (item, currentUrl) {
        var fileName = item.filename || '';
        var ext = this.getExtension(fileName);

        if (item.is_dir) {
            return '<span aria-hidden="true">DIR</span>';
        }
        if (item.is_photo) {
            return '<img src="' + this.escapeHtml((currentUrl || '') + fileName) + '" alt="" />';
        }
        if (this.isVideoExtension(ext)) {
            return '<span aria-hidden="true">VID</span>';
        }
        return '<span aria-hidden="true">' + this.escapeHtml((ext || 'FILE').toUpperCase()) + '</span>';
    };

    EditorUploadModal.prototype.setUploadSpaceStatus = function (message, type) {
        var el = this.elements.EditorUploadSpaceStatus;
        if (!el) {
            return;
        }
        el.className = 'editor-upload-space__status';
        if (type) {
            el.classList.add('is-' + type);
        }
        el.textContent = message || '';
    };

    EditorUploadModal.prototype.isSelectableForMode = function (fileName, mode) {
        var ext = this.getExtension(fileName);
        switch (mode) {
            case 'image':
                return /^(gif|jpg|jpeg|png|bmp|tif|tiff|svg)$/i.test(ext);
            case 'flash':
                return ext === 'swf';
            case 'video':
                return this.isVideoExtension(ext);
            case 'freemind':
                return /^(mm|xml)$/i.test(ext);
            case 'file':
            default:
                return true;
        }
    };

    EditorUploadModal.prototype.isVideoExtension = function (ext) {
        return /^(mp4|flv|f4v|m3u8)$/i.test(ext || '');
    };

    EditorUploadModal.prototype.onBrowseSuccess = function (mode, url, fileName) {
        var urlField = this.elements['EditorUpload' + mode.charAt(0).toUpperCase() + mode.slice(1) + 'Url'];
        var titleField = this.elements['EditorUpload' + mode.charAt(0).toUpperCase() + mode.slice(1) + 'Title'];

        this.setStatus(mode, '已从上传空间选择资源。', 'success');
        this.showToast('已选择已上传资源', 'success');

        if (urlField) {
            urlField.value = url;
            urlField.dispatchEvent(new Event('input', { bubbles: true }));
        }

        if (titleField && !titleField.value) {
            titleField.value = fileName || this.getFileName(url);
            titleField.dispatchEvent(new Event('input', { bubbles: true }));
        }
    };

    // --- Preview Updates ---

    EditorUploadModal.prototype.updateFilePreview = function () {
        var url = this.elements.EditorUploadFileUrl.value.trim();
        var title = this.elements.EditorUploadFileTitle.value.trim() || this.getFileName(url) || url;
        var preview = this.elements.EditorUploadFilePreview;

        if (!url) {
            preview.innerHTML = '上传后会在这里显示将要插入编辑器的文件链接。';
            return;
        }

        var safeUrl = this.escapeHtml(url);
        var safeTitle = this.escapeHtml(title);
        preview.innerHTML = `<a class="ke-insertfile" href="${safeUrl}" data-ke-src="${safeUrl}" target="_blank">${safeTitle}</a>`;
    };

    EditorUploadModal.prototype.updateImagePreview = function () {
        var url = this.elements.EditorUploadImageUrl.value.trim();
        var title = this.elements.EditorUploadImageTitle.value.trim() || this.getFileName(url) || '图片';
        var width = this.elements.EditorUploadImageWidth.value.replace(/\D/g, '');
        var height = this.elements.EditorUploadImageHeight.value.replace(/\D/g, '');
        var align = this.elements.EditorUploadImageAlign.value;
        var preview = this.elements.EditorUploadImagePreview;

        if (!url) {
            preview.innerHTML = '上传后会在这里显示将要插入编辑器的图片预览。';
            return;
        }

        var safeUrl = this.escapeHtml(url);
        var safeTitle = this.escapeHtml(title);
        var attrs = '';
        if (width) attrs += ` width="${width}"`;
        if (height) attrs += ` height="${height}"`;
        if (align) attrs += ` align="${align}"`;

        preview.innerHTML = `<img src="${safeUrl}" data-ke-src="${safeUrl}" alt="${safeTitle}" title="${safeTitle}"${attrs} />`;
    };

    EditorUploadModal.prototype.updateFlashPreview = function () {
        var url = this.elements.EditorUploadFlashUrl.value.trim();
        var width = this.elements.EditorUploadFlashWidth.value.replace(/\D/g, '') || '550';
        var height = this.elements.EditorUploadFlashHeight.value.replace(/\D/g, '') || '400';
        var preview = this.elements.EditorUploadFlashPreview;

        if (!url) {
            preview.innerHTML = '填写 Flash 地址后，会在这里展示将写入编辑器的占位信息。';
            return;
        }

        preview.innerHTML = `<div class="editor-upload-modal__embed-placeholder"><strong>Flash</strong><span>${this.escapeHtml(url)}</span><span>${width} x ${height}</span></div>`;
    };

    EditorUploadModal.prototype.updateVideoPreview = function () {
        var url = this.elements.EditorUploadVideoUrl.value.trim();
        var width = this.elements.EditorUploadVideoWidth.value.replace(/\D/g, '') || '800';
        var title = this.elements.EditorUploadVideoTitle.value.trim() || 'web视频';
        var hide = this.elements.EditorUploadVideoHide.checked;
        var preview = this.elements.EditorUploadVideoPreview;

        if (!url) {
            preview.innerHTML = '输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。';
            return;
        }

        if (!/\.(mp4|flv|f4v|m3u8)(\?.*)?(#.*)?$/i.test(url)) {
            preview.textContent = '仅支持 mp4、flv、f4v、m3u8 这几种 web 视频地址。';
            return;
        }

        preview.innerHTML = this.buildVideoHtml(url, width, title, hide);
    };

    EditorUploadModal.prototype.updateFreemindPreview = function () {
        var url = this.elements.EditorUploadFreemindUrl.value.trim();
        var height = this.elements.EditorUploadFreemindHeight.value.replace(/\D/g, '') || '500';
        var preview = this.elements.EditorUploadFreemindPreview;

        if (!url) {
            preview.innerHTML = '填写思维导图地址后，会在这里展示将写入编辑器的嵌入信息。';
            return;
        }

        preview.innerHTML = `<div class="editor-upload-modal__embed-placeholder"><strong>FreeMind</strong><span>${this.escapeHtml(url)}</span><span>高度 ${height} px</span></div>`;
    };

    // --- HTML Builders ---

    EditorUploadModal.prototype.buildVideoHtml = function (url, width, title, hide) {
        var id = 'video_' + Date.now();
        var safeUrl = this.escapeHtml(url);
        var safeTitle = this.escapeHtml(title);
        var safeType = this.escapeHtml(this.getVideoMimeType(url));
        var display = hide ? 'none' : 'block';
        var toggleLabel = hide ? '展开视频' : '收起视频';

        return `
            <div class="editor-upload-video-wrapper">
                <div class="editor-upload-video-toolbar">
                    <button type="button" class="editor-upload-video-toggle" onclick="(function(btn){var panel=document.getElementById('${id}_wrap');if(!panel){return false;}var hidden=panel.style.display==='none';panel.style.display=hidden?'block':'none';btn.setAttribute('aria-expanded', hidden ? 'true' : 'false');btn.innerHTML=hidden?'收起视频':'展开视频';return false;})(this); return false;" aria-expanded="${hide ? 'false' : 'true'}">${toggleLabel}</button>
                    <a class="editor-upload-video-link" href="${safeUrl}" target="_blank">${safeTitle}</a>
                </div>
                <div id="${id}_wrap" class="editor-upload-video-panel" style="display:${display}">
                    <video width="${width}" controls preload="auto" class="video-js vjs-default-skin">
                        <source src="${safeUrl}" type="${safeType}">
                    </video>
                </div>
            </div>
        `;
    };

    EditorUploadModal.prototype.buildFlashHtml = function (url, width, height) {
        if (window.KindEditor && window.KindEditor.mediaImg) {
            return window.KindEditor.mediaImg('../kindeditor/themes/common/blank.gif', {
                src: url,
                type: window.KindEditor.mediaType('.swf'),
                width: width,
                height: height,
                quality: 'high'
            });
        }
        return `[Flash: ${url}]`;
    };

    EditorUploadModal.prototype.buildFreemindHtml = function (url, height) {
        var id = 'PlayerMind' + Date.now();
        return `
            <div id="${id}" style="margin: auto; background:#666666;height:${height}px">FreeMind </br>
            <script type="text/javascript" src="../Plugins/freemind/flashobject.js"></script>
            <script type="text/javascript">
              var fo = new FlashObject("../Plugins/freemind/visorFreemind.swf", "visorFreeMind", "100%", "${height}", 6, "#9999ff");
              fo.addParam("quality", "high");
              fo.addParam("bgcolor", "#ffffff");
              fo.addVariable("openUrl", "_blank");
              fo.addVariable("initLoadFile", "${this.escapeHtml(url)}");
              fo.addVariable("startCollapsedToLevel","5");
              fo.write("${id}");
            </script>
            </div><br/>
        `;
    };

    EditorUploadModal.prototype.buildTableHtml = function (rows, cols, width) {
        var rowsNum = Math.min(30, Math.max(1, parseInt(rows, 10) || 3));
        var colsNum = Math.min(12, Math.max(1, parseInt(cols, 10) || 3));
        var styleWidth = ' style="width:100%;"';
        var w = String(width == null ? '' : width).trim();
        if (w) {
            var percentMatch = w.match(/^(\d{1,3})%$/);
            if (percentMatch) {
                styleWidth = ' style="width:' + Math.min(100, parseInt(percentMatch[1], 10)) + '%;"';
            } else if (/^\d{1,3}$/.test(w)) {
                styleWidth = ' style="width:' + Math.min(100, parseInt(w, 10)) + '%;"';
            }
        }
        var html = '<table border="1"' + styleWidth + '><tbody>';
        for (var r = 0; r < rowsNum; r++) {
            html += '<tr>';
            for (var c = 0; c < colsNum; c++) {
                html += '<td>&nbsp;</td>';
            }
            html += '</tr>';
        }
        html += '</tbody></table>';
        return html;
    };

    EditorUploadModal.prototype.updateTablePreview = function () {
        var el = this.elements.EditorUploadTablePreview;
        if (!el) return;
        var rows = parseInt(this.elements.EditorUploadTableRows.value, 10) || 3;
        var cols = parseInt(this.elements.EditorUploadTableCols.value, 10) || 3;
        var width = this.elements.EditorUploadTableWidth.value || '';
        if (rows > 30 || rows < 1 || cols > 12 || cols < 1) {
            el.textContent = '行列数超出范围（行最多30，列最多12）。';
            return;
        }
        el.innerHTML = this.buildTableHtml(rows, cols, width);
        var table = el.querySelector('table');
        if (table) {
            table.style.maxWidth = '100%';
            table.style.height = 'auto';
        }
    };

    // --- Action Methods ---

    EditorUploadModal.prototype.uploadFolderSelected = function () {
        var input = this.elements.EditorUploadFolderUpload;
        if (!input || !input.files || !input.files.length) {
            return;
        }

        var files = [];
        for (var i = 0; i < input.files.length; i++) {
            files.push(input.files[i]);
        }
        if (!files.length) {
            return;
        }

        var self = this;
        var basePath = this.state.uploadSpacePath || '';
        var current = 0;
        var okCount = 0;
        var skipCount = 0;

        this.setStatus('file', '正在上传文件夹（共 ' + files.length + ' 个文件）...', 'info');

        function dirOf(relativeFull) {
            var idx = (relativeFull || '').lastIndexOf('/');
            return idx > 0 ? relativeFull.substring(0, idx + 1) : '';
        }

        function finish() {
            input.value = '';
            self.setStatus('file', '文件夹上传完成：成功 ' + okCount + ' 个，跳过 ' + skipCount + ' 个。', okCount ? 'success' : 'error');
            self.showToast('文件夹上传完成：成功 ' + okCount + ' 个，跳过 ' + skipCount + ' 个', okCount ? 'success' : 'error');
            if (okCount > 0) {
                var target = self.state.uploadSpacePath || '';
                self.state.uploadSpaceMode = 'file';
                if (self.elements.EditorUploadSpace) {
                    self.elements.EditorUploadSpace.hidden = false;
                }
                if (self.elements.EditorUploadSpaceTitle) {
                    self.elements.EditorUploadSpaceTitle.textContent = self.getUploadSpaceTitle('file');
                }
                self.loadUploadSpace(target);
            }
        }

        function next() {
            if (current >= files.length) {
                finish();
                return;
            }
            var file = files[current];
            current++;
            var webPath = file.webkitRelativePath || file.name || '';
            var folderRel = basePath + dirOf(webPath);
            self.uploadFolderSingle(file, folderRel, function (ok) {
                if (ok) {
                    okCount++;
                } else {
                    skipCount++;
                }
                if (current < files.length) {
                    self.setStatus('file', '正在上传文件夹（' + current + '/' + files.length + '）...', 'info');
                }
                next();
            });
        }

        next();
    };

    EditorUploadModal.prototype.uploadFolderSingle = function (file, rel, done) {
        var url = this.config.uploadUrl;
        url += (url.indexOf('?') === -1 ? '?' : '&');
        url += 'cid=' + encodeURIComponent(this.config.cid || '');
        url += '&Ty=' + encodeURIComponent(this.config.ty || 'Course');
        url += '&dir=file';
        if (rel) {
            url += '&rel=' + encodeURIComponent(rel);
        }

        var formData = new FormData();
        formData.append('imgFile', file);

        var xhr = new XMLHttpRequest();
        xhr.open('POST', url, true);
        xhr.onload = function () {
            var ok = false;
            if (xhr.status === 200) {
                try {
                    var res = JSON.parse(xhr.responseText);
                    ok = !!(res && res.error === 0);
                } catch (e) {
                    ok = false;
                }
            }
            if (done) done(ok);
        };
        xhr.onerror = function () {
            if (done) done(false);
        };
        xhr.send(formData);
    };

    EditorUploadModal.prototype.uploadFile = function (fileInput, mode) {
        var self = this;
        if (!fileInput.files.length) return;
        
        var file = fileInput.files[0];
        var formData = new FormData();
        formData.append('imgFile', file);
        
        var url = this.config.uploadUrl;
        url += (url.indexOf('?') === -1 ? '?' : '&') + 'cid=' + encodeURIComponent(this.config.cid) + '&Ty=' + encodeURIComponent(this.config.ty) + '&dir=' + encodeURIComponent(this.getUploadDir(mode));

        this.state.isUploading = true;
        this.setStatus(mode, '正在上传: ' + file.name + '...', 'info');

        var xhr = new XMLHttpRequest();
        xhr.open('POST', url, true);
        xhr.onload = function () {
            self.state.isUploading = false;
            if (xhr.status === 200) {
                try {
                    var res = JSON.parse(xhr.responseText);
                    if (res.error === 0) {
                        self.onUploadSuccess(mode, res.url, file.name);
                    } else {
                        self.setStatus(mode, '上传失败: ' + (res.message || '未知错误'), 'error');
                    }
                } catch (e) {
                    self.setStatus(mode, '服务器响应格式错误', 'error');
                }
            } else {
                self.setStatus(mode, '上传失败, 状态码: ' + xhr.status, 'error');
            }
        };
        xhr.onerror = function () {
            self.state.isUploading = false;
            self.setStatus(mode, '网络错误, 请检查连接', 'error');
        };
        xhr.send(formData);
    };

    EditorUploadModal.prototype.onUploadSuccess = function (mode, url, fileName) {
        this.showToast('文件上传成功', 'success');
        this.setStatus(mode, '上传成功!', 'success');
        
        var urlField = this.elements['EditorUpload' + mode.charAt(0).toUpperCase() + mode.slice(1) + 'Url'];
        var titleField = this.elements['EditorUpload' + mode.charAt(0).toUpperCase() + mode.slice(1) + 'Title'];
        
        if (urlField) {
            urlField.value = url;
            // Trigger input event to update preview
            var event = new Event('input', { bubbles: true });
            urlField.dispatchEvent(event);
        }
        
        if (titleField && !titleField.value) {
            titleField.value = fileName;
            var eventTitle = new Event('input', { bubbles: true });
            titleField.dispatchEvent(eventTitle);
        }

        if (mode === 'video' && this.elements.EditorUploadVideoHide) {
            this.elements.EditorUploadVideoHide.checked = false;
        }
    };

    EditorUploadModal.prototype.submit = function () {
        var mode = this.state.mode;
        var html = '';

        if (mode === 'file') {
            var url = this.elements.EditorUploadFileUrl.value.trim();
            var title = this.elements.EditorUploadFileTitle.value.trim() || this.getFileName(url) || url;
            if (!url) { this.showToast('请输入文件链接', 'error'); return; }
            html = `<a class="ke-insertfile" href="${this.escapeHtml(url)}" data-ke-src="${this.escapeHtml(url)}" target="_blank">${this.escapeHtml(title)}</a>`;
        } else if (mode === 'image') {
            var url = this.elements.EditorUploadImageUrl.value.trim();
            var title = this.elements.EditorUploadImageTitle.value.trim() || this.getFileName(url) || '图片';
            var width = this.elements.EditorUploadImageWidth.value.replace(/\D/g, '');
            var height = this.elements.EditorUploadImageHeight.value.replace(/\D/g, '');
            var align = this.elements.EditorUploadImageAlign.value;
            if (!url) { this.showToast('请输入图片地址', 'error'); return; }
            var attrs = '';
            if (width) attrs += ` width="${width}"`;
            if (height) attrs += ` height="${height}"`;
            if (align) attrs += ` align="${align}"`;
            html = `<img src="${this.escapeHtml(url)}" data-ke-src="${this.escapeHtml(url)}" alt="${this.escapeHtml(title)}" title="${this.escapeHtml(title)}"${attrs} />`;
        } else if (mode === 'flash') {
            var url = this.elements.EditorUploadFlashUrl.value.trim();
            var width = this.elements.EditorUploadFlashWidth.value.replace(/\D/g, '') || '550';
            var height = this.elements.EditorUploadFlashHeight.value.replace(/\D/g, '') || '400';
            if (!url) { this.showToast('请输入 Flash 地址', 'error'); return; }
            html = this.buildFlashHtml(url, width, height);
        } else if (mode === 'video') {
            var url = this.elements.EditorUploadVideoUrl.value.trim();
            var width = this.elements.EditorUploadVideoWidth.value.replace(/\D/g, '') || '800';
            var title = this.elements.EditorUploadVideoTitle.value.trim() || 'web视频';
            var hide = this.elements.EditorUploadVideoHide.checked;
            if (!url) { this.showToast('请输入视频地址', 'error'); return; }
            html = this.buildVideoHtml(url, width, title, hide);
        } else if (mode === 'freemind') {
            var url = this.elements.EditorUploadFreemindUrl.value.trim();
            var height = this.elements.EditorUploadFreemindHeight.value.replace(/\D/g, '') || '500';
            if (!url) { this.showToast('请输入思维导图地址', 'error'); return; }
            html = this.buildFreemindHtml(url, height);
        } else if (mode === 'table') {
            var rows = this.elements.EditorUploadTableRows.value;
            var cols = this.elements.EditorUploadTableCols.value;
            var width = this.elements.EditorUploadTableWidth.value;
            html = this.buildTableHtml(rows, cols, width);
        }

        if (html) {
            this.insertHtml(html);
            this.showToast('内容已插入编辑器', 'success');
            this.close();
        }
    };

    // 文件链接为 html 网页地址时，直接按 iframe 结构插入编辑器
    EditorUploadModal.prototype.insertIframeStruct = function () {
        var url = this.elements.EditorUploadFileUrl.value.trim();

        if (!/\.html?([?#].*)?$/i.test(url)) {
            this.showToast('请在“文件链接”中填写以 .html 结尾的网页地址', 'error');
            this.elements.EditorUploadFileUrl.focus();
            return;
        }

        var html = this.buildIframeHtml(url);
        this.insertHtml(html);
        this.showToast('iframe 结构已插入编辑器', 'success');
        this.close();
    };

    // 生成带全屏/还原按钮的 iframe 结构（上下各一个居中按钮；脚本用行内 onclick，避免被编辑器过滤）
    EditorUploadModal.prototype.buildIframeHtml = function (url) {
        var frameId = 'olframe' + Date.now().toString(36) + Math.floor(Math.random() * 1000);
        var script = "var f=document.getElementById('" + frameId + "');"
            + 'var d=document,e=d.fullscreenElement||d.webkitFullscreenElement||d.msFullscreenElement;'
            + 'if(e){if(d.exitFullscreen){d.exitFullscreen();}else if(d.webkitExitFullscreen){d.webkitExitFullscreen();}else if(d.msExitFullscreen){d.msExitFullscreen();}}'
            + 'else if(f.requestFullscreen){f.requestFullscreen();}else if(f.webkitRequestFullscreen){f.webkitRequestFullscreen();}else if(f.msRequestFullscreen){f.msRequestFullscreen();}';
        var buttonBar = '<div style="text-align:center;margin:6px 0;">\n'
            + '<button type="button" onclick="' + script + '" style="padding:4px 12px;border:1px solid #cbd5e1;border-radius:6px;background:#f8fafc;color:#334155;font-size:13px;cursor:pointer;">全屏 / 还原</button>\n'
            + '</div>';

        return buttonBar + '\n'
            + '<iframe id="' + frameId + '" src="' + this.escapeHtml(url) + '" width="100%" height="800" allowfullscreen="allowfullscreen"></iframe>\n'
            + buttonBar;
    };

    EditorUploadModal.prototype.insertHtml = function (html) {
        var editorType = this.config.getCurrentEditor();
        this.restoreSelection();

        if (editorType === 'kindeditor' && this.config.kindEditor) {
            this.config.kindEditor.insertHtml(html);
        } else if (editorType === 'wangeditor' && this.config.wangEditor) {
            // Check if it's wangEditor v5 or older
            if (this.config.wangEditor.dangerouslyInsertHtml) {
                this.config.wangEditor.dangerouslyInsertHtml(html);
            } else {
                this.config.wangEditor.txt.html(this.config.wangEditor.txt.html() + html);
            }
        } else if (editorType === 'vditor' && this.config.vditor) {
            // Vditor insertion (Markdown or HTML)
            this.config.vditor.insertValue(html);
        }
    };

    // --- Selection Management ---

    EditorUploadModal.prototype.captureSelection = function () {
        var editorType = this.config.getCurrentEditor();
        if (editorType === 'kindeditor' && this.config.kindEditor) {
            try {
                this.config.kindEditor.focus();
                if (this.config.kindEditor.cmd && this.config.kindEditor.cmd.range) {
                    this.state.selectionBookmark = this.config.kindEditor.cmd.range.createBookmark(true);
                }
            } catch (e) {
                this.state.selectionBookmark = null;
            }
        }
    };

    EditorUploadModal.prototype.restoreSelection = function () {
        var editorType = this.config.getCurrentEditor();
        if (editorType === 'kindeditor' && this.config.kindEditor) {
            try {
                this.config.kindEditor.focus();
                if (this.state.selectionBookmark && this.config.kindEditor.cmd && this.config.kindEditor.cmd.range) {
                    this.config.kindEditor.cmd.range.moveToBookmark(this.state.selectionBookmark);
                    this.config.kindEditor.select();
                }
            } catch (e) {
                this.state.selectionBookmark = null;
            }
        }
    };

    // --- Utils ---

    EditorUploadModal.prototype.escapeHtml = function (value) {
        return (value || '').replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    };

    EditorUploadModal.prototype.getFileName = function (url) {
        if (!url) return '';
        var cleaned = url.split('#')[0].split('?')[0];
        var segments = cleaned.split('/');
        return segments.length ? decodeURIComponent(segments[segments.length - 1]) : '';
    };

    EditorUploadModal.prototype.getExtension = function (fileName) {
        var cleanName = (fileName || '').split('#')[0].split('?')[0];
        var match = cleanName.match(/\.([a-z0-9]+)$/i);
        return match ? match[1].toLowerCase() : '';
    };

    EditorUploadModal.prototype.getVideoMimeType = function (url) {
        var ext = this.getExtension(url);
        if (ext === 'm3u8') {
            return 'application/x-mpegURL';
        }
        if (ext === 'flv') {
            return 'video/x-flv';
        }
        return 'video/mp4';
    };

    EditorUploadModal.prototype.showToast = function (message, type) {
        var self = this;
        var toast = this.elements.EditorToast;
        var toastIcon = this.elements.EditorToastIcon;
        var toastMessage = this.elements.EditorToastMessage;
        var toastType = type || 'info';

        if (!toast || !message) return;

        toast.className = 'editor-toast is-visible is-' + toastType;
        
        var icons = {
            success: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M16.5 5.5 8 14 3.5 9.5" stroke-linecap="round" stroke-linejoin="round"></path></svg>',
            error: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 6v4" stroke-linecap="round"></path><circle cx="10" cy="13.5" r="0.8" fill="currentColor" stroke="none"></circle><path d="M8.7 3.8 2.9 14a1.5 1.5 0 0 0 1.3 2.2h11.6a1.5 1.5 0 0 0 1.3-2.2L11.3 3.8a1.5 1.5 0 0 0-2.6 0Z" stroke-linejoin="round"></path></svg>',
            info: '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M10 8.2v4.3" stroke-linecap="round"></path><circle cx="10" cy="5.6" r="0.9" fill="currentColor" stroke="none"></circle><circle cx="10" cy="10" r="7" stroke-linecap="round"></circle></svg>'
        };
        
        if (toastIcon) toastIcon.innerHTML = icons[toastType];
        if (toastMessage) toastMessage.textContent = message;

        if (this.state.toastTimer) clearTimeout(this.state.toastTimer);
        this.state.toastTimer = setTimeout(function () {
            toast.classList.remove('is-visible');
        }, type === 'error' ? 4000 : 2500);
    };

    window.EditorUploadModal = EditorUploadModal;

})(window, document);
