<%@ Page Language="C#" AutoEventWireup="true" CodeFile="questionadd.aspx.cs" Inherits="exam_question_questionadd" MasterPageFile="~/teacher/Teach.master" %><asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="/webform/jquery-3.6.0.min.js" type="text/javascript"></script>
    <script src="/webform/bootstrap.bundle.min.js" type="text/javascript"></script>
    <link href="/webform/summernote-bs5.min.css" rel="stylesheet" />
    <link href="/webform/paper.css" rel="stylesheet" />
    <script src="/webform/summernote-bs5.min.js"></script>
    <script src="/webform/summernote-zh-CN.min.js"></script>
</asp:Content><asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <style>
        .question-form-page { min-height: calc(100vh - 8rem); padding: 1.5rem; background: #f8fafc; }
        .question-form-shell { max-width: 1100px; margin: 0 auto; display: flex; flex-direction: column; gap: 1.25rem; }
        .form-hero, .form-card { border: 1px solid rgba(148, 163, 184, 0.18); border-radius: 1.25rem; background: #ffffff; box-shadow: 0 12px 32px -28px rgba(15, 23, 42, 0.28); }
        .form-hero { display: flex; justify-content: space-between; align-items: flex-start; gap: 1rem; padding: 1.5rem; background: linear-gradient(135deg, #ffffff 0%, #f8fafc 100%); }
        .form-title { margin: 0; color: #0f172a; font-size: 1.625rem; font-weight: 700; }
        .form-subtitle { margin: 0.75rem 0 0; color: #475569; font-size: 0.95rem; line-height: 1.7; }
        .hero-actions { display: flex; flex-wrap: wrap; gap: 0.75rem; }
        .page-btn, .form-actions input, .hero-actions a { display: inline-flex; align-items: center; justify-content: center; min-height: 2.75rem; padding: 0 1rem; border: 1px solid transparent; border-radius: 0.9rem; font-size: 0.875rem; font-weight: 600; text-decoration: none; cursor: pointer; transition: all 0.2s ease; }
        .page-btn-primary, .form-actions input[id$='btnSave'] { background: #2563eb; color: #ffffff; box-shadow: 0 10px 20px -14px rgba(37, 99, 235, 0.85); }
        .page-btn-success, .form-actions input[id$='btnSaveAdd'] { background: #16a34a; color: #ffffff; box-shadow: 0 10px 20px -14px rgba(22, 163, 74, 0.9); }
        .page-btn-secondary, .form-actions input[id$='btnCancel'], .hero-actions a { background: #ffffff; color: #475569; border-color: #cbd5e1; }
        .form-card { padding: 1.5rem; }
        .section-title { margin: 0 0 1rem; color: #0f172a; font-size: 1rem; font-weight: 700; }
        .form-group { margin-bottom: 1rem; }
        .form-group label { display: block; margin-bottom: 0.45rem; font-weight: 600; color: #334155; }
        .form-group label span.required { color: #dc2626; }
        .form-row { display: flex; gap: 1rem; }
        .form-row .form-group { flex: 1; }
        .form-control { width: 100%; min-height: 2.75rem; padding: 0.7rem 0.9rem; border: 1px solid #cbd5e1; border-radius: 0.9rem; box-sizing: border-box; background: #f8fafc; color: #0f172a; }
        .form-control:focus { outline: none; border-color: #93c5fd; background: #ffffff; box-shadow: 0 0 0 4px rgba(191, 219, 254, 0.6); }
        textarea.form-control { min-height: 7rem; resize: vertical; }
        .help-text { font-size: 0.78rem; color: #94a3b8; margin-top: 0.45rem; line-height: 1.6; }
        .options-container { border: 1px solid #e2e8f0; border-radius: 1rem; padding: 1rem; background: #f8fafc; margin-top: 0.75rem; }
        .option-item-wrapper { display: flex; align-items: center; gap: 0.5rem; margin-bottom: 0.75rem; padding: 0.5rem; background: #fff; border-radius: 0.5rem; border: 1px solid #e2e8f0; }
        .option-item-wrapper:hover { border-color: #3b82f6; }
        .option-item-wrapper .option-label { width: 2rem; font-weight: 700; color: #475569; flex-shrink: 0; }
        .option-item-wrapper .option-input { flex: 1; min-height: 2.25rem; padding: 0.5rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 0.5rem; background: #fff; }
        .option-item-wrapper .option-input:focus { outline: none; border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1); }
        .option-image-preview { max-width: 60px; max-height: 45px; border-radius: 4px; object-fit: cover; border: 1px solid #e2e8f0; margin-left: 0.5rem; }
        .option-image-btn { background: #f1f5f9; border: 1px solid #cbd5e1; color: #3b82f6; padding: 0.35rem 0.5rem; border-radius: 0.375rem; cursor: pointer; font-size: 0.85rem; transition: all 0.2s; }
        .option-image-btn:hover { background: #3b82f6; color: #fff; border-color: #3b82f6; }
        .option-image-btn.delete-btn { color: #dc2626; }
        .option-image-btn.delete-btn:hover { background: #dc2626; color: #fff; border-color: #dc2626; }
        .option-controls { display: flex; align-items: center; gap: 0.25rem; flex-shrink: 0; }
        .inline-choice { display: inline-flex; align-items: center; gap: 1rem; flex-wrap: wrap; }
        .inline-choice label { display: inline-flex; align-items: center; gap: 0.35rem; margin: 0; padding: 0.6rem 0.85rem; border: 1px solid #dbeafe; border-radius: 999px; background: #eff6ff; color: #1d4ed8; font-weight: 500; }
        /* 判断题：复用 exam.aspx 的卡片样式，隐藏原生 radio 由 .tf-radio 呈现 */
        .form-group .true-false-options .tf-option { position: relative; display: flex; align-items: center; gap: 12px; margin: 0; }
        .true-false-options .tf-native-radio { position: absolute; opacity: 0; width: 1px; height: 1px; margin: 0; pointer-events: none; }
        .true-false-options .tf-radio { flex-shrink: 0; }
        .true-false-options .tf-label { color: #0f172a; }
        .btn-sm { min-height: 2.25rem; padding: 0 0.85rem; }
        .btn-default { background: #ffffff; color: #475569; border: 1px solid #cbd5e1; }
        .form-actions { display: flex; justify-content: center; flex-wrap: wrap; gap: 0.75rem; margin-top: 0.5rem; }
        
        .note-link-popover,
        .note-image-popover,
        .note-video-popover,
        .note-help-popover {
            display: none !important;
        }
        .note-modal {
            display: none !important;
        }
        .modal-backdrop {
            display: none !important;
        }
        
        .note-editor {
            width: 100% !important;
            box-sizing: border-box !important;
            border: 1px solid #e2e8f0 !important;
            border-radius: 0.5rem !important;
            overflow: hidden !important;
        }
        .note-editable {
            min-height: 80px !important;
            padding: 0.75rem !important;
        }
        .note-toolbar {
            position: relative !important;
            white-space: nowrap !important;
            overflow-x: auto !important;
            overflow-y: hidden !important;
            flex-wrap: nowrap !important;
            background: rgba(255, 255, 255, 0.95) !important;
            backdrop-filter: blur(4px) !important;
            border-bottom: 1px solid #e2e8f0 !important;
            transition: opacity 0.2s ease, transform 0.2s ease !important;
            opacity: 0 !important;
            transform: translateY(-10px) !important;
        }
        .note-editor:hover .note-toolbar,
        .note-editor:focus-within .note-toolbar {
            opacity: 1 !important;
            transform: translateY(0) !important;
        }
        .note-toolbar .note-btn-group {
            display: inline-block !important;
            float: none !important;
            margin-right: 2px !important;
        }
        .note-toolbar .note-btn {
            padding: 4px 8px !important;
            font-size: 12px !important;
            line-height: 1.3 !important;
            background: transparent !important;
            border: none !important;
            color: #475569 !important;
            border-radius: 4px !important;
            transition: background 0.15s ease !important;
        }
        .note-toolbar .note-btn:hover {
            background: rgba(59, 130, 246, 0.1) !important;
            color: #2563eb !important;
        }
        .note-toolbar .note-btn.active {
            background: rgba(59, 130, 246, 0.15) !important;
            color: #2563eb !important;
        }
        .note-btn-group {
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
        }
        
        @media (max-width: 900px) { .question-form-page { padding: 1rem; } .form-hero, .form-row { flex-direction: column; } }

        /* ===== 拖拽题编辑区 ===== */
        .qad-bar { display: flex; flex-wrap: wrap; align-items: center; gap: 0.5rem; margin-bottom: 0.75rem; }
        .qad-title { font-weight: 700; color: #334155; margin-right: 0.25rem; }
        .qad-hint { font-size: 0.8rem; color: #94a3b8; }
        .qad-btn { padding: 0.4rem 0.7rem; border: 1px solid #cbd5e1; border-radius: 0.6rem; background: #f1f5f9; color: #334155; font-size: 0.85rem; cursor: pointer; }
        .qad-btn:hover { background: #e2e8f0; }
        .qad-btn-primary { background: #2563eb; border-color: #2563eb; color: #fff; }
        .qad-btn-primary:hover { background: #1d4ed8; }
        .qad-random { font-size: 0.85rem; color: #475569; margin-left: auto; display: inline-flex; align-items: center; gap: 0.35rem; }
        .qad-canvas-wrap { position: relative; width: 100%; border: 1px dashed #cbd5e1; border-radius: 0.9rem; background: #f8fafc; padding: 0.5rem; overflow: auto; }
        /* 画布宽度由 JS 按「原图宽 × 缩放比例」显式设置，居中；放大超出容器时由外层滚动 */
        /* 不设 min-height：画布高即背景图高，热区百分比坐标才与作答端一致 */
        .qad-canvas { position: relative; display: block; width: 100%; margin: 0 auto; background: #fff; border-radius: 0.6rem; user-select: none; }
        .qad-canvas img.qad-img { display: block; width: 100%; user-select: none; -webkit-user-drag: none; }
        /* 图片大小缩放工具条（与 exam.aspx 一致） */
        .qad-zoom-bar { display: flex; align-items: center; gap: 0.4rem; flex-wrap: wrap; margin-bottom: 0.6rem; font-size: 0.76rem; color: #475569; }
        .qad-zoom-btn { padding: 0.18rem 0.5rem; font-family: inherit; font-size: 0.76rem; border: 1px solid #cbd5e1; border-radius: 6px; background: #fff; color: #334155; cursor: pointer; }
        .qad-zoom-btn:hover { border-color: #6366f1; background: #eef2ff; color: #4338ca; }
        .qad-zoom-val { min-width: 46px; text-align: center; font-variant-numeric: tabular-nums; }
        .qad-zoom-hint { color: #94a3b8; }
        /* 素材缩略图悬停放大预览（浮层挂在 body 上，避免被题目卡片裁剪） */
        .qad-zoom-layer { display: none; position: fixed; z-index: 1200; max-width: min(340px, 90vw); padding: 6px; border-radius: 10px; background: #fff; border: 1px solid #cbd5e1; box-shadow: 0 14px 34px rgba(15, 23, 42, 0.25); pointer-events: none; }
        .qad-zoom-layer.show { display: block; }
        .qad-zoom-layer img { display: block; width: auto; height: auto; max-width: 320px; max-height: 260px; object-fit: contain; border-radius: 6px; background: #f8fafc; }
        .qad-zoom-layer .qad-zoom-text { display: block; max-width: 300px; padding: 4px 6px; font-size: 0.88rem; line-height: 1.5; color: #1e293b; word-break: break-all; }
        /* 打乱顺序预览 */
        .qad-shuffle { display: none; margin-bottom: 0.55rem; padding: 0.55rem 0.65rem; border-radius: 10px; background: #eef2ff; border: 1px dashed #c7d2fe; }
        .qad-shuffle-head { margin-bottom: 0.45rem; font-size: 0.74rem; font-weight: 600; color: #4338ca; }
        .qad-shuffle-strip { display: flex; flex-wrap: wrap; gap: 0.5rem; }
        .qad-empty { padding: 3rem 1rem; text-align: center; color: #94a3b8; font-size: 0.9rem; }
        .qad-hot { position: absolute; border: 2px dashed #6366f1; background: rgba(99, 102, 241, 0.14); border-radius: 0.4rem; box-sizing: border-box; cursor: move; }
        .qad-hot.active { border-color: #4338ca; background: rgba(99, 102, 241, 0.26); }
        .qad-hot-num { position: absolute; left: 0; top: 0; min-width: 1.1rem; height: 1.1rem; line-height: 1.1rem; text-align: center; font-size: 0.7rem; color: #fff; background: #6366f1; border-bottom-right-radius: 0.35rem; }
        .qad-hot-ans { position: absolute; left: 0; bottom: 0; max-width: 100%; padding: 0 0.2rem; font-size: 0.68rem; color: #312e81; background: rgba(255, 255, 255, 0.85); overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
        .qad-hot-del { position: absolute; right: 0; top: 0; width: 1.1rem; height: 1.1rem; line-height: 1rem; border: none; background: rgba(220, 38, 38, 0.9); color: #fff; font-size: 0.8rem; cursor: pointer; border-bottom-left-radius: 0.35rem; padding: 0; }
        .qad-hot-handle { position: absolute; right: 0; bottom: 0; width: 0.75rem; height: 0.75rem; background: #6366f1; border-radius: 0.15rem 0 0 0; cursor: nwse-resize; }
        .qad-section { margin-top: 1rem; border: 1px solid #e2e8f0; border-radius: 0.9rem; padding: 0.85rem; background: #f8fafc; }
        .qad-pool { display: flex; flex-wrap: wrap; gap: 0.6rem; }
        .qad-pool-empty, .qad-rows-empty { color: #94a3b8; font-size: 0.85rem; }
        .qad-item { position: relative; width: 92px; padding: 0.35rem; border: 1px solid #e2e8f0; border-radius: 0.6rem; background: #fff; text-align: center; }
        .qad-item img { max-width: 100%; max-height: 60px; object-fit: contain; display: block; margin: 0 auto; }
        .qad-item-text { font-size: 0.8rem; color: #334155; word-break: break-all; max-height: 60px; overflow: hidden; }
        .qad-item-no { position: absolute; left: 0.25rem; top: 0.25rem; min-width: 1.1rem; height: 1.1rem; line-height: 1.1rem; text-align: center; font-size: 0.7rem; color: #fff; background: #0ea5e9; border-radius: 0.55rem; }
        .qad-item-del { position: absolute; right: 0.2rem; top: 0.2rem; width: 1.05rem; height: 1.05rem; line-height: 0.9rem; padding: 0; border: none; border-radius: 0.5rem; background: rgba(220, 38, 38, 0.9); color: #fff; cursor: pointer; font-size: 0.75rem; }
        .qad-rows { display: flex; flex-direction: column; gap: 0.5rem; }
        .qad-row { display: flex; align-items: center; gap: 0.5rem; padding: 0.45rem 0.55rem; border: 1px solid #e2e8f0; border-radius: 0.6rem; background: #fff; flex-wrap: wrap; }
        .qad-row-no { width: 1.6rem; font-weight: 700; color: #475569; }
        .qad-thumb { width: 46px; height: 34px; display: inline-flex; align-items: center; justify-content: center; border: 1px dashed #cbd5e1; border-radius: 0.4rem; background: #f8fafc; cursor: pointer; overflow: hidden; padding: 0; }
        .qad-thumb img { max-width: 100%; max-height: 100%; object-fit: contain; }
        .qad-thumb-text { font-size: 0.7rem; color: #334155; padding: 0 0.2rem; overflow: hidden; }
        .qad-thumb-empty { color: #94a3b8; font-size: 0.72rem; }
        .qad-row select { min-height: 2rem; padding: 0.25rem 0.5rem; border: 1px solid #cbd5e1; border-radius: 0.5rem; background: #fff; max-width: 220px; }
        .qad-score { width: 4rem; min-height: 2rem; padding: 0.25rem 0.4rem; border: 1px solid #cbd5e1; border-radius: 0.5rem; }
        .qad-row-del { margin-left: auto; border: none; background: transparent; color: #dc2626; font-size: 1rem; cursor: pointer; }
        .qad-picker { width: 100%; display: flex; flex-wrap: wrap; gap: 0.4rem; padding-top: 0.4rem; border-top: 1px dashed #e2e8f0; }
        .qad-picker-opt { position: relative; width: 82px; padding: 0.3rem; border: 1px solid #e2e8f0; border-radius: 0.5rem; background: #f8fafc; cursor: pointer; text-align: center; }
        .qad-picker-opt:hover { border-color: #6366f1; }
        .qad-picker-opt img { max-width: 100%; max-height: 50px; object-fit: contain; display: block; margin: 0 auto; }
    </style>

    <div class="question-form-page">
        <div class="question-form-shell">
        <section class="form-hero">
            <div>
                <h2 class="form-title"><asp:Literal ID="ltlTitle" runat="server">添加题目</asp:Literal></h2>
                <p class="form-subtitle">在当前题库中维护单选、多选、填空、简答和扩展题型，统一使用检测模块的新表单风格。</p>
            </div>
            <div class="hero-actions">
                <a href="questionlist.aspx?bankId=<%= BankId %>" class="page-btn page-btn-secondary">返回题目列表</a>
            </div>
        </section>

        <asp:HiddenField ID="hfQuestionId" runat="server" />
        <asp:HiddenField ID="hfBankId" runat="server" />

        <section class="form-card">
        <h3 class="section-title">基础信息</h3>
        <div class="form-row">
            <div class="form-group">
                <label><span class="required">*</span> 题型</label>
                <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                    <asp:ListItem Value="1">单选题</asp:ListItem>
                    <asp:ListItem Value="2">多选题</asp:ListItem>
                    <asp:ListItem Value="3">判断题</asp:ListItem>
                    <asp:ListItem Value="4">填空题</asp:ListItem>
                    <asp:ListItem Value="5">简答题</asp:ListItem>
                    <asp:ListItem Value="6">连线题</asp:ListItem>
                    <asp:ListItem Value="7">分类题</asp:ListItem>
                    <asp:ListItem Value="9">多项填空</asp:ListItem>
                    <asp:ListItem Value="10">下拉选择</asp:ListItem>
                    <asp:ListItem Value="11">打分题</asp:ListItem>
                    <asp:ListItem Value="12">矩阵单选</asp:ListItem>
                    <asp:ListItem Value="14">NPS评分</asp:ListItem>
                    <asp:ListItem Value="15">拖拽题</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>难度</label>
                <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="form-control">
                    <asp:ListItem Value="1">简单</asp:ListItem>
                    <asp:ListItem Value="2">中等</asp:ListItem>
                    <asp:ListItem Value="3">困难</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>默认分值</label>
                <asp:TextBox ID="txtScore" runat="server" CssClass="form-control" Text="1"></asp:TextBox>
            </div>
        </div>

        <div class="form-group">
            <label><span class="required">*</span> 题目内容</label>
            <div id="summernote-content-question"></div>
            <asp:HiddenField ID="hfContent" runat="server" />
        </div>
        </section>

        <!-- 选项区域 -->
        <section class="form-card">
        <h3 class="section-title">答案设置</h3>
        <asp:Panel ID="pnlOptions" runat="server" CssClass="form-group">
            <label><span class="required">*</span> 选项设置</label>
            <p class="help-text">勾选正确答案</p>
            <div class="question-options-container">
                <div class="options-list">
                    <asp:PlaceHolder ID="phOptions" runat="server"></asp:PlaceHolder>
                </div>
                <asp:Button ID="btnAddOption" runat="server" Text="+ 添加选项" CssClass="add-option-btn-new" OnClick="btnAddOption_Click" />
            </div>
        </asp:Panel>

        <!-- 判断题区域（样式与 webform/exam.aspx 一致） -->
        <asp:Panel ID="pnlJudge" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 正确答案</label>
            <div class="true-false-options" id="questionaddTrueFalse">
                <label class="tf-option">
                    <asp:RadioButton ID="rbTrue" runat="server" GroupName="judge" CssClass="tf-native-radio" />
                    <span class="tf-radio"></span>
                    <span class="tf-label">正确</span>
                </label>
                <label class="tf-option">
                    <asp:RadioButton ID="rbFalse" runat="server" GroupName="judge" CssClass="tf-native-radio" />
                    <span class="tf-radio"></span>
                    <span class="tf-label">错误</span>
                </label>
            </div>
        </asp:Panel>

        <!-- 填空题区域（样式与 webform/exam.aspx 一致） -->
        <asp:Panel ID="pnlFillBlank" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 填空答案</label>
            <p class="help-text">
                不同空用 <code>|</code> 分隔，同一空的多个答案用 <code>##</code> 分隔；每空最多 10 个答案，同一空内答案不能重复（忽略大小写和首尾空格），不同空的标准答案可以相同。<br>
                例如：<code>3##三##Three|5</code>
            </p>
            <div id="questionaddFillBlank" class="fill-blank-settings"></div>
            <asp:TextBox ID="txtFillAnswer" runat="server" CssClass="form-control" Style="display:none;"></asp:TextBox>
        </asp:Panel>

        <!-- 简答题区域（样式与 webform/exam.aspx 一致） -->
        <asp:Panel ID="pnlTextAnswer" runat="server" CssClass="form-group" Visible="false">
            <div class="short-answer-settings">
                <div class="form-group">
                    <div class="form-label">参考答案</div>
                    <asp:TextBox ID="txtRefAnswer" runat="server" CssClass="short-answer-input" TextMode="MultiLine" Rows="4" placeholder="请输入参考答案..."></asp:TextBox>
                </div>
            </div>
        </asp:Panel>

        <!-- 多项填空区域 -->
        <asp:Panel ID="pnlMultipleBlank" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 填空设置</label>
            <p class="help-text">每行一个填空，格式：答案（必填）|提示文本</p>
            <asp:TextBox ID="txtMultipleBlank" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="答案1|提示文本1&#10;答案2|提示文本2"></asp:TextBox>
        </asp:Panel>

        <!-- 打分题区域 -->
        <asp:Panel ID="pnlScore" runat="server" CssClass="form-group" Visible="false">
            <label>打分设置</label>
            <div class="form-row">
                <div class="form-group">
                    <label>最小值</label>
                    <asp:TextBox ID="txtScoreMin" runat="server" CssClass="form-control" Text="1"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>最大值</label>
                    <asp:TextBox ID="txtScoreMax" runat="server" CssClass="form-control" Text="5"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>默认值</label>
                    <asp:TextBox ID="txtScoreDefault" runat="server" CssClass="form-control" Text="3"></asp:TextBox>
                </div>
            </div>
        </asp:Panel>

        <!-- NPS评分区域 -->
        <asp:Panel ID="pnlNps" runat="server" CssClass="form-group" Visible="false">
            <label>NPS评分设置</label>
            <div class="form-row">
                <div class="form-group">
                    <label>低分文案</label>
                    <asp:TextBox ID="txtNpsLow" runat="server" CssClass="form-control" Text="不满意"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>高分文案</label>
                    <asp:TextBox ID="txtNpsHigh" runat="server" CssClass="form-control" Text="非常满意"></asp:TextBox>
                </div>
            </div>
        </asp:Panel>

        <!-- 矩阵题区域 -->
        <asp:Panel ID="pnlMatrix" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 矩阵设置</label>
            <div class="form-row">
                <div class="form-group">
                    <label>行标题（逗号分隔）</label>
                    <asp:TextBox ID="txtMatrixRows" runat="server" CssClass="form-control" placeholder="项目1,项目2,项目3"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>列标题（逗号分隔）</label>
                    <asp:TextBox ID="txtMatrixCols" runat="server" CssClass="form-control" placeholder="选项A,选项B,选项C"></asp:TextBox>
                </div>
            </div>
            <div class="form-group" style="margin-top:10px;">
                <label>正确答案（JSON格式）</label>
                <p class="help-text">如：{"项目1":"选项A","项目2":"选项B"}</p>
                <asp:TextBox ID="txtMatrixAnswer" runat="server" CssClass="form-control" placeholder='{"行1":"列2","行2":"列1"}'></asp:TextBox>
            </div>
        </asp:Panel>

        <!-- 连线题区域（样式与 webform/exam.aspx 一致） -->
        <asp:Panel ID="pnlMatching" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 连线设置</label>
            <p class="help-text">左右两侧项目一一对应，可添加或删除项目。</p>
            <div id="questionaddMatching" class="matching-edit-container"></div>
            <asp:TextBox ID="txtMatching" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" Style="display:none;"></asp:TextBox>
        </asp:Panel>

        <!-- 分类题区域 -->
        <asp:Panel ID="pnlSorting" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 分类设置</label>
            <p class="help-text">格式：类别名:选项1,选项2,选项3（每行一个类别）</p>
            <asp:TextBox ID="txtSorting" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="编程语言:Python,Java,C++&#10;数据库:MySQL,MongoDB,Redis"></asp:TextBox>
        </asp:Panel>

        <!-- 拖拽题区域 -->
        <asp:Panel ID="pnlDrag" runat="server" CssClass="form-group" Visible="false">
            <label><span class="required">*</span> 拖拽设置</label>
            <p class="help-text">上传背景图后，在图上按住鼠标拖拽即可绘制热区；再添加可拖拽素材（图片 / 文字），并为每个热区指定正确答案。</p>

            <div id="qadEditor">
            <div class="qad-bar">
                <button type="button" class="qad-btn qad-btn-primary" id="qadTargetBtn" onclick="qadPickTarget()">上传背景图</button>
                <button type="button" class="qad-btn" onclick="qadRemoveTarget()">删除背景图</button>
                <span class="qad-hint" id="qadTargetName">未上传。上传后可在图上按住鼠标拖拽绘制热区</span>
            </div>

            <!-- 图片大小缩放工具条：未上传背景图时不显示，与试卷编辑器（exam.aspx）一致 -->
            <div class="qad-zoom-bar" id="qadZoomBar" style="display:none;">
                <span class="qad-zoom-hint">图片大小</span>
                <button type="button" class="qad-zoom-btn" title="缩小" onclick="qadStepZoom(-1)">−</button>
                <span class="qad-zoom-val" id="qadZoomVal">100%</span>
                <button type="button" class="qad-zoom-btn" title="放大" onclick="qadStepZoom(1)">＋</button>
                <button type="button" class="qad-zoom-btn" onclick="qadFitZoom()">适应宽度</button>
                <button type="button" class="qad-zoom-btn" onclick="qadResetZoom()">原图大小</button>
            </div>

            <div class="qad-canvas-wrap">
                <div class="qad-canvas" id="qadCanvas"></div>
            </div>

            <div class="qad-section">
                <div class="qad-bar">
                    <span class="qad-title">可拖拽素材</span>
                    <button type="button" class="qad-btn" onclick="qadPickItem()">添加图片素材</button>
                    <button type="button" class="qad-btn" onclick="qadAddText()">添加文字素材</button>
                    <label class="qad-random"><input type="checkbox" id="qadRandom" checked onchange="qadSetRandom(this.checked)" /> 答题时打乱顺序</label>
                    <button type="button" class="qad-btn" onclick="qadPreviewShuffle()">预览打乱效果</button>
                </div>
                <div class="qad-shuffle" id="qadShuffle"></div>
                <div id="qadItems" class="qad-pool"></div>
            </div>

            <div class="qad-section">
                <div class="qad-bar">
                    <span class="qad-title" id="qadHotTitle">热区设置（0 个）</span>
                    <button type="button" class="qad-btn" onclick="qadAddHotspot()">添加默认热区</button>
                </div>
                <div id="qadHotspots" class="qad-rows"></div>
            </div>
            </div>

            <asp:HiddenField ID="hfDragConfig" runat="server" />
        </asp:Panel>
        </section>

        <section class="form-card">
        <h3 class="section-title">补充信息</h3>
        <div class="form-group">
            <label>答案解析</label>
            <asp:TextBox ID="txtAnalysis" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="答案解析（可选）"></asp:TextBox>
        </div>

        <div class="form-row">
            <div class="form-group">
                <label>知识点</label>
                <asp:TextBox ID="txtKnowledge" runat="server" CssClass="form-control" placeholder="如：函数、循环"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>标签</label>
                <asp:TextBox ID="txtTags" runat="server" CssClass="form-control" placeholder="多个标签用逗号分隔"></asp:TextBox>
            </div>
        </div>

        <!-- 隐藏字段，用于存储JavaScript收集的正确答案和选项图片 -->
        <asp:HiddenField ID="hfCorrectAnswers" runat="server" />
        <asp:HiddenField ID="hfOptionImages" runat="server" />

        <div class="form-actions">
            <asp:Button ID="btnSave" runat="server" Text="保存" CssClass="page-btn page-btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnSaveAdd" runat="server" Text="保存并继续添加" CssClass="page-btn page-btn-success" OnClick="btnSaveAdd_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="取消" CssClass="page-btn page-btn-secondary" OnClick="btnCancel_Click" />
        </div>
        </section>

        <script type="text/javascript">
            var optionImages = {};

            function uploadImage(file, successCallback, errorCallback) {
                // 验证文件
                if (!file) {
                    if (errorCallback) errorCallback('请选择文件');
                    return;
                }
                
                // 检查文件大小 (5MB)
                if (file.size > 5 * 1024 * 1024) {
                    if (errorCallback) errorCallback('文件大小不能超过5MB');
                    return;
                }
                
                // 检查文件类型
                var allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/bmp'];
                if (allowedTypes.indexOf(file.type) === -1) {
                    if (errorCallback) errorCallback('只支持 JPG、PNG、GIF、BMP 格式的图片');
                    return;
                }
                
                var formData = new FormData();
                formData.append('file', file);
                
                var xhr = new XMLHttpRequest();
                xhr.open('POST', '/webform/upimg.ashx?action=image', true);
                
                xhr.onload = function() {
                    console.log('Upload response status:', xhr.status, 'response:', xhr.responseText);
                    if (xhr.status === 200) {
                        var response = xhr.responseText.trim();
                        if (response.indexOf('ERROR:') === 0) {
                            var errorMsg = response.replace('ERROR:', '');
                            console.error('Server error:', errorMsg);
                            if (errorCallback) {
                                errorCallback(errorMsg);
                            } else {
                                alert('图片上传失败：' + errorMsg);
                            }
                        } else {
                            var imageUrl = '/webform/uploads/' + response;
                            console.log('Image URL:', imageUrl);
                            if (successCallback) successCallback(imageUrl);
                        }
                    } else {
                        var errorMsg = '网络错误：HTTP ' + xhr.status;
                        console.error('HTTP error:', errorMsg);
                        if (errorCallback) {
                            errorCallback(errorMsg);
                        } else {
                            alert('图片上传失败 - ' + errorMsg);
                        }
                    }
                };
                
                xhr.onerror = function() {
                    console.error('Network error');
                    if (errorCallback) {
                        errorCallback('网络连接失败');
                    } else {
                        alert('图片上传失败 - 网络连接失败');
                    }
                };
                
                xhr.send(formData);
            }

            function handleOptionImageUpload(label) {
                var input = document.createElement('input');
                input.type = 'file';
                input.accept = 'image/*';
                input.onchange = function(e) {
                    var file = e.target.files[0];
                    if (file) {
                        console.log('Uploading image for option:', label, 'File:', file.name, file.type, file.size);
                        uploadImage(file, function(imageUrl) {
                            if (imageUrl) {
                                optionImages[label] = imageUrl;
                                updateOptionImagePreview(label, imageUrl);
                                console.log('Image uploaded successfully:', imageUrl);
                            }
                        }, function(error) {
                            console.error('Upload failed for option', label, ':', error);
                            alert('选项 ' + label + ' 图片上传失败：' + error);
                        });
                    }
                };
                input.click();
            }

            function updateOptionImagePreview(label, imageUrl) {
                var wrapper = document.querySelector('[data-label="' + label + '"]');
                if (wrapper) {
                    var preview = wrapper.querySelector('.option-image-preview');
                    var deleteBtn = wrapper.querySelector('.matching-image-btn.delete-btn');
                    var uploadBtn = wrapper.querySelector('.matching-image-btn:not(.delete-btn)');
                    
                    if (preview) {
                        preview.src = imageUrl;
                        preview.style.display = 'block';
                    }
                    if (deleteBtn) {
                        deleteBtn.style.display = 'inline-block';
                    }
                    if (uploadBtn) {
                        uploadBtn.textContent = '更换';
                    }
                }
            }

            function removeOptionImage(label) {
                delete optionImages[label];
                var wrapper = document.querySelector('[data-label="' + label + '"]');
                if (wrapper) {
                    var preview = wrapper.querySelector('.option-image-preview');
                    var deleteBtn = wrapper.querySelector('.matching-image-btn.delete-btn');
                    var uploadBtn = wrapper.querySelector('.matching-image-btn:not(.delete-btn)');
                    
                    if (preview) {
                        preview.src = '';
                        preview.style.display = 'none';
                    }
                    if (deleteBtn) {
                        deleteBtn.style.display = 'none';
                    }
                    if (uploadBtn) {
                        uploadBtn.textContent = '📷';
                    }
                }
            }

            // 单选/多选：同步选项卡片选中高亮样式（与 exam.aspx 一致）
            function syncOptionCardState(changed) {
                var cards = document.querySelectorAll('.option-item-new');
                cards.forEach(function(card) {
                    var input = card.querySelector('input[type="radio"], input.option-checkbox');
                    if (input) {
                        card.classList.toggle('correct-option', input.checked);
                    }
                });
            }

            // ================= 判断题：同步卡片选中状态（与 exam.aspx 一致） =================
            function syncTrueFalseState() {
                var root = document.getElementById('questionaddTrueFalse');
                if (!root) return;
                var options = root.querySelectorAll('.tf-option');
                options.forEach(function(label) {
                    var input = label.querySelector('input[type="radio"]');
                    var checked = !!(input && input.checked);
                    label.classList.toggle('selected', checked);
                    var dot = label.querySelector('.tf-radio');
                    if (dot) dot.classList.toggle('checked', checked);
                });
            }

            // ================= 填空题：答案卡片（与 exam.aspx 一致） =================
            var qaFillBlanks = [];
            function qaFillInput() {
                return document.getElementById('<%= txtFillAnswer.ClientID %>');
            }
            function qaFillParse(raw) {
                if (!raw || !raw.trim()) {
                    return [{ answers: [''] }, { answers: [''] }];
                }
                return raw.split('|').map(function(part) {
                    var list = part.split('##').map(function(s) { return s.trim(); });
                    if (list.length === 0) list = [''];
                    return { answers: list };
                });
            }
            function qaFillLoad() {
                var input = qaFillInput();
                qaFillBlanks = qaFillParse(input ? input.value : '');
                qaFillRender();
                qaFillSync();
            }
            function qaFillSync() {
                var input = qaFillInput();
                if (!input) return;
                input.value = qaFillBlanks.map(function(blank) {
                    return (blank.answers || ['']).join('##');
                }).join('|');
            }
            function qaFillRender() {
                var box = document.getElementById('questionaddFillBlank');
                if (!box) return;
                var html = '<div class="fill-blank-answers-grid">';
                qaFillBlanks.forEach(function(blank, bi) {
                    var answers = (blank.answers && blank.answers.length) ? blank.answers : [''];
                    html += '<div class="blank-answer-card">';
                    html += '<div class="blank-header">'
                        + '<span class="blank-number">' + (bi + 1) + '</span>'
                        + '<button type="button" class="blank-delete-btn" onclick="qaFillDeleteBlank(' + bi + ')" '
                        + (qaFillBlanks.length <= 1 ? 'disabled' : '') + ' title="删除该空白">✖</button>'
                        + '</div><div class="blank-answer-list">';
                    answers.forEach(function(ans, ai) {
                        html += '<div class="blank-answer-row">'
                            + '<input type="text" class="blank-answer-input" value="' + qadEsc(ans) + '" '
                            + 'oninput="qaFillUpdate(' + bi + ',' + ai + ',this.value)" '
                            + 'placeholder="' + (ai === 0 ? '标准答案' : '备选答案（任一答案均可得分）') + '">'
                            + '<button type="button" class="blank-answer-del-btn" onclick="qaFillDeleteAnswer(' + bi + ',' + ai + ')" '
                            + (answers.length <= 1 ? 'disabled' : '') + ' title="删除该答案">✕</button>'
                            + '</div>';
                    });
                    html += '</div>'
                        + '<button type="button" class="blank-add-answer-btn" onclick="qaFillAddAnswer(' + bi + ')" '
                        + (answers.length >= 10 ? 'disabled' : '') + '>＋ 添加答案（' + answers.length + '/10）</button>'
                        + '</div>';
                });
                html += '</div>'
                    + '<button type="button" class="refresh-blanks-btn" onclick="qaFillRefreshFromContent()">'
                    + '<svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor">'
                    + '<path d="M17.65 6.35C16.2 4.9 14.21 4 12 4c-4.42 0-7.99 3.58-7.99 8s3.57 8 7.99 8c3.73 0 6.84-2.55 7.73-6h-2.08c-.82 2.33-3.04 4-5.65 4-3.31 0-6-2.69-6-6s2.69-6 6-6c1.66 0 3.14.69 4.22 1.78L13 11h7V4l-2.35 2.35z"/>'
                    + '</svg>从题目内容刷新空白</button>'
                    + '<div class="fill-blank-tip">💡 在题目内容中使用编辑工具“插入填空符” 标记空白处；每个空可添加多个可接受答案（最多 10 个，同一空内答案不能重复，不同空的标准答案可以相同）。<br>'
                    + '文本/题库导入格式：不同空用 <code>|</code> 分隔，同一空的多个答案用 <code>##</code> 分隔，例如：<code>3##三##Three|5</code></div>';
                box.innerHTML = html;
            }
            function qaFillUpdate(bi, ai, value) {
                if (!qaFillBlanks[bi]) return;
                qaFillBlanks[bi].answers[ai] = value;
                qaFillSync();
            }
            function qaFillAddAnswer(bi) {
                if (!qaFillBlanks[bi]) return;
                if (qaFillBlanks[bi].answers.length >= 10) {
                    alert('每个空最多允许设置 10 个答案');
                    return;
                }
                qaFillBlanks[bi].answers.push('');
                qaFillSync();
                qaFillRender();
            }
            function qaFillDeleteAnswer(bi, ai) {
                if (!qaFillBlanks[bi]) return;
                if (qaFillBlanks[bi].answers.length <= 1) {
                    alert('每个空至少需要保留 1 个答案');
                    return;
                }
                qaFillBlanks[bi].answers.splice(ai, 1);
                qaFillSync();
                qaFillRender();
            }
            function qaFillDeleteBlank(bi) {
                if (qaFillBlanks.length <= 1) {
                    alert('至少需要保留 1 个空白');
                    return;
                }
                qaFillBlanks.splice(bi, 1);
                qaFillSync();
                qaFillRender();
            }
            function qaFillRefreshFromContent() {
                var content = '';
                try {
                    content = $('#summernote-content-question').summernote('code') || '';
                } catch (e) {
                    var hf = document.getElementById('<%= hfContent.ClientID %>');
                    content = hf ? hf.value : '';
                }
                var tmp = document.createElement('div');
                tmp.innerHTML = content;
                var text = tmp.textContent || tmp.innerText || '';
                var count = (text.match(/___/g) || []).length;
                if (count === 0) {
                    alert('题目内容中未找到填空符 ___，请先使用编辑工具“插入填空符”');
                    return;
                }
                while (qaFillBlanks.length < count) qaFillBlanks.push({ answers: [''] });
                if (qaFillBlanks.length > count) qaFillBlanks = qaFillBlanks.slice(0, count);
                qaFillSync();
                qaFillRender();
            }

            // ================= 连线题：左右两列编辑（与 exam.aspx 一致） =================
            var qaMatchingPairs = [];
            function qaMatchingInput() {
                return document.getElementById('<%= txtMatching.ClientID %>');
            }
            function qaMatchingLoad() {
                var input = qaMatchingInput();
                var raw = input ? input.value : '';
                qaMatchingPairs = [];
                if (raw && raw.trim()) {
                    raw.split(/\r?\n/).forEach(function(line) {
                        if (!line.trim()) return;
                        var idx = line.indexOf('=');
                        var left = idx >= 0 ? line.substring(0, idx).trim() : line.trim();
                        var right = idx >= 0 ? line.substring(idx + 1).trim() : '';
                        qaMatchingPairs.push({ left: left, right: right });
                    });
                }
                if (qaMatchingPairs.length === 0) {
                    qaMatchingPairs = [{ left: '', right: '' }, { left: '', right: '' }, { left: '', right: '' }];
                }
                qaMatchingRender();
                qaMatchingSync();
            }
            function qaMatchingSync() {
                var input = qaMatchingInput();
                if (!input) return;
                var lines = [];
                qaMatchingPairs.forEach(function(pair) {
                    if ((pair.left || '').trim() !== '' || (pair.right || '').trim() !== '') {
                        lines.push((pair.left || '').trim() + '=' + (pair.right || '').trim());
                    }
                });
                input.value = lines.join('\n');
            }
            function qaMatchingRender() {
                var box = document.getElementById('questionaddMatching');
                if (!box) return;
                var html = '<div class="matching-edit-column"><div class="matching-edit-title">左侧项目</div>';
                qaMatchingPairs.forEach(function(pair, i) {
                    html += '<div class="matching-item-input-container">'
                        + '<input type="text" class="matching-item-text-input" value="' + qadEsc(pair.left) + '" '
                        + 'oninput="qaMatchingUpdate(' + i + ',\'left\',this.value)" placeholder="项目名称">'
                        + '<div class="matching-item-controls">'
                        + '<button type="button" class="delete-matching-item-btn" onclick="qaMatchingDelete(' + i + ')" '
                        + (qaMatchingPairs.length <= 1 ? 'disabled' : '') + ' title="删除项目">✖</button>'
                        + '</div></div>';
                });
                html += '<button type="button" class="add-option-btn" onclick="qaMatchingAdd()"><span>+ 添加左侧项目</span></button></div>';
                html += '<div class="matching-edit-column"><div class="matching-edit-title">右侧项目</div>';
                qaMatchingPairs.forEach(function(pair, i) {
                    html += '<div class="matching-item-input-container">'
                        + '<input type="text" class="matching-item-text-input" value="' + qadEsc(pair.right) + '" '
                        + 'oninput="qaMatchingUpdate(' + i + ',\'right\',this.value)" placeholder="项目名称">'
                        + '<div class="matching-item-controls">'
                        + '<button type="button" class="delete-matching-item-btn" onclick="qaMatchingDelete(' + i + ')" '
                        + (qaMatchingPairs.length <= 1 ? 'disabled' : '') + ' title="删除项目">✖</button>'
                        + '</div></div>';
                });
                html += '<button type="button" class="add-option-btn" onclick="qaMatchingAdd()"><span>+ 添加右侧项目</span></button></div>';
                box.innerHTML = html;
            }
            function qaMatchingUpdate(index, side, value) {
                if (!qaMatchingPairs[index]) return;
                qaMatchingPairs[index][side] = value;
                qaMatchingSync();
            }
            function qaMatchingAdd() {
                qaMatchingPairs.push({ left: '', right: '' });
                qaMatchingSync();
                qaMatchingRender();
            }
            function qaMatchingDelete(index) {
                if (qaMatchingPairs.length <= 1) {
                    alert('至少需要保留 1 组连线项目');
                    return;
                }
                qaMatchingPairs.splice(index, 1);
                qaMatchingSync();
                qaMatchingRender();
            }

            function collectCorrectAnswers() {
                var hfContent = document.getElementById('<%= hfContent.ClientID %>');
                if (hfContent) {
                    hfContent.value = $('#summernote-content-question').summernote('code');
                }

                var hfImages = document.getElementById('<%= hfOptionImages.ClientID %>');
                if (hfImages) {
                    hfImages.value = JSON.stringify(optionImages);
                }

                // 同步填空题卡片与连线题左右列到隐藏域
                qaFillSync();
                qaMatchingSync();

                var allRadios = document.querySelectorAll('input[type="radio"]');
                var allCheckboxes = document.querySelectorAll('input[type="checkbox"]');
                var correctAnswers = [];

                allRadios.forEach(function(rb) {
                    if (rb.checked) {
                        var match = rb.id.match(/rb_([A-H])$/);
                        if (match) {
                            correctAnswers.push(match[1]);
                        }
                    }
                });

                allCheckboxes.forEach(function(cb) {
                    if (cb.checked) {
                        var match = cb.id.match(/cb_([A-H])$/);
                        if (match) {
                            correctAnswers.push(match[1]);
                        }
                    }
                });

                var hfCorrectAnswers = document.getElementById('<%= hfCorrectAnswers.ClientID %>');
                if (hfCorrectAnswers) {
                    hfCorrectAnswers.value = correctAnswers.join(',');
                }

                // 拖拽题：把编辑区数据序列化到隐藏域
                var typeEl = document.getElementById('<%= ddlType.ClientID %>');
                var hfDrag = document.getElementById('<%= hfDragConfig.ClientID %>');
                if (typeEl && typeEl.value === '15' && hfDrag) {
                    hfDrag.value = qadSerialize();
                }

                return true;
            }

            // ================= 拖拽题编辑（题库题型 15） =================
            var qadData = { TargetImage: '', RandomOrder: true, Items: [], Hotspots: [], TargetScale: null };
            var qadOpenPicker = -1;   // 当前展开答案选择面板的热区下标
            var qadSeq = 1;           // 热区/元素自增标识

            function qadEsc(s) {
                return ('' + (s == null ? '' : s)).replace(/&/g, '&amp;').replace(/</g, '&lt;')
                    .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
            }
            function qadRound(n) { return Math.round(n * 10) / 10; }
            function qadClosest(el, cls, stop) {
                while (el && el !== stop) {
                    if (el.classList && el.classList.contains(cls)) { return el; }
                    el = el.parentElement;
                }
                return null;
            }
            function qadUploadsUrl(v) {
                if (!v) { return ''; }
                if (/^https?:\/\//i.test(v) || v.indexOf('/webform/uploads/') === 0) { return v; }
                return '/webform/uploads/' + v;
            }
            // 上传返回的完整 URL 转成 uploads 下的相对值（业务域/年/月/文件名）。
            // 只取文件名会丢掉子目录，导致保存后的引用指不到文件。
            function qadUploadsValue(url) {
                if (!url) { return ''; }
                var prefix = '/webform/uploads/';
                var i = url.indexOf(prefix);
                return i >= 0 ? url.substring(i + prefix.length) : url;
            }
            function qadItemLabel(it) {
                if (!it) { return ''; }
                if (it.Type === 'image') { return '图片:' + ('' + (it.Value || '')).replace(/^.*[\\/]/, ''); }
                return it.Value || '';
            }
            function qadFindItem(value) {
                if (!value) { return null; }
                for (var i = 0; i < qadData.Items.length; i++) {
                    if (qadData.Items[i].Value === value) { return qadData.Items[i]; }
                }
                return null;
            }

            // 序列化为 Options JSON（剥离仅前端使用的 id 字段）
            // TargetScale（背景图显示比例）为数值时才输出；缺省字段各端按「适应宽度」自适应
            function qadSerialize() {
                var out = {
                    TargetImage: qadData.TargetImage || '',
                    RandomOrder: qadData.RandomOrder !== false,
                    Items: (qadData.Items || []).map(function (it) { return { Type: it.Type, Value: it.Value }; }),
                    Hotspots: (qadData.Hotspots || []).map(function (h) {
                        return { X: h.X, Y: h.Y, W: h.W, H: h.H, Score: h.Score, Answer: h.Answer || '' };
                    })
                };
                if (typeof qadData.TargetScale === 'number') { out.TargetScale = qadData.TargetScale; }
                return JSON.stringify(out);
            }

            // 从 Options JSON 载入编辑区（json 为空则重置为空状态）
            function qadLoad(json) {
                if (!json) {
                    qadData = { TargetImage: '', RandomOrder: true, Items: [], Hotspots: [], TargetScale: null };
                } else {
                    try {
                        var cfg = JSON.parse(json);
                        qadData = {
                            TargetImage: cfg.TargetImage || '',
                            RandomOrder: cfg.RandomOrder !== false,
                            Items: cfg.Items || [],
                            Hotspots: (cfg.Hotspots || []).map(function (h) {
                                return {
                                    X: +h.X || 0, Y: +h.Y || 0, W: +h.W || 5, H: +h.H || 5,
                                    Score: (+h.Score > 0 ? +h.Score : 1), Answer: h.Answer || '', id: qadSeq++
                                };
                            }),
                            TargetScale: (typeof cfg.TargetScale === 'number' ? cfg.TargetScale : null)
                        };
                    } catch (e) {
                        qadData = { TargetImage: '', RandomOrder: true, Items: [], Hotspots: [], TargetScale: null };
                    }
                }
                qadOpenPicker = -1;
                var rb = document.getElementById('qadRandom');
                if (rb) { rb.checked = qadData.RandomOrder !== false; }
                qadRenderAll();
            }

            function qadRenderAll() {
                qadRenderCanvas();
                qadRenderItems();
                qadRenderHotspots();
                qadSyncScore();
            }

            function qadSyncScore() {
                var total = 0;
                qadData.Hotspots.forEach(function (h) { total += (+h.Score > 0 ? +h.Score : 1); });
                if (total > 0) {
                    var el = document.getElementById('<%= txtScore.ClientID %>');
                    if (el) { el.value = total; }
                }
            }

            // ---------- 背景图大小缩放（与试卷编辑器 exam.aspx 一致） ----------
            // 比例记录在 qadData.TargetScale 上，随 Options JSON 一起保存；null = 适应宽度
            function qadSetScale(scale) {
                if (scale == null) { qadData.TargetScale = null; }
                else { qadData.TargetScale = Math.round(Math.max(0.1, Math.min(3, scale)) * 100) / 100; }
                qadApplyZoom();
            }

            // 画布内容区可用宽度（扣掉外层 wrap 的左右 padding）
            function qadAvailWidth() {
                var canvas = document.getElementById('qadCanvas');
                var wrap = canvas ? canvas.parentElement : null;
                if (!wrap) { return 0; }
                var cs = window.getComputedStyle(wrap);
                var pad = (parseFloat(cs.paddingLeft) || 0) + (parseFloat(cs.paddingRight) || 0);
                return Math.max(0, wrap.clientWidth - pad);
            }

            // 读取当前生效的缩放比例；null 表示图片尚未加载
            function qadCurScale() {
                if (typeof qadData.TargetScale === 'number') { return qadData.TargetScale; }
                var canvas = document.getElementById('qadCanvas');
                var img = canvas ? canvas.querySelector('.qad-img') : null;
                if (!img || !img.naturalWidth) { return null; }
                var avail = qadAvailWidth();
                // 小图保持 1:1（原图大小），大图缩到容器宽度
                return avail > 0 ? Math.min(1, avail / img.naturalWidth) : 1;
            }

            // 应用缩放：画布宽度 = 原图宽 × 比例；热区为百分比定位，缩放后自动对齐
            function qadApplyZoom() {
                var canvas = document.getElementById('qadCanvas');
                var img = canvas ? canvas.querySelector('.qad-img') : null;
                var bar = document.getElementById('qadZoomBar');
                if (bar) { bar.style.display = img ? 'flex' : 'none'; }
                if (!canvas || !img) { return; }
                if (!img.complete || !img.naturalWidth) {
                    // 图片尚未解码完成，等加载后再算一次
                    img.onload = function () { qadApplyZoom(); };
                    return;
                }
                var scale = qadCurScale();
                if (scale == null) { return; }
                // 向下取整，避免取整后比容器宽 1px 而出现多余滚动条
                canvas.style.width = Math.floor(img.naturalWidth * scale) + 'px';
                var val = document.getElementById('qadZoomVal');
                if (val) { val.textContent = Math.round(scale * 100) + '%'; }
            }

            function qadStepZoom(step) {
                var current = qadCurScale();
                if (current == null) { return; }
                qadSetScale(current + step * 0.1);
            }
            function qadFitZoom() { qadSetScale(null); }        // 适应宽度
            function qadResetZoom() { qadSetScale(1); }          // 原图大小

            // 窗口尺寸变化时，只重算处于「适应宽度」状态的画布
            window.addEventListener('resize', function () {
                if (typeof qadData.TargetScale !== 'number' && qadData.TargetImage) { qadApplyZoom(); }
            });

            // ---------- 素材缩略图悬停放大预览 ----------
            function qadZoomAttrs(it) {
                if (!it || !it.Value) { return ''; }
                return " data-zoom-type='" + qadEsc(it.Type) + "' data-zoom-value='" + qadEsc(it.Value) + "'";
            }
            function qadEnsureZoomLayer() {
                var layer = document.getElementById('qadZoomLayer');
                if (!layer) {
                    layer = document.createElement('div');
                    layer.id = 'qadZoomLayer';
                    layer.className = 'qad-zoom-layer';
                    document.body.appendChild(layer);
                    // 滚动时直接收起，避免浮层停留在旧位置（捕获阶段可监听内部滚动容器）
                    window.addEventListener('scroll', qadHideZoom, true);
                }
                return layer;
            }
            function qadShowZoom(trigger) {
                var v = trigger.getAttribute('data-zoom-value');
                if (!v) { return; }
                var layer = qadEnsureZoomLayer();
                layer.innerHTML = (trigger.getAttribute('data-zoom-type') === 'image')
                    ? "<img src='" + qadUploadsUrl(v) + "' alt='原图预览'>"
                    : "<span class='qad-zoom-text'>" + qadEsc(v) + "</span>";
                layer.classList.add('show');
                qadPositionZoom(layer, trigger);
            }
            function qadPositionZoom(layer, trigger) {
                var rect = trigger.getBoundingClientRect();
                var size = layer.getBoundingClientRect();
                var top = rect.top - size.height - 8;
                if (top < 8) { top = rect.bottom + 8; }
                var left = rect.left + rect.width / 2 - size.width / 2;
                left = Math.max(8, Math.min(window.innerWidth - size.width - 8, left));
                layer.style.top = top + 'px';
                layer.style.left = left + 'px';
            }
            function qadHideZoom() {
                var layer = document.getElementById('qadZoomLayer');
                if (layer) { layer.classList.remove('show'); }
            }
            // 局部重绘后会再次调用，用 dataset 标记防止重复绑定
            function qadBindZooms(root) {
                if (!root) { return; }
                var triggers = root.querySelectorAll('[data-zoom-value]');
                Array.prototype.forEach.call(triggers, function (el) {
                    if (el.dataset.zoomBound === '1') { return; }
                    el.dataset.zoomBound = '1';
                    el.addEventListener('mouseenter', function () { qadShowZoom(el); });
                    el.addEventListener('mouseleave', qadHideZoom);
                });
            }

            // ---------- 预览「答题时打乱顺序」的学生视角效果 ----------
            function qadPreviewShuffle() {
                var box = document.getElementById('qadShuffle');
                if (!box) { return; }
                var items = (qadData.Items || []).slice();
                var shuffled = qadData.RandomOrder !== false;
                if (shuffled) {
                    // Fisher-Yates 洗牌，避免 sort(random) 分布不均
                    for (var i = items.length - 1; i > 0; i--) {
                        var j = Math.floor(Math.random() * (i + 1));
                        var tmp = items[i]; items[i] = items[j]; items[j] = tmp;
                    }
                }
                var h = "<div class='qad-shuffle-head'>"
                    + (shuffled ? '学生看到的顺序（每次点击重新打乱）' : '当前未勾选「答题时打乱顺序」，学生看到的为原始顺序')
                    + "</div>";
                if (!items.length) {
                    h += "<div class='qad-pool-empty'>暂无素材，请先添加图片或文字标签</div>";
                } else {
                    h += "<div class='qad-shuffle-strip'>";
                    items.forEach(function (it) {
                        h += "<div class='qad-item'>"
                            + (it.Type === 'image'
                                ? "<img src='" + qadUploadsUrl(it.Value) + "' alt='素材'>"
                                : "<div class='qad-item-text'>" + qadEsc(it.Value) + "</div>")
                            + "</div>";
                    });
                    h += "</div>";
                }
                box.innerHTML = h;
                box.style.display = 'block';
            }

            // ---------- 画布（背景图 + 热区） ----------
            function qadRenderCanvas() {
                var canvas = document.getElementById('qadCanvas');
                if (!canvas) { return; }
                var nameEl = document.getElementById('qadTargetName');
                var btnEl = document.getElementById('qadTargetBtn');
                var bar = document.getElementById('qadZoomBar');
                if (!qadData.TargetImage) {
                    canvas.innerHTML = "<div class='qad-empty'>请先上传背景图，然后在图上按住鼠标拖拽绘制热区</div>";
                    canvas.style.width = '';
                    if (nameEl) { nameEl.textContent = '未上传。上传后可在图上按住鼠标拖拽绘制热区'; }
                    if (btnEl) { btnEl.textContent = '上传背景图'; }
                    if (bar) { bar.style.display = 'none'; }
                    return;
                }
                if (nameEl) { nameEl.textContent = qadData.TargetImage; }
                if (btnEl) { btnEl.textContent = '更换背景图'; }
                var h = "<img class='qad-img' draggable='false' src='" + qadUploadsUrl(qadData.TargetImage) + "' alt='背景图'>";
                qadData.Hotspots.forEach(function (hs, i) {
                    var label = qadItemLabel(qadFindItem(hs.Answer));
                    h += "<div class='qad-hot' data-hi='" + i + "' style='left:" + hs.X + "%;top:" + hs.Y
                        + "%;width:" + hs.W + "%;height:" + hs.H + "%;'>"
                        + "<span class='qad-hot-num'>" + (i + 1) + "</span>"
                        + "<span class='qad-hot-ans'>" + qadEsc(label) + "</span>"
                        + "<button type='button' class='qad-hot-del' title='删除热区'>×</button>"
                        + "<span class='qad-hot-handle' title='拖拽缩放'></span></div>";
                });
                canvas.innerHTML = h;
                qadBindCanvas();
                qadApplyZoom();
            }

            function qadPctFromEvent(e) {
                var canvas = document.getElementById('qadCanvas');
                var r = canvas.getBoundingClientRect();
                return {
                    x: Math.max(0, Math.min(100, (e.clientX - r.left) / r.width * 100)),
                    y: Math.max(0, Math.min(100, (e.clientY - r.top) / r.height * 100))
                };
            }

            function qadBindCanvas() {
                var canvas = document.getElementById('qadCanvas');
                if (!canvas || !qadData.TargetImage) { return; }

                canvas.onmousedown = function (e) {
                    var hot = qadClosest(e.target, 'qad-hot', canvas);
                    if (hot) {
                        if (e.target.classList.contains('qad-hot-del') || e.target.classList.contains('qad-hot-handle')) { return; }
                        qadStartDrag(e, canvas, parseInt(hot.getAttribute('data-hi'), 10));
                        return;
                    }
                    qadStartDraw(e, canvas);
                };

                canvas.querySelectorAll('.qad-hot-handle').forEach(function (hd) {
                    hd.onmousedown = function (e) {
                        var hot = qadClosest(hd, 'qad-hot', canvas);
                        qadStartResize(e, canvas, parseInt(hot.getAttribute('data-hi'), 10));
                        e.stopPropagation();
                    };
                });
                canvas.querySelectorAll('.qad-hot-del').forEach(function (btn) {
                    btn.onclick = function (e) {
                        e.stopPropagation();
                        var hot = qadClosest(btn, 'qad-hot', canvas);
                        qadData.Hotspots.splice(parseInt(hot.getAttribute('data-hi'), 10), 1);
                        qadOpenPicker = -1;
                        qadRenderAll();
                    };
                });
            }

            // 在空白处按下并拖动：绘制新热区
            function qadStartDraw(e, canvas) {
                e.preventDefault();
                var start = qadPctFromEvent(e);
                var hs = { X: start.x, Y: start.y, W: 3, H: 3, Score: 1, Answer: '', id: qadSeq++ };
                qadData.Hotspots.push(hs);

                var el = document.createElement('div');
                el.className = 'qad-hot active';
                el.style.left = hs.X + '%'; el.style.top = hs.Y + '%';
                el.style.width = hs.W + '%'; el.style.height = hs.H + '%';
                canvas.appendChild(el);

                function move(ev) {
                    var p = qadPctFromEvent(ev);
                    hs.X = qadRound(Math.min(start.x, p.x));
                    hs.Y = qadRound(Math.min(start.y, p.y));
                    hs.W = qadRound(Math.max(1, Math.abs(p.x - start.x)));
                    hs.H = qadRound(Math.max(1, Math.abs(p.y - start.y)));
                    el.style.left = hs.X + '%'; el.style.top = hs.Y + '%';
                    el.style.width = hs.W + '%'; el.style.height = hs.H + '%';
                }
                function up() {
                    document.removeEventListener('mousemove', move);
                    document.removeEventListener('mouseup', up);
                    if (hs.W < 2 || hs.H < 2) { qadData.Hotspots.pop(); } // 误点视为取消
                    qadRenderAll();
                }
                document.addEventListener('mousemove', move);
                document.addEventListener('mouseup', up);
            }

            // 拖动已有热区
            function qadStartDrag(e, canvas, hi) {
                var hs = qadData.Hotspots[hi];
                if (!hs) { return; }
                e.preventDefault();
                var p0 = qadPctFromEvent(e);
                var origin = { x: hs.X, y: hs.Y };
                var el = canvas.querySelector(".qad-hot[data-hi='" + hi + "']");
                if (el) { el.classList.add('active'); }

                function move(ev) {
                    var p = qadPctFromEvent(ev);
                    hs.X = qadRound(Math.max(0, Math.min(100 - hs.W, origin.x + (p.x - p0.x))));
                    hs.Y = qadRound(Math.max(0, Math.min(100 - hs.H, origin.y + (p.y - p0.y))));
                    if (el) { el.style.left = hs.X + '%'; el.style.top = hs.Y + '%'; }
                }
                function up() {
                    document.removeEventListener('mousemove', move);
                    document.removeEventListener('mouseup', up);
                    qadRenderAll();
                }
                document.addEventListener('mousemove', move);
                document.addEventListener('mouseup', up);
            }

            // 拖拽右下角缩放热区
            function qadStartResize(e, canvas, hi) {
                var hs = qadData.Hotspots[hi];
                if (!hs) { return; }
                e.preventDefault();
                var p0 = qadPctFromEvent(e);
                var origin = { w: hs.W, h: hs.H };
                var el = canvas.querySelector(".qad-hot[data-hi='" + hi + "']");

                function move(ev) {
                    var p = qadPctFromEvent(ev);
                    hs.W = qadRound(Math.max(2, Math.min(100 - hs.X, origin.w + (p.x - p0.x))));
                    hs.H = qadRound(Math.max(2, Math.min(100 - hs.Y, origin.h + (p.y - p0.y))));
                    if (el) { el.style.width = hs.W + '%'; el.style.height = hs.H + '%'; }
                }
                function up() {
                    document.removeEventListener('mousemove', move);
                    document.removeEventListener('mouseup', up);
                    qadRenderAll();
                }
                document.addEventListener('mousemove', move);
                document.addEventListener('mouseup', up);
            }

            // ---------- 素材池 ----------
            function qadRenderItems() {
                var box = document.getElementById('qadItems');
                if (!box) { return; }
                qadHideZoom();
                if (!qadData.Items.length) {
                    box.innerHTML = "<div class='qad-pool-empty'>暂无素材，请添加图片或文字标签</div>";
                    return;
                }
                var h = '';
                qadData.Items.forEach(function (it, i) {
                    h += "<div class='qad-item'" + qadZoomAttrs(it) + ">"
                        + "<span class='qad-item-no'>" + (i + 1) + "</span>"
                        + "<button type='button' class='qad-item-del' title='删除素材' onclick='qadRemoveItem(" + i + ")'>×</button>"
                        + (it.Type === 'image'
                            ? "<img src='" + qadUploadsUrl(it.Value) + "' alt='素材'>"
                            : "<div class='qad-item-text'>" + qadEsc(it.Value) + "</div>")
                        + "</div>";
                });
                box.innerHTML = h;
                qadBindZooms(box);
            }

            function qadRemoveItem(i) {
                var it = qadData.Items[i];
                if (!it) { return; }
                qadData.Items.splice(i, 1);
                // 同步清空以它为答案的热区
                qadData.Hotspots.forEach(function (h) { if (h.Answer === it.Value) { h.Answer = ''; } });
                qadOpenPicker = -1;
                qadRenderAll();
            }

            // ---------- 热区配置行 ----------
            function qadRenderHotspots() {
                var box = document.getElementById('qadHotspots');
                var title = document.getElementById('qadHotTitle');
                if (!box) { return; }
                qadHideZoom();
                var total = 0;
                qadData.Hotspots.forEach(function (h) { total += (+h.Score > 0 ? +h.Score : 1); });
                if (title) { title.textContent = '热区设置（' + qadData.Hotspots.length + ' 个，合计 ' + total + ' 分）'; }
                if (!qadData.Hotspots.length) {
                    box.innerHTML = "<div class='qad-rows-empty'>在背景图上按住鼠标拖拽即可绘制热区</div>";
                    return;
                }
                var h = '';
                qadData.Hotspots.forEach(function (hs, i) {
                    var chosen = qadFindItem(hs.Answer);
                    var thumb = "<button type='button' class='qad-thumb' title='点击选择答案素材'" + qadZoomAttrs(chosen)
                        + " onclick='qadTogglePicker(" + i + ")'>"
                        + (chosen
                            ? (chosen.Type === 'image'
                                ? "<img src='" + qadUploadsUrl(chosen.Value) + "' alt='答案'>"
                                : "<span class='qad-thumb-text'>" + qadEsc(chosen.Value) + "</span>")
                            : "<span class='qad-thumb-empty'>选答案</span>")
                        + "</button>";

                    var picker = '';
                    if (qadOpenPicker === i) {
                        picker = "<div class='qad-picker'>";
                        if (!qadData.Items.length) {
                            picker += "<span class='qad-pool-empty'>暂无素材，请先添加图片或文字标签</span>";
                        } else {
                            qadData.Items.forEach(function (it, ii) {
                                picker += "<button type='button' class='qad-picker-opt'" + qadZoomAttrs(it)
                                    + " onclick='qadSetAnswer(" + i + "," + ii + ")'>"
                                    + "<span class='qad-item-no'>" + (ii + 1) + "</span>"
                                    + (it.Type === 'image'
                                        ? "<img src='" + qadUploadsUrl(it.Value) + "' alt='素材'>"
                                        : "<div class='qad-item-text'>" + qadEsc(it.Value) + "</div>")
                                    + "</button>";
                            });
                        }
                        picker += "</div>";
                    }

                    h += "<div class='qad-row'>"
                        + "<span class='qad-row-no'>" + (i + 1) + "</span>"
                        + thumb
                        + "<select onchange='qadSetAnswerByValue(" + i + ", this.value)'>" + qadAnswerOptions(hs.Answer) + "</select>"
                        + "<span>分值</span>"
                        + "<input type='number' class='qad-score' min='1' step='1' value='" + (+hs.Score > 0 ? +hs.Score : 1)
                        + "' onchange='qadSetScore(" + i + ", this.value)'>"
                        + "<button type='button' class='qad-row-del' title='删除热区' onclick='qadDeleteHotspot(" + i + ")'>×</button>"
                        + picker
                        + "</div>";
                });
                box.innerHTML = h;
                qadBindZooms(box);
            }

            function qadAnswerOptions(sel) {
                var h = "<option value=''>（未设置）</option>";
                qadData.Items.forEach(function (it) {
                    h += "<option value='" + qadEsc(it.Value) + "'" + (it.Value === sel ? " selected" : "") + ">"
                        + qadEsc(qadItemLabel(it)) + "</option>";
                });
                return h;
            }

            function qadTogglePicker(i) {
                qadOpenPicker = (qadOpenPicker === i) ? -1 : i;
                qadRenderHotspots();
            }
            function qadSetAnswer(hi, ii) {
                var it = qadData.Items[ii];
                if (!it || !qadData.Hotspots[hi]) { return; }
                qadData.Hotspots[hi].Answer = it.Value;
                qadOpenPicker = -1;
                qadRenderAll();
            }
            function qadSetAnswerByValue(hi, v) {
                if (!qadData.Hotspots[hi]) { return; }
                qadData.Hotspots[hi].Answer = v || '';
                qadRenderAll();
            }
            function qadSetScore(hi, v) {
                if (!qadData.Hotspots[hi]) { return; }
                var n = parseFloat(v);
                if (!isFinite(n) || n <= 0) { n = 1; }
                qadData.Hotspots[hi].Score = n;
                qadRenderAll();
            }
            function qadDeleteHotspot(i) {
                qadData.Hotspots.splice(i, 1);
                qadOpenPicker = -1;
                qadRenderAll();
            }
            function qadAddHotspot() {
                if (!qadData.TargetImage) { alert('请先上传背景图！'); return; }
                qadData.Hotspots.push({ X: 30, Y: 30, W: 20, H: 15, Score: 1, Answer: '', id: qadSeq++ });
                qadRenderAll();
            }
            function qadSetRandom(checked) {
                qadData.RandomOrder = !!checked;
                // 预览面板已展开时同步刷新提示与顺序
                var box = document.getElementById('qadShuffle');
                if (box && box.style.display === 'block') { qadPreviewShuffle(); }
            }

            // ---------- 上传 ----------
            function qadPickTarget() {
                var input = document.createElement('input');
                input.type = 'file';
                input.accept = 'image/*';
                input.onchange = function () {
                    var f = this.files && this.files[0];
                    if (!f) { return; }
                    uploadImage(f, function (url) {
                        qadData.TargetImage = qadUploadsValue(url);
                        qadData.TargetScale = null; // 换图后回到「适应宽度」，避免沿用旧图的比例
                        qadRenderAll();
                    }, function (err) { alert('背景图上传失败：' + err); });
                };
                input.click();
            }
            function qadRemoveTarget() {
                if (!qadData.TargetImage) { return; }
                if (qadData.Hotspots.length > 0 && !confirm('删除背景图将同时清空已有热区，确定继续？')) { return; }
                qadData.TargetImage = '';
                qadData.Hotspots = [];
                qadData.TargetScale = null; // 清掉缩放记录，重新上传时从「适应宽度」开始
                qadOpenPicker = -1;
                qadRenderAll();
            }
            function qadPickItem() {
                var input = document.createElement('input');
                input.type = 'file';
                input.accept = 'image/*';
                input.onchange = function () {
                    var f = this.files && this.files[0];
                    if (!f) { return; }
                    uploadImage(f, function (url) {
                        qadData.Items.push({ Type: 'image', Value: qadUploadsValue(url) });
                        qadRenderItems();
                        qadRenderHotspots();
                    }, function (err) { alert('素材上传失败：' + err); });
                };
                input.click();
            }
            function qadAddText() {
                var t = prompt('请输入文字素材内容：');
                if (t === null) { return; }
                t = ('' + t).trim();
                if (!t) { return; }
                qadData.Items.push({ Type: 'text', Value: t });
                qadRenderItems();
                qadRenderHotspots();
            }

            $(document).ready(function() {
                $('#summernote-content-question').summernote({
                    placeholder: '点击此处编辑题目内容...',
                    height: 120,
                    minHeight: 80,
                    maxHeight: 300,
                    lang: 'zh-CN',
                    disableDragAndDrop: false,
                    fontSizes: ['10', '11', '12', '14', '16', '18', '20', '24'],
                    toolbar: [
                        ['style', ['bold', 'italic', 'clear']],
                        ['insert', ['customPicture', 'customVideo']],
                        ['code', ['codeblock']],
                        ['misc', ['pastetext']],
                        ['misc', ['blank']],
                        ['view', ['undo', 'redo']]
                    ],
                    buttons: {
                        customPicture: function(context) {
                            var ui = $.summernote.ui;
                            var button = ui.button({
                                contents: '<i class="note-icon-picture"></i>',
                                tooltip: '插入图片',
                                click: function() {
                                    var fileInput = document.createElement('input');
                                    fileInput.type = 'file';
                                    fileInput.accept = 'image/*';
                                    fileInput.style.display = 'none';
                                    
                                    fileInput.onchange = function() {
                                        var file = this.files[0];
                                        if (file) {
                                            // 使用uploadImage函数上传图片
                                            uploadImage(file, function(imageUrl) {
                                                var imageHtml = '<img src="' + imageUrl + '" style="max-width:100%;" />';
                                                context.invoke('editor.pasteHTML', imageHtml);
                                            }, function(error) {
                                                alert('图片上传失败：' + error);
                                            });
                                        }
                                    };
                                    
                                    document.body.appendChild(fileInput);
                                    fileInput.click();
                                    setTimeout(function() { document.body.removeChild(fileInput); }, 1000);
                                }
                            });
                            return button.render();
                        },
                        customVideo: function(context) {
                            var ui = $.summernote.ui;
                            var button = ui.button({
                                contents: '<i class="note-icon-video"></i>',
                                tooltip: '插入视频',
                                click: function() {
                                    var videoUrl = prompt('请输入视频地址（支持优酷、腾讯、YouTube等）：', 'http://');
                                    if (videoUrl && videoUrl.trim()) {
                                        var videoHtml = '<iframe src="' + videoUrl + '" width="100%" height="200" frameborder="0" allowfullscreen></iframe>';
                                        context.invoke('editor.pasteHTML', videoHtml);
                                    }
                                }
                            });
                            return button.render();
                        },
                        blank: function(context) {
                            var ui = $.summernote.ui;
                            var button = ui.button({
                                contents: '<i class="note-icon-pencil"></i>',
                                tooltip: '插入填空符',
                                click: function() {
                                    context.invoke('editor.focus');
                                    setTimeout(function() {
                                        try {
                                            context.invoke('editor.insertText', '___');
                                        } catch (e) {
                                            console.error('插入填空符失败:', e);
                                        }
                                    }, 0);
                                }
                            });
                            return button.render();
                        }
                    },
                    popover: {
                        image: [],
                        link: [],
                        video: [],
                        air: []
                    },
                    shortcuts: false,
                    followingToolbar: false
                });

                // 共享题型初始化：判断题卡片、填空题答案卡片、连线题左右列
                var tfBox = document.getElementById('questionaddTrueFalse');
                if (tfBox) {
                    tfBox.addEventListener('change', syncTrueFalseState);
                    syncTrueFalseState();
                }
                if (document.getElementById('questionaddFillBlank')) {
                    qaFillLoad();
                }
                if (document.getElementById('questionaddMatching')) {
                    qaMatchingLoad();
                }

                var btnSave = document.getElementById('<%= btnSave.ClientID %>');
                var btnSaveAdd = document.getElementById('<%= btnSaveAdd.ClientID %>');

                if (btnSave) {
                    btnSave.addEventListener('click', function(e) {
                        collectCorrectAnswers();
                    });
                }
                if (btnSaveAdd) {
                    btnSaveAdd.addEventListener('click', function(e) {
                        collectCorrectAnswers();
                    });
                }

                // 初始即为拖拽题（新增/编辑/切换题型后的回发）时载入编辑区
                var qadTypeEl = document.getElementById('<%= ddlType.ClientID %>');
                if (qadTypeEl && qadTypeEl.value === '15') {
                    var qadHf = document.getElementById('<%= hfDragConfig.ClientID %>');
                    qadLoad(qadHf ? qadHf.value : '');
                }
            });
        </script>
        </div>
    </div>
</asp:Content>
