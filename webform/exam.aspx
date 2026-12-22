<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="exam.aspx.cs" Inherits="webform_exam" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="bootstrap.min.css" rel="stylesheet">   
    <link href="summernote-bs5.min.css" rel="stylesheet">  
    <link rel="stylesheet" href="github.min.css">   
    <script src="jquery-3.6.0.min.js"></script>    
    <script src="bootstrap.bundle.min.js"></script>   
    <script src="summernote-bs5.min.js"></script>   
    <script src="summernote-zh-CN.min.js"></script>   
    <script src="highlight.min.js"></script>    
    <link href="paper.css" rel="stylesheet">
    <style>
        .shuffle-checkboxes { display: flex; flex-wrap: wrap; gap: 0.5rem; padding: 0.5rem 0.75rem; border-top: 1px solid #e2e8f0; }
        .shuffle-cb-label { display: flex; align-items: center; gap: 0.3rem; font-size: 12px; color: #475569; cursor: pointer; }
        .shuffle-cb-label input { margin: 0; }
        /* HTML 模板弹窗 */
        .tpl-modal { display: none; position: fixed; inset: 0; z-index: 1100; background: rgba(15, 23, 42, 0.45); align-items: center; justify-content: center; padding: 1rem; }
        .tpl-modal.show { display: flex; }
        .tpl-modal-content { width: 660px; max-width: 96%; max-height: 86vh; display: flex; flex-direction: column; background: #ffffff; border-radius: 16px; overflow: hidden; box-shadow: 0 24px 60px rgba(15, 23, 42, 0.28); }
        .tpl-modal-header { display: flex; align-items: center; justify-content: space-between; padding: 1rem 1.25rem; border-bottom: 1px solid #e2e8f0; }
        .tpl-modal-header h3 { margin: 0; font-size: 1.05rem; color: #0f172a; }
        .tpl-modal-close { border: none; background: transparent; font-size: 1.5rem; line-height: 1; color: #64748b; cursor: pointer; }
        .tpl-modal-body { padding: 1rem 1.25rem; overflow-y: auto; }
        .tpl-modal-tip { margin: 0 0 0.75rem; font-size: 0.82rem; line-height: 1.75; color: #475569; }
        .tpl-modal-tip code { padding: 0.1rem 0.35rem; border-radius: 6px; background: #eef2ff; color: #4338ca; font-size: 0.78rem; }
        .tpl-modal-status { margin-bottom: 0.6rem; font-size: 0.85rem; font-weight: 600; color: #1d4ed8; }
        .tpl-modal-preview { margin: 0; max-height: 320px; overflow: auto; padding: 0.75rem; border-radius: 10px; background: #0f172a; color: #e2e8f0; font-size: 0.75rem; line-height: 1.6; white-space: pre-wrap; word-break: break-all; }
        .tpl-modal-footer { display: flex; justify-content: flex-end; gap: 0.6rem; padding: 0.9rem 1.25rem; border-top: 1px solid #e2e8f0; background: #f8fafc; }
        .tpl-badge { display: inline-flex; align-items: center; justify-content: center; padding: 0 5px; height: 18px; border-radius: 9px; background: #e0e7ff; color: #4338ca; font-size: 10px; font-weight: 700; }
        /* HTML 模板样例列表 */
        .tpl-samples { margin: 0 0 0.9rem; padding: 0.85rem 0.95rem; border-radius: 12px; background: #f8fafc; border: 1px solid #e2e8f0; }
        .tpl-samples-title { font-size: 0.82rem; font-weight: 700; color: #334155; margin-bottom: 0.6rem; }
        .tpl-sample-item { display: flex; align-items: center; gap: 0.65rem; padding: 0.55rem 0; border-top: 1px dashed #e2e8f0; }
        .tpl-sample-item:first-child { border-top: none; padding-top: 0; }
        .tpl-sample-info { flex: 1; min-width: 0; }
        .tpl-sample-name { font-size: 0.85rem; font-weight: 600; color: #1e293b; }
        .tpl-sample-desc { font-size: 0.76rem; color: #64748b; margin-top: 2px; }
        .tpl-sample-actions { display: flex; gap: 0.4rem; flex-shrink: 0; }
        .tpl-sample-actions .bank-btn { padding: 0.3rem 0.7rem; font-size: 0.78rem; }
        /* 模板实时预览 */
        .tpl-live-bar { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 0.5rem; }
        .tpl-live-bar .bank-btn { padding: 0.3rem 0.7rem; font-size: 0.78rem; }
        .tpl-live-hint { font-size: 0.74rem; color: #94a3b8; }
        .tpl-live { margin: 0; max-height: 320px; overflow: auto; padding: 1rem; border-radius: 10px; background: #f1f5f9; border: 1px solid #e2e8f0; }
        .tpl-live-empty { font-size: 0.8rem; color: #94a3b8; line-height: 1.7; }
        .tpl-demo-stem { margin-bottom: 0.6rem; font-size: 0.92rem; font-weight: 600; line-height: 1.7; color: #1e293b; }
        .tpl-demo-options { display: flex; flex-direction: column; gap: 0.4rem; }
        .tpl-demo-option { display: flex; align-items: center; gap: 0.4rem; font-size: 0.85rem; color: #334155; }
        .tpl-demo-option input { pointer-events: none; }
        /* ===== 拖拽题编辑器 ===== */
        .drag-editor { display: flex; flex-direction: column; gap: 0.9rem; }
        .drag-target-bar { display: flex; align-items: center; gap: 0.6rem; flex-wrap: wrap; }
        .drag-target-btn { padding: 0.32rem 0.75rem; font-size: 0.78rem; }
        .drag-target-name { font-size: 0.78rem; color: #64748b; }
        .drag-canvas-wrap { position: relative; width: 100%; border-radius: 12px; border: 1px dashed #cbd5e1; background: #f8fafc; overflow: auto; }
        /* 画布宽度由 JS 按「原图宽 × 缩放比例」显式设置，居中；放大超出容器时由外层滚动 */
        .drag-canvas { position: relative; display: block; width: 100%; margin: 0 auto; user-select: none; }
        .drag-canvas-img { display: block; width: 100%; height: auto; pointer-events: none; }
        /* 目标图缩放工具条：让上传的图按原图比例显示，并可放大缩小 */
        .drag-zoom-bar { display: flex; align-items: center; gap: 0.4rem; flex-wrap: wrap; font-size: 0.76rem; color: #475569; }
        .drag-zoom-btn { padding: 0.18rem 0.5rem; font-family: inherit; font-size: 0.76rem; border: 1px solid #cbd5e1; border-radius: 6px; background: #fff; color: #334155; cursor: pointer; }
        .drag-zoom-btn:hover { border-color: #6366f1; background: #eef2ff; color: #4338ca; }
        .drag-zoom-val { min-width: 46px; text-align: center; font-variant-numeric: tabular-nums; }
        .drag-zoom-hint { color: #94a3b8; }
        .drag-canvas-empty { display: flex; align-items: center; justify-content: center; height: 160px; color: #94a3b8; font-size: 0.82rem; }
        .drag-hotspot-overlay { position: absolute; box-sizing: border-box; border: 2px solid #6366f1; border-radius: 6px; background: rgba(99, 102, 241, 0.14); cursor: move; }
        .drag-hotspot-overlay.active { border-color: #16a34a; background: rgba(22, 163, 74, 0.18); }
        .drag-hotspot-num { position: absolute; top: -10px; left: -10px; display: inline-flex; align-items: center; justify-content: center; min-width: 20px; height: 20px; padding: 0 4px; border-radius: 10px; background: #6366f1; color: #fff; font-size: 11px; font-weight: 700; }
        .drag-hotspot-overlay.active .drag-hotspot-num { background: #16a34a; }
        .drag-hotspot-answer { position: absolute; left: 0; right: 0; bottom: 0; padding: 1px 4px; background: rgba(15, 23, 42, 0.62); color: #fff; font-size: 10px; text-align: center; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .drag-hotspot-handle { position: absolute; right: -5px; bottom: -5px; width: 11px; height: 11px; border-radius: 3px; background: #6366f1; cursor: nwse-resize; }
        .drag-hotspot-overlay.active .drag-hotspot-handle { background: #16a34a; }
        .drag-hotspot-del { position: absolute; top: -10px; right: -10px; width: 18px; height: 18px; border: none; border-radius: 50%; background: #ef4444; color: #fff; font-size: 11px; line-height: 1; cursor: pointer; }
        .drag-source-section { padding: 0.7rem 0.8rem; border-radius: 12px; background: #f8fafc; border: 1px solid #e2e8f0; }
        .drag-source-head { display: flex; align-items: center; gap: 0.5rem; flex-wrap: wrap; margin-bottom: 0.55rem; }
        .drag-source-title { font-size: 0.8rem; font-weight: 700; color: #334155; }
        .drag-source-head label { display: inline-flex; align-items: center; gap: 0.25rem; font-size: 0.76rem; color: #475569; }
        .drag-source-pool { display: flex; flex-wrap: wrap; gap: 0.5rem; }
        .drag-source-item { position: relative; display: flex; align-items: center; gap: 0.4rem; padding: 0.3rem 0.55rem; border-radius: 8px; background: #fff; border: 1px solid #e2e8f0; font-size: 0.78rem; color: #334155; }
        .drag-source-item img { width: 34px; height: 34px; object-fit: contain; border-radius: 6px; background: #f1f5f9; }
        .drag-source-del { border: none; background: transparent; color: #ef4444; cursor: pointer; font-size: 0.8rem; padding: 0; }
        .drag-source-no { display: inline-flex; align-items: center; justify-content: center; min-width: 16px; height: 16px; padding: 0 3px; border-radius: 8px; background: #eef2ff; color: #4338ca; font-size: 10px; font-weight: 700; flex-shrink: 0; }
        .drag-source-empty { font-size: 0.76rem; color: #94a3b8; }
        /* 打乱顺序预览 */
        .drag-shuffle-preview { display: none; margin-bottom: 0.55rem; padding: 0.55rem 0.65rem; border-radius: 10px; background: #eef2ff; border: 1px dashed #c7d2fe; }
        .drag-shuffle-head { margin-bottom: 0.45rem; font-size: 0.74rem; font-weight: 600; color: #4338ca; }
        .drag-shuffle-strip { display: flex; flex-wrap: wrap; gap: 0.5rem; }
        .drag-hotspot-list { margin-top: 0.7rem; }
        .drag-hotspot-row { display: flex; flex-wrap: wrap; align-items: center; gap: 0.5rem; padding: 0.4rem 0; border-top: 1px dashed #e2e8f0; font-size: 0.78rem; }
        .drag-hotspot-row:first-child { border-top: none; }
        .drag-hotspot-row-no { display: inline-flex; align-items: center; justify-content: center; width: 20px; height: 20px; border-radius: 50%; background: #eef2ff; color: #4338ca; font-size: 11px; font-weight: 700; flex-shrink: 0; }
        .drag-hotspot-row input[type="number"] { width: 58px; padding: 0.2rem 0.35rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.78rem; }
        .drag-hotspot-row select { flex: 1; min-width: 0; padding: 0.25rem 0.4rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.78rem; }
        .drag-row-thumb { display: inline-flex; align-items: center; justify-content: center; width: 30px; height: 30px; flex-shrink: 0; padding: 0; font-family: inherit; border-radius: 6px; border: 1px solid #cbd5e1; background: #f8fafc; cursor: pointer; overflow: hidden; }
        .drag-row-thumb:hover { border-color: #6366f1; background: #eef2ff; }
        .drag-row-thumb img { width: 100%; height: 100%; object-fit: contain; }
        .drag-row-thumb-text { max-width: 100%; padding: 0 2px; font-size: 10px; line-height: 1.2; color: #334155; text-align: center; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .drag-row-thumb-empty { color: #94a3b8; font-size: 0.85rem; font-weight: 700; }
        /* 素材拾取面板：点缩略图直接设为答案 */
        .drag-item-picker { flex: 0 0 100%; display: flex; flex-wrap: wrap; gap: 0.5rem; margin-top: 0.4rem; padding: 0.5rem 0.6rem; border-radius: 10px; background: #f8fafc; border: 1px dashed #c7d2fe; }
        .drag-item-picker-opt { position: relative; display: flex; align-items: center; justify-content: center; gap: 0.3rem; padding: 0.3rem 0.45rem; font-family: inherit; border-radius: 8px; border: 1px solid #e2e8f0; background: #fff; cursor: pointer; }
        .drag-item-picker-opt:hover { border-color: #6366f1; }
        .drag-item-picker-opt.selected { border-color: #16a34a; background: #f0fdf4; }
        .drag-item-picker-opt img { width: 44px; height: 44px; object-fit: contain; border-radius: 6px; background: #f1f5f9; }
        .drag-item-picker-text { max-width: 92px; font-size: 0.76rem; color: #334155; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .drag-hotspot-row .drag-row-del { border: none; background: transparent; color: #ef4444; cursor: pointer; font-size: 0.85rem; padding: 0 0.2rem; }
        /* 悬停放大预览：定位到 body 的浮层，避免被题目卡片的 overflow 裁剪 */
        .drag-source-item[data-zoom-value] { cursor: zoom-in; }
        .drag-zoom-layer { display: none; position: fixed; z-index: 1200; max-width: min(340px, 90vw); padding: 6px; border-radius: 10px; background: #fff; border: 1px solid #cbd5e1; box-shadow: 0 14px 34px rgba(15, 23, 42, 0.25); pointer-events: none; }
        .drag-zoom-layer.show { display: block; }
        .drag-zoom-layer img { display: block; width: auto; height: auto; max-width: 320px; max-height: 260px; object-fit: contain; border-radius: 6px; background: #f8fafc; }
        .drag-zoom-layer .drag-zoom-text { display: block; max-width: 300px; padding: 4px 6px; font-size: 0.88rem; line-height: 1.5; color: #1e293b; word-break: break-all; }
    </style>

    <div class="container exam-editor-page">
        <div class="exam-editor-shell">
            <div class="exam-editor-main">
                <div class="panel edit-area" id="editArea">
                </div>
            </div>
            <aside class="exam-editor-sidebar">
                <div class="floating-action-bar" title="测验工具栏">
                    <div class="toolbar-group toolbar-group-status">
                        <div class="exam-page-heading">
                            <div class="exam-page-eyebrow">课堂测验</div>
                            <div class="exam-page-title">测验编辑器</div>
                            <div class="exam-page-meta">统一设置标题、描述、题目内容与 AI 评价方式。</div>
                        </div>
                        <label class="floating-score-editor">
                            <span class="btn-icon">💰</span>
                            <span id="examScore" class="btn-text">00 分</span>
                        </label>
                        <div class="exam-side-ai-setting" id="examSideAiSetting">
                            <div class="exam-side-ai-setting__header">
                                <span class="exam-side-ai-setting__title">AI 评测</span>
                                <span class="exam-side-ai-setting__status" id="examSideAiStatus">当前试卷未启用</span>
                            </div>
                            <label class="exam-side-ai-setting__toggle">
                                <span class="exam-side-ai-setting__toggle-text">启用 AI 评测，提交后生成 AI 测验评估。</span>
                                <input type="checkbox" id="examSideAiToggle" onchange="updateExamAiAssessment(this.checked)">
                            </label>
                        </div>
                    </div>
                    <div class="toolbar-group toolbar-group-actions">
                        <button type="button" class="floating-btn floating-btn-preview-modal" id="previewModalBtn" title="模态预览">
                            <span class="btn-icon">👁</span>
                            <span class="btn-text">模态预览</span>
                        </button>
                        <button type="button" class="floating-btn floating-btn-tpl" id="examTplBtn" title="整卷 HTML 模板" onclick="openTplModal('exam')">
                            <span class="btn-icon">🧩</span>
                            <span class="btn-text">整卷模板</span>
                        </button>
                        <button type="button" class="floating-btn floating-btn-save" id="saveExamBtn" title="保存为JSON文件">
                            <span class="btn-icon">💾</span>
                            <span class="btn-text">保存作品</span>
                        </button>
                        <div class="shuffle-checkboxes">
                            <label class="shuffle-cb-label"><input type="checkbox" id="shuffleQuestionsCb"> 题目乱序</label>
                            <label class="shuffle-cb-label"><input type="checkbox" id="shuffleOptionsCb"> 选项乱序</label>
                            <label class="shuffle-cb-label" title="选中：学生交卷后显示答案与题目详情；不选：交卷后只显示成绩"><input type="checkbox" id="showAnswerCb"> 显示答案</label>
                            <label class="shuffle-cb-label" title="选中：学生交卷后允许点击订正按钮修改答案；不选：交卷后隐藏订正按钮"><input type="checkbox" id="allowCorrectCb" checked> 允许订正</label>
                        </div>
                        <button type="button" class="floating-btn floating-btn-bank" id="importFromBankBtn" title="从题库导入">
                            <span class="btn-icon">📚</span>
                            <span class="btn-text">题库导入</span>
                        </button>
                        <button type="button" class="floating-btn floating-btn-import" id="importBtn" title="导入JSON文件">
                            <span class="btn-icon">📁</span>
                            <span class="btn-text">导入文件</span>
                        </button>
                        <a href="convertor.html" target="_blank" class="floating-btn floating-btn-convertor" title="题目格式转换工具" id="convertorBtn">
                            <span class="btn-icon">✨</span>
                            <span class="btn-text">格式转换</span>
                        </a>
                        <button type="button" class="floating-btn floating-btn-clear" id="clearExamBtn" title="清空所有试题">
                            <span class="btn-icon">🗑️</span>
                            <span class="btn-text">清空题目</span>
                        </button>
                        <a href="<%=Fpage %>" class="floating-btn floating-btn-single-editor" title="返回学案">
                            <span class="btn-icon">↩</span>
                            <span class="btn-text">返回学案</span>
                        </a>
                    </div>
                    <input type="file" id="importFileInput" accept=".json" style="display: none;">
                </div>
            </aside>
        </div>
    </div>
    
    <!-- 预览模态框 -->
    <div class="preview-modal" id="previewModal">
        <div class="preview-content">
            <span class="close">&times;</span>
            <div id="previewArea">
            </div>
        </div>
    </div>
    
    <!-- 题库导入模态框 -->
    <div class="bank-modal" id="bankModal">
        <div class="bank-modal-content">
            <div class="bank-modal-header">
                <h3>从题库导入题目</h3>
                <button type="button" class="bank-modal-close" onclick="closeBankModal()">&times;</button>
            </div>
            <div class="bank-modal-body">
                <div class="bank-sidebar">
                    <div class="bank-filter">
                        <select id="bankSelect" onchange="loadBankQuestions()">
                            <option value="0">全部题库</option>
                        </select>
                    </div>
                    <div class="bank-filter">
                        <select id="questionTypeFilter" onchange="loadBankQuestions()">
                            <option value="0">全部题型</option>
                            <option value="1">单选题</option>
                            <option value="2">多选题</option>
                            <option value="3">判断题</option>
                            <option value="4">填空题</option>
                            <option value="5">简答题</option>
                        </select>
                    </div>
                    <div class="bank-filter">
                        <select id="difficultyFilter" onchange="loadBankQuestions()">
                            <option value="0">全部难度</option>
                            <option value="1">简单</option>
                            <option value="2">中等</option>
                            <option value="3">困难</option>
                        </select>
                    </div>
                    <div class="bank-filter">
                        <input type="text" id="keywordFilter" placeholder="搜索题目..." onkeyup="searchQuestions(event)">
                    </div>
                </div>
                <div class="bank-main">
                    <div class="bank-toolbar">
                        <label class="bank-select-all">
                            <input type="checkbox" id="selectAllQuestions" onchange="toggleSelectAll()">
                            <span>全选</span>
                        </label>
                        <span class="bank-selected-count">已选 <strong id="selectedCount">0</strong> 题</span>
                    </div>
                    <div class="bank-question-list" id="bankQuestionList">
                        <div class="bank-loading">加载中...</div>
                    </div>
                    <div class="bank-pagination" id="bankPagination">
                    </div>
                </div>
            </div>
            <div class="bank-modal-footer">
                <button type="button" class="bank-btn bank-btn-secondary" onclick="closeBankModal()">取消</button>
                <button type="button" class="bank-btn bank-btn-primary" onclick="importSelectedQuestions()">导入选中题目</button>
            </div>
        </div>
    </div>
    
    <!-- HTML 模板弹窗（整卷默认 / 单题覆盖） -->
    <div class="tpl-modal" id="tplModal" onclick="closeTplModalOnBackdrop(event)">
        <div class="tpl-modal-content">
            <div class="tpl-modal-header">
                <h3 id="tplModalTitle">HTML 模板</h3>
                <button type="button" class="tpl-modal-close" onclick="closeTplModal()">&times;</button>
            </div>
            <div class="tpl-modal-body">
                <p class="tpl-modal-tip">
                    上传一个 <b>.html</b> 文件作为题目呈现外壳。用 <code>{{question}}</code> 标记“题干 + 作答区”插入的位置（不写则自动追加到末尾）；
                    还可用 <code>{{number}}</code>、<code>{{title}}</code>、<code>{{score}}</code>、<code>{{type}}</code>。
                    模板中的 &lt;style&gt;、&lt;script&gt; 会一并生效；脚本会在每道题上各执行一次，请按各自题目的 DOM 定位。
                    模板只改变呈现方式，作答控件仍由系统渲染，判分与提交不受影响。
                    套用或上传后，请点击下方「保存试卷」写入服务器，否则刷新后模板会丢失。
                </p>
                <div class="tpl-samples">
                    <div class="tpl-samples-title">模板样例（可「套用」直接生效，或「下载」后模仿修改）</div>
                    <div class="tpl-sample-list" id="tplSampleList"></div>
                </div>
                <div class="tpl-modal-status" id="tplModalStatus">未设置模板</div>
                <div class="tpl-live-bar">
                    <button type="button" class="bank-btn bank-btn-secondary" id="tplLiveBtn" onclick="toggleTplLivePreview()">预览效果</button>
                    <span class="tpl-live-hint">用一道示例题目实时渲染，查看模板在答题页的实际效果</span>
                </div>
                <pre class="tpl-modal-preview" id="tplModalPreview"></pre>
                <div class="tpl-live" id="tplModalLive" style="display: none;"></div>
            </div>
            <div class="tpl-modal-footer">
                <button type="button" class="bank-btn bank-btn-secondary" onclick="closeTplModal()">关闭</button>
                <button type="button" class="bank-btn bank-btn-secondary" id="tplClearBtn" onclick="clearCurrentTemplate()">清除模板</button>
                <button type="button" class="bank-btn bank-btn-secondary" onclick="triggerTplUpload()">上传 .html 文件</button>
                <button type="button" class="bank-btn bank-btn-primary" onclick="saveFromTplModal()">保存试卷</button>
            </div>
        </div>
    </div>
    <input type="file" id="tplFileInput" accept=".html,.htm,.txt" style="display: none;">

    <!-- 整卷模板样例：仅作参考与下载，不会自动生效 -->
    <template id="tplSamplesExam">
        <div data-name="简约学习卡" data-file="整卷-简约学习卡.html" data-desc="白底卡片 + 圆形题号，适合常规测验（纯样式）">
            <style>
                .tpl-card { margin-bottom: 22px; padding: 22px 24px; border-radius: 18px; background: #ffffff; border: 1px solid #e8ecf5; box-shadow: 0 10px 30px rgba(76, 95, 160, 0.08); }
                .tpl-card .tpl-card-head { display: flex; align-items: center; gap: 10px; margin-bottom: 14px; font-weight: 600; color: #1e293b; }
                .tpl-card .tpl-card-no { display: inline-flex; align-items: center; justify-content: center; width: 30px; height: 30px; border-radius: 50%; background: #eef2ff; color: #4338ca; font-weight: 700; }
                .tpl-card .tpl-card-body { padding-left: 40px; }
            </style>
            <div class="tpl-card">
                <div class="tpl-card-head"><span class="tpl-card-no">{{number}}</span><span>{{type}}</span></div>
                <div class="tpl-card-body">{{question}}</div>
            </div>
        </div>
        <div data-name="情境闯关" data-file="整卷-情境闯关.html" data-desc="任务条 + 作答后弹出鼓励语，含交互脚本">
            <style>
                .tpl-quest { margin-bottom: 22px; padding: 20px 22px; border-radius: 18px; background: linear-gradient(180deg, #f0fdf4 0%, #ecfdf5 100%); border: 1px solid #bbf7d0; }
                .tpl-quest .tpl-quest-label { display: inline-block; margin-bottom: 12px; padding: 4px 12px; border-radius: 999px; background: #16a34a; color: #ffffff; font-size: 13px; font-weight: 700; }
                .tpl-quest .tpl-quest-cheer { margin-top: 12px; padding: 10px 14px; border-radius: 10px; background: #dcfce7; color: #166534; font-weight: 600; }
            </style>
            <div class="tpl-quest">
                <span class="tpl-quest-label">任务 {{number}} · {{type}}</span>
                {{question}}
                <div class="tpl-quest-cheer" style="display: none;">🎉 回答已记录，继续保持！</div>
            </div>
            <script>
                (function () {
                    document.querySelectorAll('.tpl-quest').forEach(function (box) {
                        if (box.dataset.tplReady) { return; }
                        box.dataset.tplReady = '1';
                        box.addEventListener('change', function () {
                            var cheer = box.querySelector('.tpl-quest-cheer');
                            if (cheer) { cheer.style.display = 'block'; }
                        });
                    });
                })();
            </script>
        </div>
        <div data-name="活力渐变" data-file="整卷-活力渐变.html" data-desc="彩色渐变背景 + 入场动画，课堂气氛更活跃">
            <style>
                .tpl-vivid { position: relative; margin-bottom: 22px; padding: 24px; border-radius: 20px; background: linear-gradient(135deg, #c7d2fe 0%, #fbcfe8 100%); overflow: hidden; }
                .tpl-vivid::before { content: ''; position: absolute; inset: 0; background: rgba(255, 255, 255, 0.72); }
                .tpl-vivid > * { position: relative; }
                .tpl-vivid .tpl-vivid-title { margin-bottom: 12px; font-weight: 800; color: #5b21b6; animation: tpl-pop 0.5s ease; }
                @keyframes tpl-pop { from { opacity: 0; transform: translateY(8px); } to { opacity: 1; transform: none; } }
            </style>
            <div class="tpl-vivid">
                <div class="tpl-vivid-title">✨ 第 {{number}} 题 · {{type}}</div>
                {{question}}
            </div>
        </div>
    </template>

    <!-- 单题模板样例：仅作参考与下载，不会自动生效 -->
    <template id="tplSamplesQuestion">
        <div data-name="趣味答题卡" data-file="单题-趣味答题卡.html" data-desc="虚线边框卡片 + 顶部提示语与分值（纯样式）">
            <style>
                .tpl-fun { margin-bottom: 18px; padding: 18px 20px; border: 2px dashed #a5b4fc; border-radius: 16px; background: linear-gradient(180deg, #f8faff 0%, #eef2ff 100%); }
                .tpl-fun .tpl-fun-head { display: flex; align-items: center; gap: 8px; margin-bottom: 8px; font-weight: 700; color: #4338ca; }
                .tpl-fun .tpl-fun-tip { margin-bottom: 12px; font-size: 13px; color: #64748b; }
            </style>
            <div class="tpl-fun">
                <div class="tpl-fun-head">🎯 第 {{number}} 题 · {{type}}<span style="margin-left: auto; color: #f59e0b;">{{score}} 分</span></div>
                <div class="tpl-fun-tip">先读题干，再逐项比较，选出最合适的答案。</div>
                {{question}}
            </div>
        </div>
        <div data-name="互动提示" data-file="单题-互动提示.html" data-desc="点击按钮展开作答提示，含交互脚本">
            <style>
                .tpl-hint { margin-bottom: 18px; padding: 16px 18px; border-radius: 14px; background: #fffbeb; border: 1px solid #fde68a; }
                .tpl-hint .tpl-hint-btn { margin-bottom: 10px; padding: 6px 14px; border: none; border-radius: 999px; background: #f59e0b; color: #ffffff; font-weight: 600; cursor: pointer; }
                .tpl-hint .tpl-hint-body { margin-bottom: 12px; padding: 10px 12px; border-radius: 10px; background: #fef3c7; color: #92400e; font-size: 14px; }
            </style>
            <div class="tpl-hint">
                <button type="button" class="tpl-hint-btn">💡 查看提示</button>
                <div class="tpl-hint-body" style="display: none;">先圈出题目里的关键词，再排除明显错误的选项。</div>
                {{question}}
            </div>
            <script>
                (function () {
                    document.querySelectorAll('.tpl-hint').forEach(function (card) {
                        if (card.dataset.tplReady) { return; }
                        card.dataset.tplReady = '1';
                        var btn = card.querySelector('.tpl-hint-btn');
                        var body = card.querySelector('.tpl-hint-body');
                        if (!btn || !body) { return; }
                        btn.addEventListener('click', function () {
                            var open = body.style.display !== 'none';
                            body.style.display = open ? 'none' : 'block';
                            btn.textContent = open ? '💡 查看提示' : '收起提示';
                        });
                    });
                })();
            </script>
        </div>
        <div data-name="情境气泡" data-file="单题-情境气泡.html" data-desc="把题目放进情境对话气泡，适合生活化情境题">
            <style>
                .tpl-story { margin-bottom: 18px; padding: 18px 20px; border-radius: 16px; background: #eff6ff; border: 1px solid #bfdbfe; }
                .tpl-story .tpl-story-bubble { margin-bottom: 14px; padding: 12px 16px; border-radius: 12px; background: #ffffff; color: #1e3a8a; box-shadow: 0 6px 18px rgba(30, 58, 138, 0.08); }
            </style>
            <div class="tpl-story">
                <div class="tpl-story-bubble">🧑🔬 小提示：本小题来自生活情境，请结合所学知识思考。</div>
                {{question}}
            </div>
        </div>
    </template>

    <input id="HiddenCid" type="hidden" value="<%=Cid %>" />
    <input id="HiddenEid" type="hidden" value="<%=Eid %>" />
    <input id="HiddenExamjson" type="hidden" value="<%=Examjson %>" />
    <input id="HiddenEorder" type="hidden" value="" />
    <script type="text/javascript">
        var EorderSettingRaw = <%= string.IsNullOrEmpty(EorderValue) ? "null" : EorderValue %>;
    </script>
    
    <link href="questionbank.css" rel="stylesheet">
    <script src="exam.js?v=20261001e"></script> 

</asp:Content>
