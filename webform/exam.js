const examScore = document.getElementById('examScore');//分值标签
const examSideAiToggle = document.getElementById('examSideAiToggle');
const examSideAiStatus = document.getElementById('examSideAiStatus');
const examSideAiSetting = document.getElementById('examSideAiSetting');
// 试卷数据结构
const mycid = document.getElementById('HiddenCid').value;
const myeid = document.getElementById('HiddenEid').value;
const myjson = decodeURIComponent(atob(document.getElementById('HiddenExamjson').value));
console.log("编号测试：",mycid,myeid);
//console.log("数据测试：",myjson);
//const localStorageFlag = "examData_"+mycid+"_"+myeid;
//const localStorageFlag = "examData"

let examData = {
    eid:myeid,
    cid:mycid,
    timestamp:null,
    title: "",
    description: "",
    enableAiAssessment: false,
    htmlTemplate: "", // 整卷默认 HTML 模板（题目未单独设置时使用）
    questions: []
};

// 交卷后是否显示答案（对应 Eorder.sa），以及是否允许学生订正（对应 Eorder.ac，缺省允许）
var showAnswerSetting = false;
var allowCorrectSetting = true;

function getLocalStorageFlag() {
    return "examData_" + examData.cid + "_" + examData.eid;
}

//console.log("初始数据结构",examData);

// 连线题状态管理
let matchingState = {
    activeQuestion: null,
    selectedLeft: null,
    selectedRight: null,
    connections: {},
    tempLine: null
};

// 学生信息
let studentInfo = {
    name: "测试学生",
    id: "2024001",
    class: "测试班级"
};

// 提交结果数据
let submissionResult = null;

function updateScore(){
    const total_score = examData.questions.reduce((sum, q) => sum + q.score, 0);
    examScore.innerText = total_score+" 分";
}

function syncExamAiSetting() {
    const enabled = !!examData.enableAiAssessment;
    if (examSideAiToggle) {
        examSideAiToggle.checked = enabled;
    }
    if (examSideAiStatus) {
        examSideAiStatus.innerText = enabled ? '当前试卷已启用' : '当前试卷未启用';
    }
    if (examSideAiSetting) {
        examSideAiSetting.classList.toggle('is-enabled', enabled);
    }
}

// 初始化函数
function init() {
    setupEventListeners();
    
    if(myeid=="0"){
        /* loadExamData();
        console.log("加载缓存数据");
    }  
    else{  
        readExamData();//读取数据库，renderQuestions将在数据加载完成后调用
    }
    examData.eid = myeid;//设定当前试卷ID，很重要
    examData.cid = mycid;  */
    console.log("新建测验，不加载缓存");
    }
    else{
        readExamData();
        console.log("读取数据库");
    }
    examData.eid = myeid;
    examData.cid = mycid;
    renderQuestions();
}

// 从数据库加载试卷数据
function readExamData() {               
    if (myjson) {
        examData = JSON.parse(myjson);
        if (typeof examData.enableAiAssessment !== 'boolean') {
            examData.enableAiAssessment = false;
        }
        normalizeAllFillBlankQuestions();
        console.log("读取数据库",examData);
        saveExamData();
        // 数据加载完成后重新渲染页面
    }
    // 同步乱序复选框
    syncEorderCheckboxes();
}

// 同步乱序 / 显示答案 / 允许订正复选框状态
function syncEorderCheckboxes() {
    var eorderSettingRaw = (typeof EorderSettingRaw !== 'undefined' && EorderSettingRaw !== null) ? EorderSettingRaw : null;
    var eo = {};
    if (eorderSettingRaw) {
        try {
            eo = typeof eorderSettingRaw === 'string' ? JSON.parse(eorderSettingRaw) : eorderSettingRaw;
        } catch(e) { eo = {}; }
    }
    var sqCb = document.getElementById('shuffleQuestionsCb');
    var soCb = document.getElementById('shuffleOptionsCb');
    var saCb = document.getElementById('showAnswerCb');
    var acCb = document.getElementById('allowCorrectCb');
    if (sqCb) sqCb.checked = eo.sq === true;
    if (soCb) soCb.checked = eo.so === true;
    if (saCb) saCb.checked = eo.sa === true;
    if (acCb) acCb.checked = eo.ac !== false;
    showAnswerSetting = saCb ? saCb.checked : false;
    allowCorrectSetting = acCb ? acCb.checked : true;
}

// 从localStorage加载试卷数据
function loadExamData() {
    //const savedData = localStorage.getItem(localStorageFlag);
     const savedData = localStorage.getItem(getLocalStorageFlag());
    if (savedData) {
        examData = JSON.parse(savedData);
        if (typeof examData.enableAiAssessment !== 'boolean') {
            examData.enableAiAssessment = false;
        }
        normalizeAllFillBlankQuestions();
    }
}

// 保存试卷数据到localStorage
function saveExamData() {
    examData.timestamp = Math.floor(Date.now() / 1000);
    //localStorage.setItem(localStorageFlag, JSON.stringify(examData));
    localStorage.setItem(getLocalStorageFlag(), JSON.stringify(examData));
    updateScore();
}

// 设置事件监听器
function setupEventListeners() {
    // 按钮事件
    const previewModalBtn = document.getElementById('previewModalBtn');
    if (previewModalBtn) {
        previewModalBtn.addEventListener('click', showPreview);
    }
        
    const saveExamBtn = document.getElementById('saveExamBtn');
    if (saveExamBtn) {
        saveExamBtn.addEventListener('click', saveExamAsJson);
    }
    
    const importBtn = document.getElementById('importBtn');
    if (importBtn) {
        importBtn.addEventListener('click', () => {
            document.getElementById('importFileInput').click();
        });
    }
    
    const importFileInput = document.getElementById('importFileInput');
    if (importFileInput) {
        importFileInput.addEventListener('change', handleImportJson);
    }

    const tplFileInput = document.getElementById('tplFileInput');
    if (tplFileInput) {
        tplFileInput.addEventListener('change', handleTplFileChange);
    }
    
    const clearExamBtn = document.getElementById('clearExamBtn');
    if (clearExamBtn) {
        clearExamBtn.addEventListener('click', clearAllQuestions);
    }

    const showAnswerCb = document.getElementById('showAnswerCb');
    if (showAnswerCb) {
        showAnswerCb.addEventListener('change', function () {
            showAnswerSetting = this.checked;
        });
    }

    const allowCorrectCb = document.getElementById('allowCorrectCb');
    if (allowCorrectCb) {
        allowCorrectCb.addEventListener('change', function () {
            allowCorrectSetting = this.checked;
        });
    }
    
    const closeBtn = document.querySelector('.close');
    if (closeBtn) {
        closeBtn.addEventListener('click', hidePreview);
    }

    // 点击空白处关闭预览
    window.addEventListener('click', (e) => {
        if (e.target === document.getElementById('previewModal')) {
            //hidePreview();
        }
    });
}

function returnurl() {
    var returnUrl = document.getElementById('HiddenCid').value;
    if (returnUrl) {
        window.location.href = '../teacher/courseshow.aspx?cid=' + returnUrl;
    } else {
        window.location.href = '../teacher/course.aspx';
    }
    return false;
}

// 更新试卷标题
function updateExamTitle(newTitle) {
    examData.title = newTitle;
    saveExamData();
}

// 更新试卷描述
function updateExamDescription(newDescription) {
    examData.description = newDescription;
    saveExamData();
}

function updateExamAiAssessment(enabled) {
    examData.enableAiAssessment = !!enabled;
    syncExamAiSetting();
    saveExamData();
}

// ================= HTML 模板（整卷默认 + 单题覆盖） =================
let tplTarget = { type: 'exam', id: null }; // 当前正在编辑模板的对象
const TPL_MAX_LENGTH = 200000;              // 模板字符数上限，避免试卷 JSON 过大
let tplLiveOn = false;                      // 弹窗内是否处于「效果预览」模式

function getQuestionById(questionId) {
    return examData.questions.find(function (q) { return q.id === questionId; }) || null;
}

// 取当前编辑对象的模板原文（单题取题目自己的，整卷取试卷的）
function getCurrentTemplate() {
    if (tplTarget.type === 'question') {
        var q = getQuestionById(tplTarget.id);
        return q && q.htmlTemplate ? q.htmlTemplate : '';
    }
    return examData.htmlTemplate || '';
}

function setCurrentTemplate(value) {
    if (tplTarget.type === 'question') {
        var q = getQuestionById(tplTarget.id);
        if (q) { q.htmlTemplate = value || ''; }
    } else {
        examData.htmlTemplate = value || '';
    }
}

function openTplModal(type, questionId) {
    tplTarget = { type: type, id: questionId || null };
    syncTplModal();
    document.getElementById('tplModal').classList.add('show');
}

function closeTplModal() {
    document.getElementById('tplModal').classList.remove('show');
}

// 点击遮罩空白处关闭弹窗（弹窗内容区不触发）
function closeTplModalOnBackdrop(event) {
    if (event.target === document.getElementById('tplModal')) {
        closeTplModal();
    }
}

// 弹窗内直接提交试卷：避免关窗后忘点保存，或保存按钮被遮罩挡住点不到
function saveFromTplModal() {
    closeTplModal();
    saveExamAsJson();
}

function syncTplModal() {
    var isQuestion = tplTarget.type === 'question';
    document.getElementById('tplModalTitle').innerText = isQuestion ? '单题 HTML 模板（未设置时套用整卷默认）' : '整卷 HTML 模板（对未单独设置的题目生效）';

    renderTplSamples();

    var tpl = getCurrentTemplate();
    var statusEl = document.getElementById('tplModalStatus');
    var previewEl = document.getElementById('tplModalPreview');
    var clearBtn = document.getElementById('tplClearBtn');

    if (tpl) {
        statusEl.innerText = '已设置模板（' + tpl.length + ' 字符）· 点击下方「保存试卷」写入服务器';
        previewEl.textContent = tpl.length > 4000 ? tpl.slice(0, 4000) + '\n...（内容过长已省略）' : tpl;
        previewEl.style.display = tplLiveOn ? 'none' : 'block';
    } else {
        statusEl.innerText = '未设置模板' + (isQuestion && examData.htmlTemplate ? '（当前使用整卷默认模板）' : '');
        previewEl.textContent = '';
        previewEl.style.display = 'none';
    }
    if (clearBtn) { clearBtn.disabled = !tpl; }
    // 处于效果预览模式时，模板变化后实时刷新渲染结果
    var liveEl = document.getElementById('tplModalLive');
    if (liveEl) { liveEl.style.display = tplLiveOn ? 'block' : 'none'; }
    if (tplLiveOn) { renderTplLivePreview(); }
}

// ---------- 弹窗内实时效果预览 ----------

// 切换「源码 / 效果」：效果模式用示例题目把模板真正渲染出来
function toggleTplLivePreview() {
    tplLiveOn = !tplLiveOn;
    var btn = document.getElementById('tplLiveBtn');
    var liveEl = document.getElementById('tplModalLive');
    var previewEl = document.getElementById('tplModalPreview');
    if (tplLiveOn) {
        renderTplLivePreview();
        liveEl.style.display = 'block';
        previewEl.style.display = 'none';
        if (btn) { btn.innerText = '查看源码'; }
    } else {
        liveEl.style.display = 'none';
        if (getCurrentTemplate()) { previewEl.style.display = 'block'; }
        if (btn) { btn.innerText = '预览效果'; }
    }
}

// 示例题目正文：模拟系统默认的作答区，套进模板后即为答题页的真实观感
const TPL_DEMO_STEM = '下列哪一项属于物联网的感知层设备？';

function buildTplDemoBody() {
    return '<div class="tpl-demo-stem">' + escapeHtml(TPL_DEMO_STEM) + '</div>'
        + '<div class="tpl-demo-options">'
        + '<label class="tpl-demo-option"><input type="radio" name="tplDemoOption" disabled> A. 无线路由器</label>'
        + '<label class="tpl-demo-option"><input type="radio" name="tplDemoOption" disabled> B. 温度传感器</label>'
        + '<label class="tpl-demo-option"><input type="radio" name="tplDemoOption" disabled> C. 液晶显示器</label>'
        + '<label class="tpl-demo-option"><input type="radio" name="tplDemoOption" disabled> D. 激光打印机</label>'
        + '</div>';
}

function renderTplLivePreview() {
    var liveEl = document.getElementById('tplModalLive');
    if (!liveEl) { return; }
    var tpl = getCurrentTemplate();
    if (!tpl) {
        liveEl.innerHTML = '<div class="tpl-live-empty">当前未设置模板，答题页将使用系统默认样式。可先「套用」下方样例再预览。</div>';
        return;
    }
    var demoQuestion = { id: 'tpl_demo', type: 'single_choice', title: TPL_DEMO_STEM, score: 5 };
    liveEl.innerHTML = applyQuestionTemplate(tpl, demoQuestion, 1, buildTplDemoBody());
    activateTemplateScripts(liveEl);
}

function triggerTplUpload() {
    document.getElementById('tplFileInput').click();
}

function handleTplFileChange(e) {
    var file = e.target.files && e.target.files[0];
    e.target.value = '';
    if (!file) { return; }
    if (file.size > 512 * 1024) {
        alert('模板文件过大（超过 512KB），请精简后再上传');
        return;
    }
    var reader = new FileReader();
    reader.onload = function (event) {
        var text = String(event.target.result || '');
        if (text.length > TPL_MAX_LENGTH) {
            alert('模板内容过长（超过 ' + TPL_MAX_LENGTH + ' 字符），请精简后再上传');
            return;
        }
        setCurrentTemplate(text);
        saveExamData();
        syncTplModal();
        renderQuestions();
    };
    reader.readAsText(file, 'utf-8');
}

function clearCurrentTemplate() {
    if (!getCurrentTemplate()) { return; }
    if (!confirm('确定清除当前模板吗？')) { return; }
    setCurrentTemplate('');
    saveExamData();
    syncTplModal();
    renderQuestions();
}

// 题目最终生效的模板：单题优先，其次整卷默认
function getEffectiveTemplate(question) {
    if (question && question.htmlTemplate && String(question.htmlTemplate).trim()) { return question.htmlTemplate; }
    if (examData.htmlTemplate && String(examData.htmlTemplate).trim()) { return examData.htmlTemplate; }
    return '';
}

// 用模板包裹题目正文；{{question}} 为正文插入点，缺省则追加到末尾
function applyQuestionTemplate(tpl, question, number, bodyHtml) {
    var hasSlot = /\{\{\s*question\s*\}\}/i.test(tpl);
    var out = tpl
        .replace(/\{\{\s*number\s*\}\}/gi, String(number))
        .replace(/\{\{\s*score\s*\}\}/gi, String(question.score != null ? question.score : ''))
        .replace(/\{\{\s*title\s*\}\}/gi, formatRichTextForPreview(question.title || ''))
        .replace(/\{\{\s*type\s*\}\}/gi, getQuestionTypeText(question.type));
    out = hasSlot ? out.replace(/\{\{\s*question\s*\}\}/gi, bodyHtml) : out + bodyHtml;
    return '<div class="question-template-wrapper">' + out + '</div>';
}

// innerHTML 插入的 <script> 不会自动执行，这里重新实例化以支持交互式模板
function activateTemplateScripts(root) {
    if (!root) { return; }
    var scripts = Array.prototype.slice.call(root.querySelectorAll('script:not([data-tpl-ran])'));
    scripts.forEach(function (old) {
        var s = document.createElement('script');
        for (var i = 0; i < old.attributes.length; i++) {
            s.setAttribute(old.attributes[i].name, old.attributes[i].value);
        }
        s.setAttribute('data-tpl-ran', '1');
        s.text = old.textContent || '';
        old.parentNode.replaceChild(s, old);
    });
}

// ---------- 模板样例（整卷 / 单题各若干，可套用或下载） ----------

// 样例正文存放在 exam.aspx 的 <template> 里，避免在 JS 中转义 HTML
function getTplSamples() {
    var holder = document.getElementById(tplTarget.type === 'question' ? 'tplSamplesQuestion' : 'tplSamplesExam');
    if (!holder || !holder.content) { return []; }
    return Array.prototype.map.call(holder.content.children, function (item) {
        return {
            name: item.getAttribute('data-name') || '样例',
            file: item.getAttribute('data-file') || 'template.html',
            desc: item.getAttribute('data-desc') || '',
            html: item.innerHTML
        };
    });
}

function renderTplSamples() {
    var wrap = document.getElementById('tplSampleList');
    if (!wrap) { return; }
    var samples = getTplSamples();
    wrap.innerHTML = samples.map(function (s, index) {
        return '<div class="tpl-sample-item">'
            + '<div class="tpl-sample-info">'
            + '<div class="tpl-sample-name">' + escapeHtml(s.name) + '</div>'
            + '<div class="tpl-sample-desc">' + escapeHtml(s.desc) + '</div>'
            + '</div>'
            + '<div class="tpl-sample-actions">'
            + '<button type="button" class="bank-btn bank-btn-secondary" onclick="applyTplSample(' + index + ')">套用</button>'
            + '<button type="button" class="bank-btn bank-btn-secondary" onclick="downloadTplSample(' + index + ')">下载</button>'
            + '</div></div>';
    }).join('');
}

function applyTplSample(index) {
    var sample = getTplSamples()[index];
    if (!sample) { return; }
    if (getCurrentTemplate() && !confirm('套用「' + sample.name + '」会覆盖当前模板，继续吗？')) { return; }
    setCurrentTemplate(sample.html);
    saveExamData();
    syncTplModal();
    renderQuestions();
}

function downloadTplSample(index) {
    var sample = getTplSamples()[index];
    if (!sample) { return; }
    var blob = new Blob(['\uFEFF' + sample.html], { type: 'text/html;charset=utf-8' });
    var url = URL.createObjectURL(blob);
    var link = document.createElement('a');
    link.href = url;
    link.download = sample.file;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    setTimeout(function () { URL.revokeObjectURL(url); }, 1000);
}

// 创建新题目
function createNewQuestion(type) {
    const questionId = 'q_' + Date.now();
    
    let newQuestion = {
        id: questionId,
        type: type,
        title: '', // 使用HTML格式
        score: 5
    };

    // 根据题目类型设置默认属性
    switch(type) {
        case 'single_choice':
            newQuestion.options = ['', '', '', ''];
            newQuestion.answer = 0; // 默认第一个选项为答案
            break;
        case 'multiple_choice':
            newQuestion.options = ['', '', '', ''];
            newQuestion.answer = [0]; // 默认第一个选项为答案，数组格式
            break;
        case 'fill_blank':
            newQuestion.blanks = [
                { answers: [''], answer: '' },
                { answers: [''], answer: '' }
            ];
            break;
        case 'true_false':
            newQuestion.answer = true; // 默认答案为正确
            break;
        case 'matching':
            newQuestion.leftItems = ['', '', ''];
            newQuestion.rightItems = ['', '', ''];
            newQuestion.answer = {0: 0, 1: 1, 2: 2}; // 默认一一对应
            break;
        case 'sort_question':
            newQuestion.items = ['', '', '', ''];
            newQuestion.answer = [0, 1, 2, 3]; // 正确顺序的索引数组
            break;
        case 'table_question':
            newQuestion.tableData = {
                headers: ['', ''],
                rows: [
                    ['', ''],
                    ['', ''],
                    ['', '']
                ]
            };
            newQuestion.answer = {
                '0,1': '', // 行索引,列索引: 答案
                '1,1': '',
                '2,1': ''
            };
            break;
        case 'short_answer':
            newQuestion.answer = ''; // 简答题的参考答案
            newQuestion.keywords = ['', '']; // 关键词列表
            newQuestion.keywordThreshold = 60; // 关键词匹配阈值（百分比）
            break;
        case 'drag_question':
            newQuestion.targetImage = '';   // 目标图（服务端文件名）
            newQuestion.hotspots = [];      // 热区，坐标一律为百分比
            newQuestion.dragItems = [];     // 可拖拽素材（图片 / 文字标签）
            newQuestion.randomOrder = true; // 素材是否打乱顺序展示
            newQuestion.score = 1;          // 无热区时先记 1 分，分值随热区自动汇总
            break;
    }

    examData.questions.push(newQuestion);
    renderQuestions();
    saveExamData();
    
    // 自动滚动到新题目
    setTimeout(() => {
        const newQuestionElement = document.querySelector(`[data-id="${questionId}"]`);
        if (newQuestionElement) {
            newQuestionElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
        }
    }, 100);
}
// 生成快速添加按钮区域的HTML
function generateQuickAddSection() {
    // 统计各题型数量
    const typeCounts = {
        'single_choice': 0,
        'multiple_choice': 0,
        'fill_blank': 0,
        'true_false': 0,
        'matching': 0,
        'sort_question': 0,
        'table_question': 0,
        'short_answer': 0,
        'drag_question': 0
    };
    
    examData.questions.forEach(question => {
        if (typeCounts.hasOwnProperty(question.type)) {
            typeCounts[question.type]++;
        }
    });
    
    return `
        <div class="quick-add-section">
            <div class="quick-add-title">添加新题目</div>
            <div class="quick-add-buttons">
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('single_choice')" data-type="single_choice">
                    <div class="quick-btn-icon">单</div>
                    <span>单选题</span>
                    ${typeCounts.single_choice > 0 ? `<div class="question-count">${typeCounts.single_choice}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('multiple_choice')" data-type="multiple_choice">
                    <div class="quick-btn-icon">多</div>
                    <span>多选题</span>
                    ${typeCounts.multiple_choice > 0 ? `<div class="question-count">${typeCounts.multiple_choice}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('fill_blank')" data-type="fill_blank">
                    <div class="quick-btn-icon">填</div>
                    <span>填空题</span>
                    ${typeCounts.fill_blank > 0 ? `<div class="question-count">${typeCounts.fill_blank}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('true_false')" data-type="true_false">
                    <div class="quick-btn-icon">判</div>
                    <span>判断题</span>
                    ${typeCounts.true_false > 0 ? `<div class="question-count">${typeCounts.true_false}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('matching')" data-type="matching">
                    <div class="quick-btn-icon">连</div>
                    <span>连线题</span>
                    ${typeCounts.matching > 0 ? `<div class="question-count">${typeCounts.matching}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('sort_question')" data-type="sort_question">
                    <div class="quick-btn-icon">排</div>
                    <span>排序题</span>
                    ${typeCounts.sort_question > 0 ? `<div class="question-count">${typeCounts.sort_question}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('table_question')" data-type="table_question">
                    <div class="quick-btn-icon">表</div>
                    <span>表格题</span>
                    ${typeCounts.table_question > 0 ? `<div class="question-count">${typeCounts.table_question}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('short_answer')" data-type="short_answer">
                    <div class="quick-btn-icon">简</div>
                    <span>简答题</span>
                    ${typeCounts.short_answer > 0 ? `<div class="question-count">${typeCounts.short_answer}</div>` : ''}
                </button>
                <button type="button" class="quick-add-btn" onclick="createNewQuestion('drag_question')" data-type="drag_question">
                    <div class="quick-btn-icon">拖</div>
                    <span>拖拽题</span>
                    ${typeCounts.drag_question > 0 ? `<div class="question-count">${typeCounts.drag_question}</div>` : ''}
                </button>
            </div>
        </div>
    `;
}

// 渲染所有题目
function renderQuestions() {
    console.log("开始渲染所有题目");
    const editArea = document.getElementById('editArea');
    syncExamAiSetting();
    
    // 先渲染试卷信息区域
    const examInfoHTML = `
        <div class="exam-info-edit" id="examInfoEdit">
            <input type="text" class="exam-title-edit" id="examTitleEdit" 
                value="${examData.title}" 
                onchange="updateExamTitle(this.value)"
                placeholder="请输入测验标题">
            <span class="exam-info-label">测验描述</span>
            <textarea class="exam-desc-edit" id="examDescEdit" 
                    onchange="updateExamDescription(this.value)"
                    placeholder="请输入测验描述">${examData.description}</textarea>
        </div>
    `;
    
    if (examData.questions.length === 0) {
        // 即使没有题目，也要显示快速添加按钮
        const quickAddHTML = `
            <div class="empty-message">暂无题目，请使用下方快捷按钮添加题目</div>
            ${generateQuickAddSection()}
        `;
        editArea.innerHTML = examInfoHTML + quickAddHTML;
        return;
    }
    
    let questionsHTML = examInfoHTML;
    
    examData.questions.forEach((question, index) => {
        const questionElement = document.createElement('div');
        questionElement.className = 'question-item';
        questionElement.dataset.id = question.id;
        
        // 左侧控制区域 - 整合所有功能
        const leftControlsHTML = `
            <div class="question-controls-new">
                <div class="question-number-badge">${index + 1}</div>
                <div class="question-type-badge">${getQuestionTypeText(question.type)}${question.htmlTemplate ? ' <span class="tpl-badge">模板</span>' : ''}</div>
                
                <!-- 分值控制 -->
                <div class="score-control-compact">
                    <input type="number" class="score-input-compact" id="score-input-${question.id}" value="${question.score}" min="1" max="100"
                           onchange="updateQuestionScore('${question.id}', this.value)"
                           title="${question.type === 'drag_question' ? '分值由各热区自动汇总' : '分值'}" ${question.type === 'drag_question' ? 'readonly' : ''}>
                    <span class="score-label-compact">分</span>
                </div>
                
                <!-- 移动按钮 - 水平排列 -->
                <div class="move-controls-compact">
                    <button type="button" class="action-btn move-btn" onclick="moveQuestionUp('${question.id}')" ${index === 0 ? 'disabled' : ''} title="上移">
                        ⇧
                    </button>
                    <button type="button" class="action-btn move-btn" onclick="moveQuestionDown('${question.id}')" ${index === examData.questions.length - 1 ? 'disabled' : ''} title="下移">
                        ⇩
                    </button>
                </div>
                
                <!-- 操作按钮 - 水平排列 -->
                <div class="question-actions-compact">
                    <button type="button" class="action-btn tpl-btn" onclick="openTplModal('question', '${question.id}')" title="题目 HTML 模板">
                        🧩
                    </button>
                    <button type="button" class="action-btn duplicate-btn" onclick="duplicateQuestion('${question.id}')" title="复制题目">
                        ❏
                    </button>
                    <button type="button" class="action-btn delete-btn" onclick="deleteQuestion('${question.id}')" title="删除题目">
                        ✖
                    </button>
                </div>
            </div>
        `;
        
        // 右侧内容区域 - 移除悬浮工具栏
        let rightContentHTML = `
            <div class="question-content-new">
                <!-- 题目内容编辑器 -->
                <div class="question-editor-container">
                    <div class="rich-text-editor" id="editor-${question.id}"></div>
                </div>
                
                <!-- 题目选项/设置区域 -->
                <div class="question-options-container" id="options-container-${question.id}">
        `;
        
        // 根据题目类型渲染不同内容
        switch(question.type) {
            case 'single_choice':
                rightContentHTML += `
                    <div class="options-list">
                `;
                question.options.forEach((option, optIndex) => {
                    const isCorrect = optIndex === question.answer;
                    const optionData = parseOptionData(option);
                    rightContentHTML += `
                        <div class="option-item-new ${isCorrect ? 'correct-option' : ''}" id="option-${question.id}-${optIndex}">
                            <div class="option-control">
                                <input type="radio" name="correct_${question.id}" ${isCorrect ? 'checked' : ''}
                                       onchange="setQuestionCorrectAnswer('${question.id}', ${optIndex})" class="option-radio">
                                <span class="option-letter">${String.fromCharCode(65 + optIndex)}</span>
                            </div>
                            <div class="option-content-container">
                                <input type="text" class="option-input-new" value="${optionData.text}" 
                                       onchange="updateOptionText('${question.id}', ${optIndex}, this.value)"
                                       placeholder="选项内容">
                                ${optionData.image ? `
                                    <img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-image-preview">
                                ` : ''}
                            </div>
                            <div class="option-controls-right">
                                <button type="button" class="matching-image-btn" onclick="document.getElementById('option-image-input-${question.id}-${optIndex}').click()" title="上传图片">
                                    📷
                                </button>
                                <input type="file" id="option-image-input-${question.id}-${optIndex}" 
                                       style="display: none;" accept="image/*" 
                                       onchange="handleOptionImageUpload('${question.id}', ${optIndex}, this)">
                                ${optionData.image ? `
                                    <button type="button" class="matching-image-btn" onclick="removeOptionImage('${question.id}', ${optIndex})" title="删除图片">
                                        🗑️
                                    </button>
                                ` : ''}
                            </div>
                            <button type="button" class="option-delete-btn" onclick="deleteOption('${question.id}', ${optIndex})" 
                                    ${question.options.length <= 2 ? 'disabled' : ''}>
                                X
                            </button>
                        </div>
                    `;
                });
                rightContentHTML += `
                    </div>
                    <button type="button" class="add-option-btn-new" onclick="addOption('${question.id}')">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor">
                            <path d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z"/>
                        </svg>
                        添加选项
                    </button>
                `;
                break;
                
            case 'multiple_choice':
                rightContentHTML += `
                    <div class="options-list">
                `;
                question.options.forEach((option, optIndex) => {
                    const isCorrect = Array.isArray(question.answer) && question.answer.includes(optIndex);
                    const optionData = parseOptionData(option);
                    rightContentHTML += `
                        <div class="option-item-new ${isCorrect ? 'correct-option' : ''}" id="option-${question.id}-${optIndex}">
                            <div class="option-control">
                                <input type="checkbox" name="correct_${question.id}" ${isCorrect ? 'checked' : ''}
                                       onchange="setMultipleChoiceAnswer('${question.id}', ${optIndex}, this.checked)" class="option-checkbox">
                                <span class="option-letter">${String.fromCharCode(65 + optIndex)}</span>
                            </div>
                            <div class="option-content-container">
                                <input type="text" class="option-input-new" value="${optionData.text}" 
                                       onchange="updateOptionText('${question.id}', ${optIndex}, this.value)"
                                       placeholder="选项内容">
                                ${optionData.image ? `
                                    <img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-image-preview">
                                ` : ''}
                            </div>
                            <div class="option-controls-right">
                                <button type="button" class="matching-image-btn" onclick="document.getElementById('option-image-input-${question.id}-${optIndex}').click()" title="上传图片">
                                    📷
                                </button>
                                <input type="file" id="option-image-input-${question.id}-${optIndex}" 
                                       style="display: none;" accept="image/*" 
                                       onchange="handleOptionImageUpload('${question.id}', ${optIndex}, this)">
                                ${optionData.image ? `
                                    <button type="button" class="matching-image-btn" onclick="removeOptionImage('${question.id}', ${optIndex})" title="删除图片">
                                        🗑️
                                    </button>
                                ` : ''}
                            </div>
                            <button type="button" class="option-delete-btn" onclick="deleteOption('${question.id}', ${optIndex})" 
                                    ${question.options.length <= 2 ? 'disabled' : ''}>
                                X
                            </button>
                        </div>
                    `;
                });
                rightContentHTML += `
                    </div>
                    <button type="button" class="add-option-btn-new" onclick="addOption('${question.id}')">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor">
                            <path d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z"/>
                        </svg>
                        添加选项
                    </button>
                `;
                break;
                
            case 'fill_blank':
                rightContentHTML += `
                    <div class="fill-blank-settings">
                        <div class="fill-blank-answers-grid" id="fill-blank-answers-${question.id}">
                `;
                (question.blanks || []).forEach((blank, index) => {
                    const blankAnswers = getBlankAnswers(blank);
                    rightContentHTML += `
                        <div class="blank-answer-card">
                            <div class="blank-header">
                                <span class="blank-number">${index + 1}</span>
                                <button type="button" class="blank-delete-btn" onclick="deleteFillBlank('${question.id}', ${index})"
                                        ${(question.blanks || []).length <= 1 ? 'disabled' : ''}>
                                    ✖
                                </button>
                            </div>
                            <div class="blank-answer-list">
                    `;
                    blankAnswers.forEach((ans, ansIndex) => {
                        rightContentHTML += `
                                <div class="blank-answer-row">
                                    <input type="text" class="blank-answer-input" value="${escapeHtml(ans)}"
                                           onchange="updateFillBlankAnswer('${question.id}', ${index}, ${ansIndex}, this.value)"
                                           placeholder="${ansIndex === 0 ? '标准答案' : '备选答案（任一答案均可得分）'}">
                                    <button type="button" class="blank-answer-del-btn"
                                            onclick="deleteFillBlankAnswer('${question.id}', ${index}, ${ansIndex})"
                                            ${blankAnswers.length <= 1 ? 'disabled' : ''}
                                            title="删除该答案">✕</button>
                                </div>
                        `;
                    });
                    rightContentHTML += `
                            </div>
                            <button type="button" class="blank-add-answer-btn"
                                    onclick="addFillBlankAnswer('${question.id}', ${index})"
                                    ${blankAnswers.length >= 10 ? 'disabled' : ''}>
                                ＋ 添加答案（${blankAnswers.length}/10）
                            </button>
                        </div>
                    `;
                });
                rightContentHTML += `
                        </div>
                        <button type="button" class="refresh-blanks-btn" onclick="refreshFillBlanks('${question.id}')">
                            <svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor">
                                <path d="M17.65 6.35C16.2 4.9 14.21 4 12 4c-4.42 0-7.99 3.58-7.99 8s3.57 8 7.99 8c3.73 0 6.84-2.55 7.73-6h-2.08c-.82 2.33-3.04 4-5.65 4-3.31 0-6-2.69-6-6s2.69-6 6-6c1.66 0 3.14.69 4.22 1.78L13 11h7V4l-2.35 2.35z"/>
                            </svg>
                            从题目内容刷新空白
                        </button>
                        <div class="fill-blank-tip">
                            💡 在题目内容中使用编辑工具“插入填空符” 标记空白处；每个空可添加多个可接受答案（最多 10 个，同一空内答案不能重复，不同空的标准答案可以相同）。<br>
                            文本/题库导入格式：不同空用 <code>|</code> 分隔，同一空的多个答案用 <code>##</code> 分隔，例如：<code>3##三##Three|5</code>
                        </div>
                    </div>
                `;
                break;
                
            case 'true_false':
                rightContentHTML += `
                    <div class="true-false-options">
                        <div class="tf-option ${question.answer ? 'selected' : ''}" onclick="setQuestionCorrectAnswer('${question.id}', true)">
                            <div class="tf-radio ${question.answer ? 'checked' : ''}"></div>
                            <span class="tf-label">正确</span>
                        </div>
                        <div class="tf-option ${!question.answer ? 'selected' : ''}" onclick="setQuestionCorrectAnswer('${question.id}', false)">
                            <div class="tf-radio ${!question.answer ? 'checked' : ''}"></div>
                            <span class="tf-label">错误</span>
                        </div>
                    </div>
                `;
                break;
                
            case 'matching':
                rightContentHTML += `
                    <div class="form-group">
                        <div class="form-label">连线项目设置</div>
                        <div class="matching-edit-container">
                            <div class="matching-edit-column">
                                <div class="matching-edit-title">左侧项目</div>
                `;
                question.leftItems.forEach((item, index) => {
                    const itemData = parseMatchingItemData(item);
                    rightContentHTML += `
                        <div class="matching-item-input-container">
                            <input type="text" class="matching-item-text-input" 
                                   value="${itemData.text}" 
                                   onchange="updateMatchingItemText('${question.id}', 'left', ${index}, this.value)"
                                   placeholder="项目名称">
                            ${itemData.image ? `
                                <img src="${getImageUrl(itemData.image)}" alt="预览" class="matching-item-image-preview">
                            ` : ''}
                            <div class="matching-item-controls">
                                <button type="button" class="matching-image-btn" onclick="document.getElementById('image-input-left-${question.id}-${index}').click()" title="上传图片">
                                    📷
                                </button>
                                <input type="file" id="image-input-left-${question.id}-${index}" 
                                       style="display: none;" accept="image/*" 
                                       onchange="handleImageUpload('${question.id}', 'left', ${index}, this)">
                                ${itemData.image ? `
                                    <button type="button" class="matching-image-btn" onclick="removeMatchingItemImage('${question.id}', 'left', ${index})" title="删除图片">
                                        🗑️
                                    </button>
                                ` : ''}
                                <button type="button" class="delete-matching-item-btn" onclick="deleteMatchingItem('${question.id}', 'left', ${index})" ${question.leftItems.length <= 2 ? 'disabled' : ''} title="删除项目">✖</button>
                            </div>
                        </div>
                    `;
                });
                rightContentHTML += `
                                <button type="button" class="add-option-btn" onclick="addMatchingItem('${question.id}', 'left')">
                                    <span>+ 添加左侧项目</span>
                                </button>
                            </div>
                            <div class="matching-edit-column">
                                <div class="matching-edit-title">右侧项目</div>
                `;
                question.rightItems.forEach((item, index) => {
                    const itemData = parseMatchingItemData(item);
                    rightContentHTML += `
                        <div class="matching-item-input-container">
                            <input type="text" class="matching-item-text-input" 
                                   value="${itemData.text}" 
                                   onchange="updateMatchingItemText('${question.id}', 'right', ${index}, this.value)"
                                   placeholder="项目名称">
                            ${itemData.image ? `
                                <img src="${getImageUrl(itemData.image)}" alt="预览" class="matching-item-image-preview">
                            ` : ''}
                            <div class="matching-item-controls">
                                <button type="button" class="matching-image-btn" onclick="document.getElementById('image-input-right-${question.id}-${index}').click()" title="上传图片">
                                    📷
                                </button>
                                <input type="file" id="image-input-right-${question.id}-${index}" 
                                       style="display: none;" accept="image/*" 
                                       onchange="handleImageUpload('${question.id}', 'right', ${index}, this)">
                                ${itemData.image ? `
                                    <button type="button" class="matching-image-btn" onclick="removeMatchingItemImage('${question.id}', 'right', ${index})" title="删除图片">
                                        🗑️
                                    </button>
                                ` : ''}
                                <button type="button" class="delete-matching-item-btn" onclick="deleteMatchingItem('${question.id}', 'right', ${index})" ${question.rightItems.length <= 2 ? 'disabled' : ''} title="删除项目">✖</button>
                            </div>
                        </div>
                    `;
                });
                rightContentHTML += `
                                <button type="button" class="add-option-btn" onclick="addMatchingItem('${question.id}', 'right')">
                                    <span>+ 添加右侧项目</span>
                                </button>
                            </div>
                        </div>
                    </div>
                `;
                break;
                
            case 'sort_question':
                rightContentHTML += `
                    <div class="form-group">
                        <div class="form-label">排序项目设置</div>
                        <div class="sort-items-container" id="sort-items-${question.id}">
                `;
                question.items.forEach((item, index) => {
                    rightContentHTML += `
                        <div class="sort-item-input-container">
                            <span class="sort-item-index">${index + 1}</span>
                            <input type="text" class="sort-item-input" value="${item}" 
                                   onchange="updateSortItem('${question.id}', ${index}, this.value)"
                                   placeholder="排序项目内容">
                            <button type="button" class="delete-sort-item-btn" onclick="deleteSortItem('${question.id}', ${index})" 
                                    ${question.items.length <= 2 ? 'disabled' : ''} title="删除项目">✖</button>
                        </div>
                    `;
                });
                rightContentHTML += `
                        </div>
                        <button type="button" class="add-option-btn" onclick="addSortItem('${question.id}')">
                            <span>+ 添加排序项目</span>
                        </button>
                        <div class="form-group" style="margin-top: 15px;">
                            <div class="form-label">正确顺序预览</div>
                            <div class="sort-preview" id="sort-preview-${question.id}">
                                ${question.items.map((item, idx) => `<span class="sort-preview-item">${idx + 1}. ${item}</span>`).join('')}
                            </div>
                        </div>
                    </div>
                `;
                break;
                
            case 'table_question':
                rightContentHTML += `
                    <div class="form-group">
                        <div class="form-label">表格设置</div>
                        <div class="table-editor-container">
                            <table class="table-editor" id="table-editor-${question.id}">
                                <thead>
                                    <tr>
                `;
                question.tableData.headers.forEach((header, index) => {
                    rightContentHTML += `
                        <th>
                            <div class="table-header-container">
                                <input type="text" class="table-header-input" value="${header}"
                                       onchange="updateTableHeader('${question.id}', ${index}, this.value)"
                                       placeholder="列标题">
                                ${index > 0 ? `
                                    <button type="button" class="delete-table-col-btn" onclick="deleteTableColumn('${question.id}', ${index})" title="删除列">
                                        <svg width="12" height="12" viewBox="0 0 24 24" fill="currentColor">
                                            <path d="M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z"/>
                                        </svg>
                                    </button>
                                ` : ''}
                            </div>
                        </th>
                    `;
                });
                rightContentHTML += `
                                        <th class="table-actions">
                                            <button type="button" class="add-table-col-btn" onclick="addTableColumn('${question.id}')">+列</button>
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                `;
                question.tableData.rows.forEach((row, rowIndex) => {
                    rightContentHTML += `<tr>`;
                    row.forEach((cell, colIndex) => {
                        const isAnswerCell = question.answer[`${rowIndex},${colIndex}`] !== undefined;
                        rightContentHTML += `
                            <td>
                                ${colIndex === 0 ? `
                                    <!-- 第一列：行标题，不能设为答题区 -->
                                    <input type="text" class="table-cell-input" 
                                           value="${cell}"
                                           onchange="updateTableCell('${question.id}', ${rowIndex}, ${colIndex}, this.value)"
                                           placeholder="行标题">
                                ` : `
                                    <!-- 其他列：可设为答题区的单元格 -->
                                    <div class="table-cell-container ${isAnswerCell ? 'answer-cell-container' : ''}">
                                        ${isAnswerCell ? `
                                            <!-- 答题区域：只显示标准答案设置 -->
                                            <input type="text" class="table-answer-input" 
                                                   value="${question.answer[`${rowIndex},${colIndex}`] || ''}"
                                                   onchange="updateTableAnswer('${question.id}', ${rowIndex}, ${colIndex}, this.value)"
                                                   placeholder="请输入标准答案">
                                        ` : `
                                            <!-- 普通内容区域 -->
                                            <input type="text" class="table-cell-input" 
                                                   value="${cell}"
                                                   onchange="updateTableCell('${question.id}', ${rowIndex}, ${colIndex}, this.value)"
                                                   placeholder="内容">
                                        `}
                                        
                                        <div class="table-cell-controls">
                                            <label class="table-answer-checkbox">
                                                <input type="checkbox" ${isAnswerCell ? 'checked' : ''}
                                                       onchange="toggleTableAnswer('${question.id}', ${rowIndex}, ${colIndex}, this.checked)">
                                                <span>${isAnswerCell ? '取消答题区' : '设为答题区'}</span>
                                            </label>
                                        </div>
                                    </div>
                                `}
                            </td>
                        `;
                    });
                    rightContentHTML += `
                        <td class="table-actions">
                            <button type="button" class="delete-table-row-btn" onclick="deleteTableRow('${question.id}', ${rowIndex})"
                                    ${question.tableData.rows.length <= 1 ? 'disabled' : ''}>✖</button>
                        </td>
                    </tr>`;
                });
                rightContentHTML += `
                                </tbody>
                            </table>
                            <button type="button" class="add-option-btn" onclick="addTableRow('${question.id}')">
                                <span>+ 添加行</span>
                            </button>
                        </div>
                    </div>
                `;
                break;
                
            case 'short_answer':
                rightContentHTML += `
                    <div class="short-answer-settings">
                        <div class="form-group">
                            <div class="form-label">参考答案</div>
                            <textarea class="short-answer-input" 
                                      onchange="updateShortAnswer('${question.id}', this.value)"
                                      placeholder="请输入参考答案..."
                                      rows="4">${question.answer || ''}</textarea>
                        </div>
                        <div class="form-group">
                            <div class="form-label">关键词设置 <span class="form-hint">（用于自动评分，用空格分隔）</span></div>
                            <input type="text" class="keywords-input" 
                                   value="${(question.keywords || []).join(' ')}"
                                   onchange="updateShortAnswerKeywords('${question.id}', this.value)"
                                   placeholder="例如：计算机 网络 协议 TCP IP">
                        </div>
                        <div class="form-group">
                            <div class="form-label">匹配阈值 <span class="form-hint">（包含多少比例关键词算正确）</span></div>
                            <div class="threshold-control">
                                <input type="range" class="threshold-slider" 
                                       min="30" max="100" step="10"
                                       value="${question.keywordThreshold || 60}"
                                       onchange="updateKeywordThreshold('${question.id}', this.value)"
                                       oninput="updateThresholdDisplay('${question.id}', this.value)">
                                <span class="threshold-value" id="threshold-${question.id}">${question.keywordThreshold || 60}%</span>
                            </div>
                        </div>
                        <div class="auto-score-preview">
                            <div class="form-label">自动评分预览</div>
                            <div class="score-example">
                                <small>学生答案包含 <strong>${question.keywordThreshold || 60}%</strong> 以上关键词将获得满分</small>
                            </div>
                        </div>
                    </div>
                `;
                break;

            case 'drag_question':
                rightContentHTML += renderDragEditor(question);
                break;
        }
        
        rightContentHTML += `</div>`;
        
        questionElement.innerHTML = leftControlsHTML + rightContentHTML;
        questionsHTML += questionElement.outerHTML;
    });
    
    // 添加快速添加按钮
    questionsHTML += generateQuickAddSection();
    
    editArea.innerHTML = questionsHTML;
    
    // 初始化所有富文本编辑器
    initAllRichTextEditors();
    
    // 初始化拖拽题画布（画热区 / 拖动 / 缩放）
    hideDragZoom(); // 整屏重绘后旧触发元素已移除，先收起原图预览
    examData.questions.forEach(function (q) {
        if (q.type === 'drag_question') {
            initDragCanvas(q.id);
        }
    });
    
}

// ============================================================
// 拖拽题：编辑端（目标图 / 画布绘制热区 / 拖动 / 缩放 / 素材池 / 热区配置）
// 数据模型：
//   question.targetImage  目标图（服务端文件名）
//   question.hotspots[]   { id, x, y, width, height, score, answer }  坐标为百分比
//   question.dragItems[]  { id, type:'image'|'text', value }
//   question.randomOrder  答题时是否打乱素材顺序
// 热区的 answer 存素材的 value（图片为文件名，文字为文本本身）
// ============================================================

// 当前展开的素材拾取面板，key 为 "题目id|热区id"，空串表示全部收起
// 放在函数外，便于局部重绘 refreshDragEditor 后保持展开状态
var openDragPickerKey = '';
// 目标图显示缩放比例记录在题目的 dragTargetScale 字段上，随试卷 JSON 一起保存，
// 预览页（preview.aspx）读的是同一份数据，看到的大小与编辑端一致。
// 字段不存在 = 「适应宽度」：各端按自己的容器宽自适应（小图 1:1、大图缩到容器宽）。
// 热区坐标为百分比，缩放不影响作答与判分。

// 渲染拖拽题编辑区（外层容器）
function renderDragEditor(question) {
    return '<div class="drag-editor" id="drag-editor-' + question.id + '">' +
        renderDragEditorInner(question) + '</div>';
}

// 渲染拖拽题编辑区内容
function renderDragEditorInner(question) {
    var hasImage = !!question.targetImage;
    var html = '';

    // 目标图上传栏
    html += '<div class="drag-target-bar">' +
        '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="document.getElementById(\'drag-target-input-' + question.id + '\').click()">' +
        (hasImage ? '更换目标图' : '上传目标图') + '</button>' +
        '<input type="file" id="drag-target-input-' + question.id + '" style="display:none;" accept="image/*" onchange="uploadDragTargetImage(\'' + question.id + '\', this)">' +
        (hasImage ? '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="removeDragTargetImage(\'' + question.id + '\')">删除目标图</button>' +
            '<span class="drag-target-name">' + escapeHtml(question.targetImage) + '</span>' :
            '<span class="drag-target-name">未上传。上传后可在图上按住鼠标拖拽绘制热区</span>') +
        '</div>';

    // 缩放工具条：未上传目标图时不显示
    if (hasImage) {
        html += '<div class="drag-zoom-bar">' +
            '<span class="drag-zoom-hint">图片大小</span>' +
            '<button type="button" class="drag-zoom-btn" title="缩小" onclick="stepDragCanvasZoom(\'' + question.id + '\', -1)">−</button>' +
            '<span class="drag-zoom-val" id="drag-zoom-val-' + question.id + '">100%</span>' +
            '<button type="button" class="drag-zoom-btn" title="放大" onclick="stepDragCanvasZoom(\'' + question.id + '\', 1)">＋</button>' +
            '<button type="button" class="drag-zoom-btn" onclick="fitDragCanvasZoom(\'' + question.id + '\')">适应宽度</button>' +
            '<button type="button" class="drag-zoom-btn" onclick="resetDragCanvasZoom(\'' + question.id + '\')">原图大小</button>' +
            '</div>';
    }

    // 画布
    html += '<div class="drag-canvas-wrap" id="drag-canvas-wrap-' + question.id + '"><div class="drag-canvas" id="drag-canvas-' + question.id + '">' +
        renderDragCanvasInner(question) + '</div></div>';

    // 素材池
    html += renderDragSourcePool(question);

    // 热区配置列表
    html += renderDragHotspotRows(question);

    return html;
}

// 渲染画布内容（目标图 + 热区覆盖层）
function renderDragCanvasInner(question) {
    if (!question.targetImage) {
        return '<div class="drag-canvas-empty">请先上传目标图，然后在图上拖拽绘制热区</div>';
    }
    var html = '<img class="drag-canvas-img" src="' + getImageUrl(question.targetImage) + '" alt="目标图">';
    (question.hotspots || []).forEach(function (h, index) {
        var item = findDragItem(question, h.answer);
        var label = item ? getDragItemLabel(item) : '未设置答案';
        html += '<div class="drag-hotspot-overlay" data-hotspot-id="' + h.id + '"' +
            ' style="left:' + h.x + '%;top:' + h.y + '%;width:' + h.width + '%;height:' + h.height + '%;">' +
            '<span class="drag-hotspot-num">' + (index + 1) + '</span>' +
            '<span class="drag-hotspot-answer">' + escapeHtml(label) + '</span>' +
            '<button type="button" class="drag-hotspot-del" title="删除热区">×</button>' +
            '<span class="drag-hotspot-handle" title="拖拽缩放"></span>' +
            '</div>';
    });
    return html;
}

// 悬停放大预览：把素材信息挂到元素属性上，由浮层统一显示原图
// 不直接输出 <img>，避免每个缩略图都重复渲染一份原图 DOM
function dragZoomAttrs(item) {
    if (!item || !item.value) { return ''; }
    return ' data-zoom-type="' + item.type + '" data-zoom-value="' + escapeHtml(item.value) + '"';
}

// 取（或创建）挂在 body 上的原图预览浮层
// 挂在 body 是为了绕开题目卡片的 overflow: hidden，否则放大图会被裁掉
function ensureDragZoomLayer() {
    var layer = document.getElementById('dragZoomLayer');
    if (!layer) {
        layer = document.createElement('div');
        layer.id = 'dragZoomLayer';
        layer.className = 'drag-zoom-layer';
        document.body.appendChild(layer);
        // 滚动时直接收起，避免浮层停留在旧位置（捕获阶段可监听内部滚动容器）
        window.addEventListener('scroll', hideDragZoom, true);
    }
    return layer;
}

// 鼠标移入带 data-zoom-value 的元素时显示原图
function showDragZoom(trigger) {
    var value = trigger.getAttribute('data-zoom-value');
    if (!value) { return; }
    var layer = ensureDragZoomLayer();
    layer.innerHTML = (trigger.getAttribute('data-zoom-type') === 'image')
        ? '<img src="' + getImageUrl(value) + '" alt="原图预览">'
        : '<span class="drag-zoom-text">' + escapeHtml(value) + '</span>';
    layer.classList.add('show');
    positionDragZoom(layer, trigger);
}

// 默认显示在触发元素上方，上方空间不足时翻到下方，并保证不超出视口
function positionDragZoom(layer, trigger) {
    var rect = trigger.getBoundingClientRect();
    var size = layer.getBoundingClientRect();
    var top = rect.top - size.height - 8;
    if (top < 8) { top = rect.bottom + 8; }
    var left = rect.left + rect.width / 2 - size.width / 2;
    left = Math.max(8, Math.min(window.innerWidth - size.width - 8, left));
    layer.style.top = top + 'px';
    layer.style.left = left + 'px';
}

function hideDragZoom() {
    var layer = document.getElementById('dragZoomLayer');
    if (layer) { layer.classList.remove('show'); }
}

// 为编辑区内所有带 data-zoom-value 的元素绑定悬停预览
// 局部重绘后会再次调用，用 dataset 标记防止重复绑定
function bindDragZooms(root) {
    if (!root) { return; }
    var triggers = root.querySelectorAll('[data-zoom-value]');
    Array.prototype.forEach.call(triggers, function (el) {
        if (el.dataset.zoomBound === '1') { return; }
        el.dataset.zoomBound = '1';
        el.addEventListener('mouseenter', function () { showDragZoom(el); });
        el.addEventListener('mouseleave', hideDragZoom);
    });
}

// 渲染可拖拽素材池
function renderDragSourcePool(question) {
    var html = '<div class="drag-source-section">' +
        '<div class="drag-source-head">' +
        '<span class="drag-source-title">可拖拽素材</span>' +
        '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="document.getElementById(\'drag-item-input-' + question.id + '\').click()">添加图片素材</button>' +
        '<input type="file" id="drag-item-input-' + question.id + '" style="display:none;" accept="image/*" onchange="addDragItemImage(\'' + question.id + '\', this)">' +
        '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="addDragItemText(\'' + question.id + '\')">添加文字素材</button>' +
        '<label><input type="checkbox" ' + (question.randomOrder !== false ? 'checked' : '') +
        ' onchange="toggleDragRandomOrder(\'' + question.id + '\', this.checked)"> 答题时打乱顺序</label>' +
        '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="previewDragShuffle(\'' + question.id + '\')">预览打乱效果</button>' +
        '</div>';

    // 打乱顺序预览容器（点击按钮后展示学生看到的顺序，可反复点击重新打乱）
    html += '<div class="drag-shuffle-preview" id="drag-shuffle-preview-' + question.id + '"></div>';

    if (!question.dragItems || question.dragItems.length === 0) {
        html += '<div class="drag-source-empty">暂无素材，请添加图片或文字标签</div>';
    } else {
        html += '<div class="drag-source-pool">';
        question.dragItems.forEach(function (item, itemIndex) {
            // 序号徽标与下方热区下拉里的"素材N"对应
            html += '<div class="drag-source-item"' + dragZoomAttrs(item) + '>' +
                '<span class="drag-source-no">' + (itemIndex + 1) + '</span>' +
                (item.type === 'image'
                    ? '<img src="' + getImageUrl(item.value) + '" alt="素材">'
                    : '<span>' + escapeHtml(item.value) + '</span>') +
                '<button type="button" class="drag-source-del" title="删除素材" onclick="removeDragItem(\'' + question.id + '\', \'' + item.id + '\')">×</button>' +
                '</div>';
        });
        html += '</div>';
    }

    html += '</div>';
    return html;
}

// 渲染热区配置列表（答案 + 分值）
function renderDragHotspotRows(question) {
    var hotspots = question.hotspots || [];
    var html = '<div class="drag-hotspot-list">' +
        '<div class="drag-source-head">' +
        '<span class="drag-source-title">热区设置（' + hotspots.length + ' 个，合计 ' + question.score + ' 分）</span>' +
        '<button type="button" class="bank-btn bank-btn-secondary drag-target-btn" onclick="addDragHotspot(\'' + question.id + '\')">添加默认热区</button>' +
        '</div>';

    if (hotspots.length === 0) {
        html += '<div class="drag-source-empty">在目标图上按住鼠标拖拽即可绘制热区</div>';
    } else {
        hotspots.forEach(function (h, index) {
            // 选项带"素材N"序号，与上方素材池的序号徽标一一对应
            var options = '<option value="">（未设置正确答案）</option>';
            var chosen = findDragItem(question, h.answer);
            (question.dragItems || []).forEach(function (item, itemIndex) {
                var label = '素材' + (itemIndex + 1) + '：' +
                    (item.type === 'image'
                        ? (item.value || '').replace(/^.*[\\/]/, '')
                        : item.value);
                options += '<option value="' + escapeHtml(item.value) + '"' +
                    (item.value === h.answer ? ' selected' : '') + '>' +
                    escapeHtml(label) + '</option>';
            });
            // 答案缩略图：点击展开素材拾取面板，点选素材即设为答案
            var thumb = '<button type="button" class="drag-row-thumb' + (chosen ? '' : ' drag-row-thumb-empty') + '"' +
                dragZoomAttrs(chosen) +
                ' title="点击选择答案素材" onclick="toggleDragItemPicker(\'' + question.id + '\', \'' + h.id + '\')">' +
                (chosen
                    ? (chosen.type === 'image'
                        ? '<img src="' + getImageUrl(chosen.value) + '" alt="答案素材">'
                        : '<span class="drag-row-thumb-text">' + escapeHtml(chosen.value) + '</span>')
                    : '?') +
                '</button>';

            // 素材拾取面板：缩略图网格，点击任一项直接设为该热区答案
            var picker = '';
            if (openDragPickerKey === (question.id + '|' + h.id)) {
                picker = '<div class="drag-item-picker">';
                if (!question.dragItems || question.dragItems.length === 0) {
                    picker += '<span class="drag-source-empty">暂无素材，请先添加图片或文字标签</span>';
                } else {
                    question.dragItems.forEach(function (item, itemIndex) {
                        // 用下标传参，避免文字素材里的引号破坏内联事件
                        picker += '<button type="button" class="drag-item-picker-opt' +
                            (item.value === h.answer ? ' selected' : '') + '"' +
                            dragZoomAttrs(item) +
                            ' title="设为该热区答案"' +
                            ' onclick="setHotspotAnswerFromPicker(\'' + question.id + '\', \'' + h.id + '\', ' + itemIndex + ')">' +
                            '<span class="drag-source-no">' + (itemIndex + 1) + '</span>' +
                            (item.type === 'image'
                                ? '<img src="' + getImageUrl(item.value) + '" alt="素材">'
                                : '<span class="drag-item-picker-text">' + escapeHtml(item.value) + '</span>') +
                            '</button>';
                    });
                }
                picker += '</div>';
            }

            html += '<div class="drag-hotspot-row" data-hotspot-id="' + h.id + '">' +
                '<span class="drag-hotspot-row-no">' + (index + 1) + '</span>' +
                '<select onchange="updateHotspotField(\'' + question.id + '\', \'' + h.id + '\', \'answer\', this.value)">' + options + '</select>' +
                thumb +
                '<input type="number" min="1" max="100" value="' + (h.score || 1) + '" title="该热区分值"' +
                ' onchange="updateHotspotField(\'' + question.id + '\', \'' + h.id + '\', \'score\', this.value)">' +
                '<span class="drag-target-name">分</span>' +
                '<button type="button" class="drag-row-del" title="删除热区" onclick="deleteDragHotspot(\'' + question.id + '\', \'' + h.id + '\')">×</button>' +
                picker +
                '</div>';
        });
    }

    html += '</div>';
    return html;
}

// 初始化拖拽题画布：绘制 / 拖动 / 缩放热区
function initDragCanvas(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    // 悬停放大预览的绑定放在最前，未上传目标图时素材池也要能放大查看
    bindDragZooms(document.getElementById('drag-editor-' + questionId));
    var canvas = document.getElementById('drag-canvas-' + questionId);
    if (!question || !canvas || !question.targetImage) { return; }
    // 先按记录的比例（或适应宽度）设置画布宽度，保证图片按原图比例显示
    applyDragCanvasZoom(questionId);

    // 把鼠标位置换算成画布内百分比坐标
    function pointOf(e) {
        var rect = canvas.getBoundingClientRect();
        if (rect.width <= 0 || rect.height <= 0) { return { x: 0, y: 0 }; }
        return {
            x: clampDragPercent(((e.clientX - rect.left) / rect.width) * 100),
            y: clampDragPercent(((e.clientY - rect.top) / rect.height) * 100)
        };
    }

    // 画布空白处按下：拖拽绘制新热区
    canvas.onmousedown = function (e) {
        if (e.button !== 0) { return; }
        if (closestByClass(e.target, 'drag-hotspot-overlay', canvas)) { return; }
        e.preventDefault();
        setActiveDragHotspot(questionId, null);

        var start = pointOf(e);
        var ghost = document.createElement('div');
        ghost.className = 'drag-hotspot-overlay';
        ghost.style.left = start.x + '%';
        ghost.style.top = start.y + '%';
        ghost.style.width = '0%';
        ghost.style.height = '0%';
        canvas.appendChild(ghost);

        function onMove(ev) {
            var p = pointOf(ev);
            ghost.style.left = Math.min(start.x, p.x) + '%';
            ghost.style.top = Math.min(start.y, p.y) + '%';
            ghost.style.width = Math.abs(p.x - start.x) + '%';
            ghost.style.height = Math.abs(p.y - start.y) + '%';
        }
        function onUp(ev) {
            document.removeEventListener('mousemove', onMove);
            document.removeEventListener('mouseup', onUp);
            var p = pointOf(ev);
            var x = Math.min(start.x, p.x);
            var y = Math.min(start.y, p.y);
            var w = Math.abs(p.x - start.x);
            var h = Math.abs(p.y - start.y);
            ghost.remove(); // 过小的误触直接丢弃
            if (w < 3 || h < 3) { return; }
            question.hotspots = question.hotspots || [];
            question.hotspots.push({
                id: 'hs_' + Date.now() + '_' + Math.floor(Math.random() * 1000),
                x: round1(x), y: round1(y), width: round1(w), height: round1(h),
                score: 1, answer: ''
            });
            syncDragQuestionScore(question);
            saveExamData();
            refreshDragEditor(questionId);
        }
        document.addEventListener('mousemove', onMove);
        document.addEventListener('mouseup', onUp);
    };

    // 热区：选中 / 拖动 / 缩放
    canvas.querySelectorAll('.drag-hotspot-overlay').forEach(function (overlay) {
        var hotspot = (question.hotspots || []).find(function (h) { return h.id === overlay.dataset.hotspotId; });
        if (!hotspot) { return; }

        overlay.onmousedown = function (e) {
            if (e.button !== 0) { return; }
            if (closestByClass(e.target, 'drag-hotspot-del', overlay)) { return; } // 删除按钮交给 click 处理
            e.preventDefault();
            e.stopPropagation();
            setActiveDragHotspot(questionId, hotspot.id);

            var resizing = !!closestByClass(e.target, 'drag-hotspot-handle', overlay);
            var start = pointOf(e);
            var origin = { x: hotspot.x, y: hotspot.y, width: hotspot.width, height: hotspot.height };
            var moved = false;

            function onMove(ev) {
                var p = pointOf(ev);
                var dx = p.x - start.x;
                var dy = p.y - start.y;
                if (Math.abs(dx) > 0.2 || Math.abs(dy) > 0.2) { moved = true; }
                if (resizing) {
                    hotspot.width = round1(Math.max(3, Math.min(100 - origin.x, origin.width + dx)));
                    hotspot.height = round1(Math.max(3, Math.min(100 - origin.y, origin.height + dy)));
                } else {
                    hotspot.x = round1(Math.max(0, Math.min(100 - origin.width, origin.x + dx)));
                    hotspot.y = round1(Math.max(0, Math.min(100 - origin.height, origin.y + dy)));
                }
                overlay.style.left = hotspot.x + '%';
                overlay.style.top = hotspot.y + '%';
                overlay.style.width = hotspot.width + '%';
                overlay.style.height = hotspot.height + '%';
            }
            function onUp() {
                document.removeEventListener('mousemove', onMove);
                document.removeEventListener('mouseup', onUp);
                if (!moved) { return; }
                syncDragQuestionScore(question);
                saveExamData();
                refreshDragEditor(questionId);
            }
            document.addEventListener('mousemove', onMove);
            document.addEventListener('mouseup', onUp);
        };

        var delBtn = overlay.querySelector('.drag-hotspot-del');
        if (delBtn) {
            delBtn.onclick = function (e) {
                e.preventDefault();
                e.stopPropagation();
                deleteDragHotspot(questionId, hotspot.id);
            };
        }
    });
}

// 读取题目上记录的显示比例；返回 null 表示「适应宽度」
function dragQuestionScale(questionId) {
    var q = examData.questions.find(function (x) { return x.id === questionId; });
    return (q && typeof q.dragTargetScale === 'number') ? q.dragTargetScale : null;
}

// 写入题目上的显示比例：null 表示清除记录（回到「适应宽度」）
function setDragQuestionScale(questionId, scale) {
    var q = examData.questions.find(function (x) { return x.id === questionId; });
    if (!q) { return; }
    if (scale == null) { delete q.dragTargetScale; }
    else { q.dragTargetScale = Math.round(Math.max(0.1, Math.min(3, scale)) * 100) / 100; }
    saveExamData();
    applyDragCanvasZoom(questionId);
}

// 应用目标图缩放：画布宽度 = 原图宽 × 比例（未记录比例时按「适应宽度」自动算）
// 图片未解码完成时挂 onload 再算一次；热区全部是百分比定位，缩放后无需迁移数据
function applyDragCanvasZoom(questionId) {
    var canvas = document.getElementById('drag-canvas-' + questionId);
    var wrap = document.getElementById('drag-canvas-wrap-' + questionId);
    if (!canvas || !wrap) { return; }
    var img = canvas.querySelector('.drag-canvas-img');
    if (!img) { return; }
    if (!img.complete || !img.naturalWidth) {
        img.onload = function () { applyDragCanvasZoom(questionId); };
        return;
    }
    var scale = dragQuestionScale(questionId);
    if (scale == null) {
        var avail = wrap.clientWidth;
        // 小图保持 1:1（原图大小），大图缩到容器宽度
        scale = avail > 0 ? Math.min(1, avail / img.naturalWidth) : 1;
    }
    // 向下取整，避免取整后比容器宽 1px 而出现多余滚动条
    canvas.style.width = Math.floor(img.naturalWidth * scale) + 'px';
    var val = document.getElementById('drag-zoom-val-' + questionId);
    if (val) { val.textContent = Math.round(scale * 100) + '%'; }
}

// 读取当前生效的缩放比例（未记录时按适应宽度换算）
function currentDragCanvasScale(questionId) {
    var recorded = dragQuestionScale(questionId);
    if (recorded != null) { return recorded; }
    var canvas = document.getElementById('drag-canvas-' + questionId);
    var wrap = document.getElementById('drag-canvas-wrap-' + questionId);
    var img = canvas ? canvas.querySelector('.drag-canvas-img') : null;
    if (!img || !img.naturalWidth || !wrap || wrap.clientWidth <= 0) { return null; }
    return Math.min(1, wrap.clientWidth / img.naturalWidth);
}

// 按 10% 步进缩放，限制在 10%~300%
function stepDragCanvasZoom(questionId, step) {
    var current = currentDragCanvasScale(questionId);
    if (current == null) { return; }
    setDragQuestionScale(questionId, current + step * 0.1);
}

// 适应宽度：清掉记录，回到自动计算
function fitDragCanvasZoom(questionId) {
    setDragQuestionScale(questionId, null);
}

// 原图大小：100%
function resetDragCanvasZoom(questionId) {
    setDragQuestionScale(questionId, 1);
}

// 窗口尺寸变化时，只重算处于「适应宽度」状态的画布
window.addEventListener('resize', function () {
    var canvases = document.querySelectorAll('.drag-canvas');
    for (var i = 0; i < canvases.length; i++) {
        var qid = canvases[i].id.replace('drag-canvas-', '');
        if (dragQuestionScale(qid) == null) { applyDragCanvasZoom(qid); }
    }
    document.querySelectorAll('.drag-play[data-drag-qid]').forEach(function (area) {
        if (!parseFloat(area.dataset.dragScale)) { applyDragPlayScale(area); }
    });
});

// 高亮当前选中的热区（画布覆盖层 + 右侧配置行）
function setActiveDragHotspot(questionId, hotspotId) {
    var canvas = document.getElementById('drag-canvas-' + questionId);
    if (canvas) {
        canvas.querySelectorAll('.drag-hotspot-overlay').forEach(function (overlay) {
            overlay.classList.toggle('active', !!hotspotId && overlay.dataset.hotspotId === hotspotId);
        });
    }
    var editor = document.getElementById('drag-editor-' + questionId);
    if (editor) {
        editor.querySelectorAll('.drag-hotspot-row').forEach(function (row) {
            row.style.background = (hotspotId && row.dataset.hotspotId === hotspotId) ? '#eef2ff' : '';
        });
    }
}

// 手动添加一个默认热区（不想绘制时的快捷方式）
function addDragHotspot(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    if (!question.targetImage) { alert('请先上传目标图'); return; }
    question.hotspots = question.hotspots || [];
    question.hotspots.push({
        id: 'hs_' + Date.now() + '_' + Math.floor(Math.random() * 1000),
        x: 30, y: 30, width: 20, height: 15, score: 1, answer: ''
    });
    syncDragQuestionScore(question);
    saveExamData();
    refreshDragEditor(questionId);
}

// 修改热区字段（answer / score）
function updateHotspotField(questionId, hotspotId, field, value) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    var hotspot = (question.hotspots || []).find(function (h) { return h.id === hotspotId; });
    if (!hotspot) { return; }

    if (field === 'score') {
        var s = parseInt(value, 10);
        hotspot.score = (!isNaN(s) && s > 0) ? s : 1;
        syncDragQuestionScore(question);
    } else {
        hotspot.answer = value || '';
    }
    saveExamData();
    refreshDragEditor(questionId);
}

// 展开 / 收起某个热区的素材拾取面板
function toggleDragItemPicker(questionId, hotspotId) {
    var key = questionId + '|' + hotspotId;
    openDragPickerKey = (openDragPickerKey === key) ? '' : key;
    refreshDragEditor(questionId);
}

// 点选素材直接设为该热区答案（index 为素材在 dragItems 中的下标）
function setHotspotAnswerFromPicker(questionId, hotspotId, index) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    var item = question && (question.dragItems || [])[index];
    if (!item) { return; }
    openDragPickerKey = ''; // 选完自动收起
    updateHotspotField(questionId, hotspotId, 'answer', item.value);
}

// 删除热区
function deleteDragHotspot(questionId, hotspotId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    question.hotspots = (question.hotspots || []).filter(function (h) { return h.id !== hotspotId; });
    syncDragQuestionScore(question);
    saveExamData();
    refreshDragEditor(questionId);
}

// 局部重绘拖拽题编辑区（避免整屏 renderQuestions 丢失滚动与焦点）
function refreshDragEditor(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    var editor = document.getElementById('drag-editor-' + questionId);
    if (!question || !editor) { return; }
    hideDragZoom(); // 重建 DOM 前先收起原图预览，避免浮层残留在旧位置
    editor.innerHTML = renderDragEditorInner(question);
    initDragCanvas(questionId);
}

// 把各热区分值汇总为题目总分（拖拽题的分值输入框只读）
function syncDragQuestionScore(question) {
    var total = 0;
    (question.hotspots || []).forEach(function (h) {
        var s = parseInt(h.score, 10);
        if (!isNaN(s) && s > 0) { total += s; }
    });
    if (total <= 0) { total = 1; }
    question.score = total;
    var input = document.getElementById('score-input-' + question.id);
    if (input) { input.value = total; }
}

// 上传目标图
function uploadDragTargetImage(questionId, input) {
    var file = input && input.files ? input.files[0] : null;
    if (!file) { return; }
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    uploadImage(file,
        function (fileName) {
            question.targetImage = fileName;
            delete question.dragTargetScale; // 换图后回到「适应宽度」，避免沿用旧图的比例
            saveExamData();
            refreshDragEditor(questionId);
        },
        function (error) { alert('目标图上传失败：' + error); }
    );
    input.value = '';
}

// 删除目标图（连同热区一起清空）
function removeDragTargetImage(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    if ((question.hotspots || []).length > 0 && !confirm('删除目标图将同时清空已有热区，确定继续？')) { return; }
    question.targetImage = '';
    question.hotspots = [];
    delete question.dragTargetScale; // 清掉缩放记录，重新上传时从「适应宽度」开始
    syncDragQuestionScore(question);
    saveExamData();
    refreshDragEditor(questionId);
}

// 添加图片素材
function addDragItemImage(questionId, input) {
    var file = input && input.files ? input.files[0] : null;
    if (!file) { return; }
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    uploadImage(file,
        function (fileName) {
            question.dragItems = question.dragItems || [];
            question.dragItems.push({
                id: 'di_' + Date.now() + '_' + Math.floor(Math.random() * 1000),
                type: 'image', value: fileName
            });
            saveExamData();
            refreshDragEditor(questionId);
        },
        function (error) { alert('素材图片上传失败：' + error); }
    );
    input.value = '';
}

// 添加文字素材
function addDragItemText(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    var text = prompt('请输入文字标签内容：');
    if (text === null) { return; }
    text = text.trim();
    if (!text) { return; }
    question.dragItems = question.dragItems || [];
    question.dragItems.push({
        id: 'di_' + Date.now() + '_' + Math.floor(Math.random() * 1000),
        type: 'text', value: text
    });
    saveExamData();
    refreshDragEditor(questionId);
}

// 删除素材（同时清空以它为答案的热区）
function removeDragItem(questionId, itemId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    var item = (question.dragItems || []).find(function (i) { return i.id === itemId; });
    if (!item) { return; }
    question.dragItems = question.dragItems.filter(function (i) { return i.id !== itemId; });
    (question.hotspots || []).forEach(function (h) {
        if (h.answer === item.value) { h.answer = ''; }
    });
    saveExamData();
    refreshDragEditor(questionId);
}

// 切换素材是否打乱顺序
function toggleDragRandomOrder(questionId, checked) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    if (!question) { return; }
    question.randomOrder = !!checked;
    saveExamData();
    // 若预览面板已展开，同步刷新提示与顺序
    var box = document.getElementById('drag-shuffle-preview-' + questionId);
    if (box && box.style.display === 'block') {
        previewDragShuffle(questionId);
    }
}

// 预览"答题时打乱顺序"的学生视角效果（不改动素材的真实顺序，仅用于教师确认）
function previewDragShuffle(questionId) {
    var question = examData.questions.find(function (q) { return q.id === questionId; });
    var box = document.getElementById('drag-shuffle-preview-' + questionId);
    if (!question || !box) { return; }

    var items = (question.dragItems || []).slice();
    var shuffled = question.randomOrder !== false;
    if (shuffled) {
        // Fisher-Yates 洗牌，避免 sort(random) 分布不均
        for (var i = items.length - 1; i > 0; i--) {
            var j = Math.floor(Math.random() * (i + 1));
            var tmp = items[i]; items[i] = items[j]; items[j] = tmp;
        }
    }

    var html = '<div class="drag-shuffle-head">' +
        (shuffled ? '学生看到的顺序（每次点击重新打乱）' : '当前未勾选「答题时打乱顺序」，学生看到的为原始顺序') +
        '</div>';

    if (items.length === 0) {
        html += '<div class="drag-source-empty">暂无素材，请先添加图片或文字标签</div>';
    } else {
        html += '<div class="drag-shuffle-strip">';
        items.forEach(function (item) {
            html += '<div class="drag-source-item">' +
                (item.type === 'image'
                    ? '<img src="' + getImageUrl(item.value) + '" alt="素材">'
                    : '<span>' + escapeHtml(item.value) + '</span>') +
                '</div>';
        });
        html += '</div>';
    }

    box.innerHTML = html;
    box.style.display = 'block';
}

// 按素材 value 查找素材
function findDragItem(question, value) {
    if (!value || !question || !question.dragItems) { return null; }
    return question.dragItems.find(function (item) { return item.value === value; }) || null;
}

// 素材展示文案
function getDragItemLabel(item) {
    if (!item) { return ''; }
    if (item.type === 'image') {
        return '图片：' + (item.value || '').replace(/^.*[\\/]/, '');
    }
    return item.value || '';
}

// 保留一位小数
function round1(n) {
    return Math.round(n * 10) / 10;
}

// 百分比坐标收敛到 0-100
function clampDragPercent(v) {
    return Math.max(0, Math.min(100, v));
}

// 从元素向上查找最近的指定 class 祖先（可指定停止边界）
function closestByClass(el, className, stopAt) {
    while (el && el !== stopAt) {
        if (el.classList && el.classList.contains(className)) { return el; }
        el = el.parentElement;
    }
    return null;
}

// ============================================================
// 拖拽题：预览端（教师预览与学生端结构保持一致）
// ============================================================

// 渲染拖拽题作答区
function renderDragPlayArea(question) {
    var items = (question.dragItems || []).slice();
    if (question.randomOrder !== false) {
        items.sort(function () { return Math.random() - 0.5; });
    }

    var scaleAttr = (typeof question.dragTargetScale === 'number') ? ' data-drag-scale="' + question.dragTargetScale + '"' : '';
    var html = '<div class="drag-play" data-drag-qid="' + question.id + '"' + scaleAttr + '>';
    html += '<div class="drag-play-stage"><div class="drag-play-canvas">';
    if (question.targetImage) {
        html += '<img class="drag-play-img" src="' + getImageUrl(question.targetImage) + '" alt="目标图">';
    }
    (question.hotspots || []).forEach(function (h, index) {
        html += '<div class="drag-play-hotspot" data-hotspot-id="' + h.id + '"' +
            ' style="left:' + h.x + '%;top:' + h.y + '%;width:' + h.width + '%;height:' + h.height + '%;">' +
            '<span class="drag-play-num">' + (index + 1) + '</span>' +
            '<div class="drag-play-drop"></div>' +
            '</div>';
    });
    html += '</div></div>';

    html += '<div class="drag-play-pool">';
    items.forEach(function (item) {
        html += '<div class="drag-play-item" draggable="true" data-item-value="' + escapeHtml(item.value) + '">' +
            (item.type === 'image'
                ? '<img src="' + getImageUrl(item.value) + '" alt="素材">'
                : '<span>' + escapeHtml(item.value) + '</span>') +
            '</div>';
    });
    html += '</div>';

    html += '<div class="drag-play-hint">请将下方素材拖到图上对应的位置，点击已放置的素材可退回</div>';
    html += '</div>';
    return html;
}

// 初始化预览区中所有拖拽题
function initDragPlayAreas(root) {
    var scope = root || document;
    scope.querySelectorAll('.drag-play').forEach(function (area) {
        if (area.dataset.dragReady === '1') { return; }
        area.dataset.dragReady = '1';
        initDragPlayArea(area);
    });
}

// 应用目标图显示宽度：跟随题目上的 dragTargetScale（字段不存在时按「适应宽度」自适应：
// 小图 1:1、大图缩到容器宽）。热区坐标为百分比，缩放不影响拖动与判分。
function applyDragPlayScale(area) {
    var stage = area.querySelector('.drag-play-stage');
    var canvas = area.querySelector('.drag-play-canvas');
    var img = canvas ? canvas.querySelector('.drag-play-img') : null;
    if (!stage || !canvas || !img) { return; }
    if (!img.complete || !img.naturalWidth) {
        img.addEventListener('load', function () { applyDragPlayScale(area); });
        return;
    }
    var scale = parseFloat(area.dataset.dragScale);
    if (!scale) {
        var avail = stage.clientWidth;
        scale = avail > 0 ? Math.min(1, avail / img.naturalWidth) : 1;
    }
    canvas.style.width = Math.floor(img.naturalWidth * scale) + 'px';
}

// 初始化单个拖拽题作答区（HTML5 拖放）
function initDragPlayArea(area) {
    var pool = area.querySelector('.drag-play-pool');
    var dragging = null;

    applyDragPlayScale(area);

    area.addEventListener('dragstart', function (e) {
        var item = closestByClass(e.target, 'drag-play-item', area);
        if (!item) { return; }
        dragging = item;
        if (e.dataTransfer) {
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', item.dataset.itemValue || '');
        }
        item.classList.add('dragging');
    });

    area.addEventListener('dragend', function (e) {
        var item = closestByClass(e.target, 'drag-play-item', area);
        if (item) { item.classList.remove('dragging'); }
        dragging = null;
    });

    area.querySelectorAll('.drag-play-hotspot').forEach(function (hs) {
        hs.addEventListener('dragover', function (e) {
            e.preventDefault();
            if (e.dataTransfer) { e.dataTransfer.dropEffect = 'move'; }
            hs.classList.add('over');
        });
        hs.addEventListener('dragleave', function () { hs.classList.remove('over'); });
        hs.addEventListener('drop', function (e) {
            e.preventDefault();
            hs.classList.remove('over');
            if (!dragging) { return; }
            var drop = hs.querySelector('.drag-play-drop');
            if (!drop) { return; }
            // 一个热区只放一个素材，原有素材退回素材池
            var existing = drop.querySelector('.drag-play-item');
            if (existing && pool) { pool.appendChild(existing); }
            drop.appendChild(dragging);
            dragging = null;
        });
    });

    // 点击已放置的素材，退回素材池
    area.addEventListener('click', function (e) {
        var item = closestByClass(e.target, 'drag-play-item', area);
        if (!item || !pool || item.parentElement === pool) { return; }
        pool.appendChild(item);
    });
}

// 解析连线题项目数据已移至文件末尾

// 序列化连线题项目数据
function serializeMatchingItemData(text, image) {
    if (image) {
        return JSON.stringify({ text: text || '', image: image });
    }
    return text || '';
}

// 解析单选题选项数据已移至文件末尾

// 序列化单选题选项数据
function serializeOptionData(text, image) {
    if (image) {
        return JSON.stringify({ text: text || '', image: image });
    }
    return text || '';
}

// 初始化所有富文本编辑器 - Summernote 版本
function initAllRichTextEditors() {
    examData.questions.forEach(question => {
        initSummernoteEditor(question.id, question.title);
    });
}

// 初始化 Summernote 富文本编辑器
function initSummernoteEditor(questionId, content) {
    const editorId = `editor-${questionId}`;
    const editorElement = document.getElementById(editorId);
    
    if (!editorElement || editorElement.__summernoteInitialized) return;
    
    // 清空原有内容并设置类名
    editorElement.innerHTML = '';
    editorElement.className = 'summernote-editor-container';
    
    // 创建编辑器内容区域
    const editorContent = document.createElement('div');
    editorContent.id = `summernote-content-${questionId}`;
    editorContent.innerHTML = content ;
    editorElement.appendChild(editorContent);
    
    // 标记已初始化
    editorElement.__summernoteInitialized = true;
    
    // 使用 jQuery 初始化 Summernote
    $(`#summernote-content-${questionId}`).summernote({
        // 基本配置
        placeholder: '点击此处编辑题目内容...',
        height: 120,
        minHeight: 80,
        maxHeight: 300,
        
        // 语言设置 - 中文（语言包会自动处理所有提示文本）
        lang: 'zh-CN',
        
        // 禁用默认的图片处理以避免blob URL
        disableDragAndDrop: false,
        
        // 工具栏配置 - 适合题目编辑的精简版
        toolbar: [
            ['style', ['bold', 'italic', 'clear']],
            ['insert', ['customPicture']], // 使用自定义图片按钮
            ['code', ['codeblock']], // 插入代码块
            ['misc', ['pastetext']], // 粘贴纯文本 + 代码视图
            ['misc', ['blank']], // 粘贴纯文本 + 代码视图
            ['view', ['undo', 'redo']]
        ],
        
        // 字体大小选项
        fontSizes: ['10', '11', '12', '14', '16', '18', '20', '24'],
        
        // 自定义按钮
        buttons: {
            customPicture: function(context) {
                var ui = $.summernote.ui;
                var button = ui.button({
                    contents: '<i class="note-icon-picture"></i>',
                    tooltip: '插入图片',
                    click: function() {
                        // 创建隐藏的文件输入框
                        var fileInput = document.createElement('input');
                        fileInput.type = 'file';
                        fileInput.accept = 'image/*';
                        fileInput.style.display = 'none';
                        
                        fileInput.onchange = function() {
                            var file = this.files[0];
                            if (file) {
                                // 直接上传并插入图片，不依赖questionId
                                uploadImage(file,
                                    function(response) {
                                        // 上传成功 - 直接插入图片，使用完整路径显示
                                        const imageHtml = `<img src="${getImageUrl(response)}" >`;
                                        context.invoke('editor.pasteHTML', imageHtml);
                                    },
                                    function(error) {
                                        // 上传失败 - 显示错误信息
                                        alert('图片上传失败：' + error);
                                    }
                                );
                            }
                        };
                        
                        // 触发文件选择
                        document.body.appendChild(fileInput);
                        fileInput.click();
                        document.body.removeChild(fileInput);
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
                        // 确保编辑器有焦点
                        context.invoke('editor.focus');
                        
                        // 在光标位置插入填空符
                        setTimeout(function() {
                            try {
                                context.invoke('editor.insertText', '___');
                            } catch (e) {
                                // 备用方案
                                context.invoke('editor.pasteHTML', '___');
                            }
                        }, 10);
                    }
                });
                return button.render();
            },
            codeblock: function(context) {
                var ui = $.summernote.ui;
                var button = ui.button({
                    contents: '<i class="note-icon-code"></i>',
                    tooltip: '插入代码块',
                    click: function() {
                        // 创建一个更友好的对话框
                        var modal = $(`
                            <div class="modal fade" tabindex="-1">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title">插入代码块</h5>
                                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                                        </div>
                                        <div class="modal-body">
                                            <div class="mb-3">
                                                <label class="form-label">编程语言（可选）：</label>
                                                <select class="form-select" id="codeLanguage">
                                                    <option value="">无</option>
                                                    <option value="javascript">JavaScript</option>
                                                    <option value="python">Python</option>
                                                    <option value="java">Java</option>
                                                    <option value="cpp">C++</option>
                                                    <option value="html">HTML</option>
                                                    <option value="css">CSS</option>
                                                    <option value="sql">SQL</option>
                                                </select>
                                            </div>
                                            <div class="mb-3">
                                                <label class="form-label">代码内容：</label>
                                                <textarea class="form-control" id="codeContent" rows="8" placeholder="请输入代码内容..."></textarea>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">取消</button>
                                            <button type="button" class="btn btn-primary" id="insertCodeBtn">插入代码</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `);
                        
                        $('body').append(modal);
                        modal.modal('show');
                        
                        // 处理插入按钮点击
                        modal.find('#insertCodeBtn').on('click', function() {
                            var language = modal.find('#codeLanguage').val();
                            var code = modal.find('#codeContent').val();
                            
                            if (code.trim()) {
                                var escapedCode = code.replace(/&/g, '&amp;')
                                                     .replace(/</g, '&lt;')
                                                     .replace(/>/g, '&gt;')
                                                     .replace(/"/g, '&quot;')
                                                     .replace(/'/g, '&#39;');
                                
                                var codeHtml;
                                if (language) {
                                    codeHtml = '<pre class="code-block" data-language="' + language + '"><code class="language-' + language + '">' + escapedCode + '</code></pre>';
                                } else {
                                    codeHtml = '<pre class="code-block"><code>' + escapedCode + '</code></pre>';
                                }
                                
                                // 直接在编辑器内容末尾追加代码块，不考虑光标位置
                                var currentContent = context.invoke('code');
                                var newContent = currentContent + '\n' + codeHtml + '\n';
                                context.invoke('code', newContent);
                                modal.modal('hide');
                            } else {
                                alert('请输入代码内容！');
                            }
                        });
                        
                        // 模态框关闭时移除
                        modal.on('hidden.bs.modal', function() {
                            modal.remove();
                        });
                    }
                });
                return button.render();
            },
            pastetext: function(context) {
                var ui = $.summernote.ui;
                var button = ui.button({
                    contents: '<i class="note-icon-magic"></i>',
                    tooltip: '粘贴纯文本',
                    click: function() {
                        // 保存当前选择范围和编辑器状态
                        var savedSelection = null;
                        var editorElement = context.layoutInfo.editable[0];
                        
                        try {
                            // 获取当前选择
                            var selection = window.getSelection();
                            if (selection.rangeCount > 0) {
                                savedSelection = selection.getRangeAt(0).cloneRange();
                            }
                        } catch (e) {
                            console.log('无法保存选择范围:', e);
                        }
                        
                        // 创建粘贴纯文本对话框
                        var modal = $(`
                            <div class="modal fade" tabindex="-1">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title">粘贴纯文本</h5>
                                            <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                                        </div>
                                        <div class="modal-body">
                                            <div class="mb-3">
                                                <label class="form-label">请粘贴文本内容（将自动去除所有格式）：</label>
                                                <textarea class="form-control" id="pasteContent" rows="3" placeholder="在此粘贴文本..."></textarea>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">取消</button>
                                            <button type="button" class="btn btn-primary" id="insertTextBtn">插入文本</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        `);
                        
                        $('body').append(modal);
                        modal.modal('show');
                        
                        // 自动聚焦到文本框
                        modal.on('shown.bs.modal', function() {
                            modal.find('#pasteContent').focus();
                        });
                        
                        // 处理插入按钮点击
                        modal.find('#insertTextBtn').on('click', function() {
                            var text = modal.find('#pasteContent').val();
                            
                            if (text.trim()) {
                                modal.modal('hide');
                                
                                // 等待模态框完全关闭后再操作
                                setTimeout(function() {
                                    // 恢复编辑器焦点
                                    editorElement.focus();
                                    
                                    // 恢复选择范围
                                    if (savedSelection) {
                                        try {
                                            var selection = window.getSelection();
                                            selection.removeAllRanges();
                                            selection.addRange(savedSelection);
                                        } catch (e) {
                                            console.log('无法恢复选择范围:', e);
                                        }
                                    }
                                    
                                    // 再次确保焦点并插入文本
                                    setTimeout(function() {
                                        try {
                                            // 清理文本内容
                                            var cleanText = text.replace(/<[^>]*>/g, '');
                                            
                                            // 使用原生的插入方法
                                            if (document.execCommand && document.execCommand('insertText', false, cleanText)) {
                                                // 成功使用 execCommand
                                                console.log('使用 execCommand 插入文本');
                                            } else {
                                                // 备用方案：使用 Summernote API
                                                context.invoke('editor.insertText', cleanText);
                                            }
                                        } catch (e) {
                                            console.log('插入文本失败，使用备用方案:', e);
                                            // 最后的备用方案
                                            try {
                                                var plainText = text.replace(/<[^>]*>/g, '').replace(/\n/g, '<br>');
                                                context.invoke('editor.pasteHTML', plainText);
                                            } catch (e2) {
                                                alert('插入文本失败，请重试');
                                            }
                                        }
                                    }, 100);
                                }, 200);
                            } else {
                                alert('请输入文本内容！');
                            }
                        });
                        
                        // 模态框关闭时移除
                        modal.on('hidden.bs.modal', function() {
                            modal.remove();
                        });
                    }
                });
                return button.render();
            }
        },
        
        // 回调函数
        callbacks: {
            onImageUpload: function(files) {
                // 处理图片上传 - 使用服务器上传
                for (let i = 0; i < files.length; i++) {
                    uploadImageToServer(files[i], questionId);
                }
                // 阻止默认的blob URL处理
                return false;
            },
            onPaste: function(e) {
                // 阻止粘贴时可能产生的blob URL
                var clipboardData = e.originalEvent.clipboardData;
                if (clipboardData && clipboardData.items) {
                    for (var i = 0; i < clipboardData.items.length; i++) {
                        var item = clipboardData.items[i];
                        if (item.type.indexOf('image') !== -1) {
                            // 阻止默认的图片粘贴处理，避免blob URL
                            e.preventDefault();
                            var file = item.getAsFile();
                            if (file) {
                                uploadImageToServer(file, questionId);
                            }
                            return false;
                        }
                    }
                }
            },
            onFocus: function() {
                editorElement.classList.add('focused');
            },
            onBlur: function() {
                setTimeout(() => {
                    if (!editorElement.contains(document.activeElement)) {
                        editorElement.classList.remove('focused');
                    }
                }, 100);
            },
            onChange: function(contents) {
                // 更新题目内容
                updateQuestionTitle(questionId, contents);
                
                // 为编辑器中的代码块应用样式
                setTimeout(() => {
                    const editorCodeBlocks = editorElement.querySelectorAll('pre.code-block code');
                    editorCodeBlocks.forEach(block => {
                        if (typeof hljs !== 'undefined' && !block.classList.contains('hljs')) {
                            // 检查代码块是否已经包含HTML标签（已经高亮过）
                            if (block.innerHTML.includes('<span class="hljs-')) {
                                return;
                            }
                            
                            // 检查是否已经高亮过
                            if (block.dataset.highlighted) {
                                delete block.dataset.highlighted;
                            }
                            
                            // 确保代码内容是纯文本，避免HTML注入
                            const codeText = block.textContent || block.innerText || '';
                            if (codeText.trim()) {
                                block.textContent = codeText;
                                hljs.highlightElement(block);
                            }
                        }
                    });
                }, 100);
            }
        }
    });
    
    // 保存编辑器实例引用
    editorElement.__summernoteInstance = $(`#summernote-content-${questionId}`);
}

// 编辑器工具函数 - 轻量级版本
function addSimpleEditorKeyboardShortcuts() {
    // 为轻量级编辑器添加快捷键支持
    document.addEventListener('keydown', function(e) {
        const activeEditor = document.querySelector('.simple-rich-editor.focused .simple-editor');
        if (!activeEditor) return;
        
        // Ctrl+B 加粗
        if (e.ctrlKey && e.key === 'b') {
            e.preventDefault();
            document.execCommand('bold', false, null);
        }
        
        // Ctrl+I 斜体
        if (e.ctrlKey && e.key === 'i') {
            e.preventDefault();
            document.execCommand('italic', false, null);
        }
        
        // Ctrl+U 下划线
        if (e.ctrlKey && e.key === 'u') {
            e.preventDefault();
            document.execCommand('underline', false, null);
        }
    });
}

// 新增一个专门更新拖拽指示器状态的函数
// 获取题目类型文本
function getQuestionTypeText(type) {
    const typeMap = {
        'single_choice': '单选题',
        'multiple_choice': '多选题',
        'fill_blank': '填空题',
        'true_false': '判断题',
        'matching': '连线题',
        'sort_question': '排序题',
        'table_question': '表格题',
        'short_answer': '简答题',
        'drag_question': '拖拽题'
    };
    return typeMap[type] || '未知题型';
}

// 复制题目
function duplicateQuestion(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const newQuestion = JSON.parse(JSON.stringify(question)); // 深拷贝
        newQuestion.id = 'q_' + Date.now();
        
        // 在原题目后面插入
        const index = examData.questions.findIndex(q => q.id === questionId);
        examData.questions.splice(index + 1, 0, newQuestion);
        
        saveExamData();
        renderQuestions();
        
        // 滚动到新题目
        setTimeout(() => {
            const newQuestionElement = document.querySelector(`[data-id="${newQuestion.id}"]`);
            if (newQuestionElement) {
                newQuestionElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
            }
        }, 100);
    }
}

// 切换必答状态
function toggleRequired(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.required = !question.required;
        saveExamData();
        renderQuestions();
    }
}

// 移动题目向上
function moveQuestionUp(questionId) {
    const index = examData.questions.findIndex(q => q.id === questionId);
    if (index > 0) {
        // 交换位置
        [examData.questions[index - 1], examData.questions[index]] = [examData.questions[index], examData.questions[index - 1]];
        saveExamData();
        renderQuestions();
    }
}

// 移动题目向下
function moveQuestionDown(questionId) {
    const index = examData.questions.findIndex(q => q.id === questionId);
    if (index < examData.questions.length - 1) {
        // 交换位置
        [examData.questions[index], examData.questions[index + 1]] = [examData.questions[index + 1], examData.questions[index]];
        saveExamData();
        renderQuestions();
    }
}

// 更新题目标题
function updateQuestionTitle(questionId, newTitle) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.title = newTitle;
        saveExamData();
    }
}

// 更新题目分值
function updateQuestionScore(questionId, newScore) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.score = parseInt(newScore) || 1;
        saveExamData();
    }
}

// 更新题目选项
function updateQuestionOption(questionId, optionIndex, newValue) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.options) {
        question.options[optionIndex] = newValue;
        saveExamData();
    }
}

// 更新单选题选项文本内容
function updateOptionText(questionId, optionIndex, newText) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.options) {
        const currentOption = question.options[optionIndex];
        const optionData = parseOptionData(currentOption);
        
        // 更新文本，保留图片
        const newOptionData = serializeOptionData(newText, optionData.image);
        question.options[optionIndex] = newOptionData;
        saveExamData();
    }
}

// 设置题目正确答案（单选 / 判断题）
function setQuestionCorrectAnswer(questionId, answer) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question) return;
    question.answer = answer;
    saveExamData();

    // 判断题：答案是布尔值，更新“正确/错误”选中态
    if (question.type === 'true_false') {
        var isTrue = (answer === true || answer === 'true');
        var tfOptions = document.querySelectorAll('#options-container-' + questionId + ' .tf-option');
        tfOptions.forEach(function(option, idx) {
            var isSelected = (idx === 0) ? isTrue : !isTrue;
            option.classList.toggle('selected', isSelected);
            var tfRadio = option.querySelector('.tf-radio');
            if (tfRadio) tfRadio.classList.toggle('checked', isSelected);
        });
        return;
    }

    // 仅更新当前题目的选项样式，避免全量渲染
    var container = document.getElementById('options-container-' + questionId);
    if (container) {
        var items = container.querySelectorAll('.option-item-new');
        items.forEach(function(item, idx) {
            var radio = item.querySelector('.option-radio');
            if (radio) radio.checked = (idx === answer);
            item.classList.toggle('correct-option', idx === answer);
        });
    }
}

// 设置多选题正确答案
function setMultipleChoiceAnswer(questionId, optionIndex, isChecked) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question) return;
    if (!Array.isArray(question.answer)) {
        question.answer = [];
    }
    
    if (isChecked) {
        if (!question.answer.includes(optionIndex)) {
            question.answer.push(optionIndex);
        }
    } else {
        var idx = question.answer.indexOf(optionIndex);
        if (idx > -1) {
            question.answer.splice(idx, 1);
        }
    }
    
    // 验证至少有一个正确答案
    if (question.answer.length === 0) {
        alert('多选题至少需要选择一个正确答案！');
        question.answer = [0];
    }
    
    saveExamData();
    // 仅更新当前题目的选项样式
    var container = document.getElementById('options-container-' + questionId);
    if (container) {
        var items = container.querySelectorAll('.option-item-new');
        items.forEach(function(item, idx) {
            var cb = item.querySelector('.option-checkbox');
            if (cb) cb.checked = question.answer.indexOf(idx) >= 0;
            item.classList.toggle('correct-option', question.answer.indexOf(idx) >= 0);
        });
    }
}

// 更新填空题某个空的单个答案
function updateFillBlankAnswer(questionId, blankIndex, answerIndex, newAnswer) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.blanks && question.blanks[blankIndex]) {
        const blank = question.blanks[blankIndex];
        const list = getBlankAnswers(blank);
        list[answerIndex] = (newAnswer == null ? '' : newAnswer).trim();
        blank.answers = list;
        syncBlankPrimaryAnswer(blank);
        saveExamData();
    }
}

// 添加填空题某个空的备选答案（每个空最多10个）
function addFillBlankAnswer(questionId, blankIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question || !question.blanks || !question.blanks[blankIndex]) return;
    const blank = question.blanks[blankIndex];
    const list = getBlankAnswers(blank);
    if (list.length >= 10) {
        alert('每个空最多允许设置 10 个答案');
        return;
    }
    list.push('');
    blank.answers = list;
    syncBlankPrimaryAnswer(blank);
    saveExamData();
    renderQuestions();
}

// 删除填空题某个空的某个答案（至少保留1个）
function deleteFillBlankAnswer(questionId, blankIndex, answerIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question || !question.blanks || !question.blanks[blankIndex]) return;
    const blank = question.blanks[blankIndex];
    const list = getBlankAnswers(blank);
    if (list.length <= 1) {
        alert('每个空至少需要保留 1 个答案');
        return;
    }
    list.splice(answerIndex, 1);
    blank.answers = list;
    syncBlankPrimaryAnswer(blank);
    saveExamData();
    renderQuestions();
}

// 更新简答题答案
function updateShortAnswer(questionId, newAnswer) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.answer = newAnswer;
        saveExamData();
    }
}

// 更新简答题关键词
function updateShortAnswerKeywords(questionId, keywordsStr) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        // 将空格分隔的字符串转换为数组，并去除空白
        question.keywords = keywordsStr.split(/\s+/).map(k => k.trim()).filter(k => k.length > 0);
        saveExamData();
    }
}

// 更新关键词匹配阈值
function updateKeywordThreshold(questionId, threshold) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.keywordThreshold = parseInt(threshold);
        saveExamData();
    }
}

// 更新阈值显示
function updateThresholdDisplay(questionId, value) {
    const display = document.getElementById(`threshold-${questionId}`);
    if (display) {
        display.textContent = value + '%';
    }
}

// 简答题自动评分函数
function scoreShortAnswer(studentAnswer, question) {
    if (!question.keywords || question.keywords.length === 0) {
        return {
            score: 0,
            maxScore: question.score,
            feedback: '未设置关键词，无法自动评分'
        };
    }
    
    const answer = studentAnswer.toLowerCase();
    const keywords = question.keywords.map(k => k.toLowerCase());
    const threshold = question.keywordThreshold || 60;
    
    // 计算匹配的关键词数量
    let matchedCount = 0;
    const matchedKeywords = [];
    
    keywords.forEach(keyword => {
        if (answer.includes(keyword)) {
            matchedCount++;
            matchedKeywords.push(keyword);
        }
    });
    
    // 计算匹配百分比
    const matchPercentage = (matchedCount / keywords.length) * 100;
    
    // 根据阈值计算得分
    let score = 0;
    if (matchPercentage >= threshold) {
        score = question.score; // 满分
    } else if (matchPercentage >= threshold * 0.5) {
        score = Math.round(question.score * 0.7); // 70%分数
    } else if (matchPercentage > 0) {
        score = Math.round(question.score * 0.3); // 30%分数
    }
    
    return {
        score: score,
        maxScore: question.score,
        matchPercentage: Math.round(matchPercentage),
        matchedKeywords: matchedKeywords,
        totalKeywords: keywords.length,
        feedback: `匹配了 ${matchedCount}/${keywords.length} 个关键词 (${Math.round(matchPercentage)}%)`
    };
}

// 修改现有的更新连线题项目函数
function updateMatchingItem(questionId, side, index, newValue) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        if (side === 'left') {
            question.leftItems[index] = newValue;
        } else {
            question.rightItems[index] = newValue;
        }
        saveExamData();
    }
}

// ==================== 局部渲染辅助函数 ====================

/**
 * 仅重新渲染单个题目的选项区域（避免全量renderQuestions的性能开销）
 */
function renderSingleQuestionOptions(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question) return;

    var container = document.getElementById('options-container-' + questionId);
    if (!container) return;

    var html = '';
    switch(question.type) {
        case 'single_choice':
            html = '<div class="options-list">';
            question.options.forEach(function(option, optIndex) {
                var isCorrect = optIndex === question.answer;
                var optionData = parseOptionData(option);
                html += '<div class="option-item-new ' + (isCorrect ? 'correct-option' : '') + '" id="option-' + questionId + '-' + optIndex + '">' +
                    '<div class="option-control">' +
                        '<input type="radio" name="correct_' + questionId + '" ' + (isCorrect ? 'checked' : '') +
                               ' onchange="setQuestionCorrectAnswer(\'' + questionId + '\', ' + optIndex + ')" class="option-radio">' +
                        '<span class="option-letter">' + String.fromCharCode(65 + optIndex) + '</span>' +
                    '</div>' +
                    '<div class="option-content-container">' +
                        '<input type="text" class="option-input-new" value="' + escapeHtml(optionData.text) + '" ' +
                               ' onchange="updateOptionText(\'' + questionId + '\', ' + optIndex + ', this.value)" placeholder="选项内容">' +
                        (optionData.image ? '<img src="' + getImageUrl(optionData.image) + '" alt="选项图片" class="option-image-preview">' : '') +
                    '</div>' +
                    '<div class="option-controls-right">' +
                        '<button type="button" class="matching-image-btn" onclick="document.getElementById(\'option-image-input-' + questionId + '-' + optIndex + '\').click()" title="上传图片">📷</button>' +
                        '<input type="file" id="option-image-input-' + questionId + '-' + optIndex + '" style="display:none;" accept="image/*" onchange="handleOptionImageUpload(\'' + questionId + '\', ' + optIndex + ', this)">' +
                        (optionData.image ? '<button type="button" class="matching-image-btn" onclick="removeOptionImage(\'' + questionId + '\', ' + optIndex + ')" title="删除图片">🗑️</button>' : '') +
                    '</div>' +
                    '<button type="button" class="option-delete-btn" onclick="deleteOption(\'' + questionId + '\', ' + optIndex + ')" ' + (question.options.length <= 2 ? 'disabled' : '') + '>X</button>' +
                '</div>';
            });
            html += '</div>' +
                '<button type="button" class="add-option-btn-new" onclick="addOption(\'' + questionId + '\')">' +
                    '<svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor"><path d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z"/></svg> 添加选项</button>';
            break;

        case 'multiple_choice':
            html = '<div class="options-list">';
            question.options.forEach(function(option, optIndex) {
                var isCorrect = Array.isArray(question.answer) && question.answer.indexOf(optIndex) >= 0;
                var optionData = parseOptionData(option);
                html += '<div class="option-item-new ' + (isCorrect ? 'correct-option' : '') + '" id="option-' + questionId + '-' + optIndex + '">' +
                    '<div class="option-control">' +
                        '<input type="checkbox" name="correct_' + questionId + '" ' + (isCorrect ? 'checked' : '') +
                               ' onchange="setMultipleChoiceAnswer(\'' + questionId + '\', ' + optIndex + ', this.checked)" class="option-checkbox">' +
                        '<span class="option-letter">' + String.fromCharCode(65 + optIndex) + '</span>' +
                    '</div>' +
                    '<div class="option-content-container">' +
                        '<input type="text" class="option-input-new" value="' + escapeHtml(optionData.text) + '" ' +
                               ' onchange="updateOptionText(\'' + questionId + '\', ' + optIndex + ', this.value)" placeholder="选项内容">' +
                        (optionData.image ? '<img src="' + getImageUrl(optionData.image) + '" alt="选项图片" class="option-image-preview">' : '') +
                    '</div>' +
                    '<div class="option-controls-right">' +
                        '<button type="button" class="matching-image-btn" onclick="document.getElementById(\'option-image-input-' + questionId + '-' + optIndex + '\').click()" title="上传图片">📷</button>' +
                        '<input type="file" id="option-image-input-' + questionId + '-' + optIndex + '" style="display:none;" accept="image/*" onchange="handleOptionImageUpload(\'' + questionId + '\', ' + optIndex + ', this)">' +
                        (optionData.image ? '<button type="button" class="matching-image-btn" onclick="removeOptionImage(\'' + questionId + '\', ' + optIndex + ')" title="删除图片">🗑️</button>' : '') +
                    '</div>' +
                    '<button type="button" class="option-delete-btn" onclick="deleteOption(\'' + questionId + '\', ' + optIndex + ')" ' + (question.options.length <= 2 ? 'disabled' : '') + '>X</button>' +
                '</div>';
            });
            html += '</div>' +
                '<button type="button" class="add-option-btn-new" onclick="addOption(\'' + questionId + '\')">' +
                    '<svg width="16" height="16" viewBox="0 0 24 24" fill="currentColor"><path d="M19 13h-6v6h-2v-6H5v-2h6V5h2v6h6v2z"/></svg> 添加选项</button>';
            break;

        case 'matching':
            html = '<div class="form-group"><div class="form-label">连线项目设置</div><div class="matching-edit-container"><div class="matching-edit-column"><div class="matching-edit-title">左侧项目</div>';
            question.leftItems.forEach(function(item, index) {
                var itemData = parseMatchingItemData(item);
                html += '<div class="matching-item-input-container">' +
                    '<input type="text" class="matching-item-text-input" value="' + escapeHtml(itemData.text) + '" onchange="updateMatchingItemText(\'' + questionId + '\', \'left\', ' + index + ', this.value)" placeholder="项目名称">' +
                    (itemData.image ? '<img src="' + getImageUrl(itemData.image) + '" alt="预览" class="matching-item-image-preview">' : '') +
                    '<div class="matching-item-controls">' +
                        '<button type="button" class="matching-image-btn" onclick="document.getElementById(\'image-input-left-' + questionId + '-' + index + '\').click()" title="上传图片">📷</button>' +
                        '<input type="file" id="image-input-left-' + questionId + '-' + index + '" style="display:none;" accept="image/*" onchange="handleImageUpload(\'' + questionId + '\', \'left\', ' + index + ', this)">' +
                        (itemData.image ? '<button type="button" class="matching-image-btn" onclick="removeMatchingItemImage(\'' + questionId + '\', \'left\', ' + index + ')" title="删除图片">🗑️</button>' : '') +
                        '<button type="button" class="delete-matching-item-btn" onclick="deleteMatchingItem(\'' + questionId + '\', \'left\', ' + index + ')" ' + (question.leftItems.length <= 2 ? 'disabled' : '') + ' title="删除项目">✖</button>' +
                    '</div></div>';
            });
            html += '<button type="button" class="add-option-btn" onclick="addMatchingItem(\'' + questionId + '\', \'left\')"><span>+ 添加左侧项目</span></button></div>';
            html += '<div class="matching-edit-column"><div class="matching-edit-title">右侧项目</div>';
            question.rightItems.forEach(function(item, index) {
                var itemData = parseMatchingItemData(item);
                html += '<div class="matching-item-input-container">' +
                    '<input type="text" class="matching-item-text-input" value="' + escapeHtml(itemData.text) + '" onchange="updateMatchingItemText(\'' + questionId + '\', \'right\', ' + index + ', this.value)" placeholder="项目名称">' +
                    (itemData.image ? '<img src="' + getImageUrl(itemData.image) + '" alt="预览" class="matching-item-image-preview">' : '') +
                    '<div class="matching-item-controls">' +
                        '<button type="button" class="matching-image-btn" onclick="document.getElementById(\'image-input-right-' + questionId + '-' + index + '\').click()" title="上传图片">📷</button>' +
                        '<input type="file" id="image-input-right-' + questionId + '-' + index + '" style="display:none;" accept="image/*" onchange="handleImageUpload(\'' + questionId + '\', \'right\', ' + index + ', this)">' +
                        (itemData.image ? '<button type="button" class="matching-image-btn" onclick="removeMatchingItemImage(\'' + questionId + '\', \'right\', ' + index + ')" title="删除图片">🗑️</button>' : '') +
                        '<button type="button" class="delete-matching-item-btn" onclick="deleteMatchingItem(\'' + questionId + '\', \'right\', ' + index + ')" ' + (question.rightItems.length <= 2 ? 'disabled' : '') + ' title="删除项目">✖</button>' +
                    '</div></div>';
            });
            html += '<button type="button" class="add-option-btn" onclick="addMatchingItem(\'' + questionId + '\', \'right\')"><span>+ 添加右侧项目</span></button></div></div></div>';
            break;

        case 'sort_question':
            html = '<div class="form-group"><div class="form-label">排序项目设置</div><div class="sort-items-container" id="sort-items-' + questionId + '">';
            question.items.forEach(function(item, index) {
                html += '<div class="sort-item-input-container">' +
                    '<span class="sort-item-index">' + (index + 1) + '</span>' +
                    '<input type="text" class="sort-item-input" value="' + escapeHtml(item) + '" onchange="updateSortItem(\'' + questionId + '\', ' + index + ', this.value)" placeholder="排序项目内容">' +
                    '<button type="button" class="delete-sort-item-btn" onclick="deleteSortItem(\'' + questionId + '\', ' + index + ')" ' + (question.items.length <= 2 ? 'disabled' : '') + ' title="删除项目">✖</button>' +
                '</div>';
            });
            html += '</div>' +
                '<button type="button" class="add-option-btn" onclick="addSortItem(\'' + questionId + '\')"><span>+ 添加排序项目</span></button>' +
                '<div class="form-group" style="margin-top:15px;"><div class="form-label">正确顺序预览</div>' +
                '<div class="sort-preview" id="sort-preview-' + questionId + '">' +
                question.items.map(function(item, idx) { return '<span class="sort-preview-item">' + (idx + 1) + '. ' + escapeHtml(item) + '</span>'; }).join('') +
                '</div></div></div>';
            break;

        default:
            return;
    }

    container.innerHTML = html;
}

// HTML转义辅助
function escapeHtml(str) {
    if (typeof str !== 'string') return str || '';
    return str.replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/'/g, '&#39;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

// 添加选项（单选题/多选题）
function addOption(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.options) {
        question.options.push('选项' + String.fromCharCode(65 + question.options.length));
        saveExamData();
        renderSingleQuestionOptions(questionId);
    }
}

// 删除选项（单选题/多选题）
function deleteOption(questionId, optionIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.options && question.options.length > 2) {
        question.options.splice(optionIndex, 1);
        // 如果删除的是正确答案，重置为第一个选项
        if (question.type === 'single_choice') {
            if (question.answer === optionIndex) {
                question.answer = 0;
            } else if (question.answer > optionIndex) {
                question.answer--;
            }
        } else if (question.type === 'multiple_choice') {
            if (Array.isArray(question.answer)) {
                var newAnswer = question.answer.filter(function(a) { return a !== optionIndex; })
                    .map(function(a) { return a > optionIndex ? a - 1 : a; });
                question.answer = newAnswer.length > 0 ? newAnswer : [0];
            }
        }
        saveExamData();
        renderSingleQuestionOptions(questionId);
    } else {
        alert('至少需要保留2个选项');
    }
}

// 添加连线题项目
function addMatchingItem(questionId, side) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        if (side === 'left') {
            question.leftItems.push('项目' + (question.leftItems.length + 1));
        } else {
            question.rightItems.push('项目' + (question.rightItems.length + 1));
        }
        updateMatchingAnswersToDefault(question);
        saveExamData();
        renderSingleQuestionOptions(questionId);
    }
}

// 更新连线题答案为默认一一对应
function updateMatchingAnswersToDefault(question) {
    if (!question.answer) question.answer = {};
    
    // 确保左右项目数量一致，以较少的为准
    const minLength = Math.min(question.leftItems.length, question.rightItems.length);
    
    // 设置一一对应的答案
    for (let i = 0; i < minLength; i++) {
        question.answer[i] = i;
    }
    
    // 清除多余的答案
    Object.keys(question.answer).forEach(key => {
        const index = parseInt(key);
        if (index >= minLength) {
            delete question.answer[key];
        }
    });
}

// 删除连线题项目
function deleteMatchingItem(questionId, side, index) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        if (side === 'left') {
            if (question.leftItems.length <= 2) {
                alert('至少需要保留2个左侧项目');
                return;
            }
            question.leftItems.splice(index, 1);
        } else {
            if (question.rightItems.length <= 2) {
                alert('至少需要保留2个右侧项目');
                return;
            }
            question.rightItems.splice(index, 1);
        }
        
        // 重新设置一一对应的答案
        updateMatchingAnswersToDefault(question);
        saveExamData();
        renderSingleQuestionOptions(questionId);
    }
}

// 在删除题目时也要确保更新指示器状态
function deleteQuestion(questionId) {
    if (confirm('确定要删除这个题目吗？')) {
        examData.questions = examData.questions.filter(q => q.id !== questionId);
        // 从DOM中移除题目元素
        var el = document.querySelector('[data-id="' + questionId + '"]');
        if (el) el.remove();
        saveExamData();
        updateScore();
    }
}

// 清空所有试题
function clearAllQuestions() {
    if (examData.questions.length === 0) {
        alert('当前试卷中没有题目！');
        return;
    }
    
    const confirmMessage = `确定要清空所有试题吗？\n\n当前试卷：${examData.title}\n题目数量：${examData.questions.length}\n总分：${examData.questions.reduce((sum, q) => sum + q.score, 0)}\n\n此操作不可撤销！`;
    
    if (confirm(confirmMessage)) {
        examData.questions = [];
        saveExamData();
        renderQuestions();
        alert('所有试题已清空！');
    }
}


// 保存试卷为JSON文件
function saveExamAsJson() {
    if (examData.questions.length === 0) {
        alert('请先添加题目再保存试卷！');
        return;
    }
    // 保存前校验填空题多答案配置（每空至少1个、最多10个、同空答案不能重复）
    var fillBlankCheck = validateFillBlanksForSave();
    if (!fillBlankCheck.ok) {
        alert(fillBlankCheck.message);
        return;
    }
    // 创建JSON字符串
    const jsonString = JSON.stringify(examData);
    const total_score = examData.questions.reduce((sum, q) => sum + q.score, 0);
    const question_count = examData.questions.length;
    // 在控制台输出试卷统计信息

    // 使用FormData传递数据
    var formData = new FormData();
    formData.append('cid', examData.cid);
    formData.append('eid', examData.eid);
    formData.append('title', examData.title);
    formData.append('description', examData.description);
    formData.append('total_score', total_score);
    formData.append('question_count', question_count);
    formData.append('exam_json', btoa(encodeURIComponent(jsonString)));// 解码decodeURIComponent(atob()) 编码btoa(encodeURIComponent())
    var sqChecked = document.getElementById('shuffleQuestionsCb') ? document.getElementById('shuffleQuestionsCb').checked : false;
    var soChecked = document.getElementById('shuffleOptionsCb') ? document.getElementById('shuffleOptionsCb').checked : false;
    var saChecked = document.getElementById('showAnswerCb') ? document.getElementById('showAnswerCb').checked : showAnswerSetting;
    var acChecked = document.getElementById('allowCorrectCb') ? document.getElementById('allowCorrectCb').checked : allowCorrectSetting;
    var eorderVal = JSON.stringify({ sq: sqChecked, so: soChecked, sa: saChecked, ac: acChecked });
    formData.append('eorder', eorderVal);
    
    // 通过服务器保存JSON文件
    const xhr = new XMLHttpRequest();
    xhr.open('POST', 'upimg.ashx?action=json', true);
    // 不设置Content-Type，让浏览器自动设置multipart/form-data
    
    xhr.onreadystatechange = function() {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {
                const response = xhr.responseText;
                
                if (response.startsWith('ERROR:')) {
                    alert('保存失败：' + response.substring(6));
                    return;
                }
                
                // 服务器返回文件名，创建下载链接
                const returneid = response.trim();
                examData.eid = returneid;
                alert(`试卷已成功保存！\n试卷ID: ${returneid}\n总题目数: ${question_count}\n总分: ${total_score}`);
                // 点击弹窗确定后返回学案页面
                returnurl();
            } else {
                alert('保存失败：服务器错误 ' + xhr.status);
            }
        }
    };
    
    xhr.send(formData);
}

// 清理题目内容中的base64图片
function cleanBase64Images(htmlContent) {
    if (!htmlContent || typeof htmlContent !== 'string') {
        return htmlContent;
    }
    
    // 查找所有base64图片并替换为提示文本
    const base64ImageRegex = /<img[^>]+src="data:image\/[^"]*"[^>]*>/gi;
    
    if (base64ImageRegex.test(htmlContent)) {
        console.warn('发现题目内容中包含base64图片，已清理');
        return htmlContent.replace(base64ImageRegex, '<span style="color: #999; font-style: italic;">[图片已移除 - 请重新上传]</span>');
    }
    
    return htmlContent;
}

// 清理整个试卷数据中的base64图片
function handleImportJson(e) {
    const file = e.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = function(event) {
        try {
            const resultData = decodeURIComponent(atob(event.target.result));
            const importedData = JSON.parse(resultData);
            
            if (!importedData.questions || !Array.isArray(importedData.questions)) {
                alert('JSON文件格式不正确：缺少questions数组！');
                return;
            }

            if (importedData.questions.length === 0) {
                alert('导入的试卷中没有题目！');
                return;
            }

            if (confirm(`即将导入试卷：\n标题: ${importedData.title || '未命名'}\n题目数: ${importedData.questions.length}\n\n是否继续？`)) {
                examData =importedData ;
                examData.eid = myeid;//设定当前试卷ID，很重要
                examData.cid = mycid; 
                normalizeAllFillBlankQuestions();
                
                console.log("导入数据",examData);
                saveExamData();
                renderQuestions();
                
                alert('试卷导入成功！');
            }
        } catch (error) {
            alert('JSON文件解析失败：' + error.message);
        }
    };

    reader.readAsText(file);
    e.target.value = '';
}
// 显示预览
function showPreview() {
    const previewArea = document.getElementById('previewArea');
    let previewHTML = `
        <div class="exam-info">
            <h1 class="exam-title">${examData.title}</h1>
            <p class="exam-desc">${examData.description}</p>
            <div class="student-info-simple">
                <span class="student-name">姓名：${studentInfo.name}</span>
                <span class="student-id">学号：${studentInfo.id}</span>
            </div>
        </div>
    `;
    
    if (examData.questions.length === 0) {
        previewHTML += '<div class="empty-state"><p>暂无题目，请先添加题目</p></div>';
    } else {
        examData.questions.forEach((question, questionIndex) => {
            var blockStart = previewHTML.length; // 记录本题区块起点，便于套用 HTML 模板
            // 填空题特殊处理：不显示题目标题，直接显示内容
            if (question.type === 'fill_blank') {
                // 填空题：处理题目内容，将___替换为输入框
                let contentWithBlanks = question.title || '';
                const tempDiv = document.createElement('div');
                tempDiv.innerHTML = contentWithBlanks;
                let textContent = tempDiv.textContent || tempDiv.innerText || '';
                
                (question.blanks || []).forEach((blank, blankIndex) => {
                    const answerList = getBlankAnswers(blank);
                    const answerLength = answerList.reduce(function (maxLen, ans) {
                        return Math.max(maxLen, String(ans || '').length);
                    }, 5);
                    const inputWidth = Math.max(60, Math.min(200, answerLength * 12 + 20));
                    const inputHtml = `<input type="text" class="fill-blank-input" id="fill-blank-${question.id}-${blankIndex}" 
                                              style="width: ${inputWidth}px;">`;
                    textContent = textContent.replace('___', inputHtml);
                });
                
                previewHTML += `
                    <div class="preview-question fill-blank-question">
                        <div class="question-header-modern">
                            <div class="question-number-left">${questionIndex + 1}</div>
                            <div class="question-content-center">
                                <div class="question-title-preview">${textContent}</div>
                            </div>
                            <div class="question-score-right">${question.score}分</div>
                        </div>
                `;
            } else {
                previewHTML += `
                    <div class="preview-question">
                        <div class="question-header-modern">
                            <div class="question-number-left">${questionIndex + 1}</div>
                            <div class="question-content-center">
                                <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                            </div>
                            <div class="question-score-right">${question.score}分</div>
                        </div>
                `;
            }
            
            switch(question.type) {
                case 'single_choice':
                    question.options.forEach((option, optIndex) => {
                        const optionData = parseOptionData(option);
                        previewHTML += `
                            <div class="preview-option">
                                <input type="radio" name="q_${question.id}" id="q_${question.id}_${optIndex}" value="q_${question.id}_${optIndex}">
                                <label for="q_${question.id}_${optIndex}">
                                    <strong>${String.fromCharCode(65 + optIndex)}.</strong> 
                                    ${optionData.text ? `<span class="option-text">${optionData.text}</span>` : ''}
                                    ${optionData.image ? `<img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-preview-image">` : ''}
                                </label>
                            </div>
                        `;
                    });
                    break;
                    
                case 'multiple_choice':
                    question.options.forEach((option, optIndex) => {
                        const optionData = parseOptionData(option);
                        previewHTML += `
                            <div class="preview-option">
                                <input type="checkbox" name="q_${question.id}" id="q_${question.id}_${optIndex}" value="q_${question.id}_${optIndex}">
                                <label for="q_${question.id}_${optIndex}">
                                    <strong>${String.fromCharCode(65 + optIndex)}.</strong> 
                                    ${optionData.text ? `<span class="option-text">${optionData.text}</span>` : ''}
                                    ${optionData.image ? `<img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-preview-image">` : ''}
                                </label>
                            </div>
                        `;
                    });
                    break;
                    
                case 'fill_blank':
                    // 填空题的内容已经在标题位置处理完成，不需要额外显示
                    break;
                    
                case 'true_false':
                    previewHTML += `
                        <div class="preview-option">
                            <input type="radio" name="q_${question.id}" id="q_${question.id}_true" value="true">
                            <label for="q_${question.id}_true">正确</label>
                        </div>
                        <div class="preview-option">
                            <input type="radio" name="q_${question.id}" id="q_${question.id}_false" value="false">
                            <label for="q_${question.id}_false">错误</label>
                        </div>
                    `;
                    break;
                    
                case 'matching':
                    // 创建随机打乱的项目数组，保持原始索引信息
                    const shuffledLeftItems = question.leftItems.map((item, index) => ({
                        item: item,
                        originalIndex: index
                    })).sort(() => Math.random() - 0.5);
                    
                    const shuffledRightItems = question.rightItems.map((item, index) => ({
                        item: item,
                        originalIndex: index
                    })).sort(() => Math.random() - 0.5);
                    
                    previewHTML += `
                        <div class="matching-container" id="preview-matching-${question.id}">
                            <div class="matching-column">
                    `;
                    
                    shuffledLeftItems.forEach((itemObj, displayIndex) => {
                        const itemData = parseMatchingItemData(itemObj.item);
                        const itemClass = itemData.image ? 'matching-item has-image' : 'matching-item';
                        previewHTML += `
                            <div class="${itemClass}" data-side="left" data-index="${itemObj.originalIndex}" data-display-index="${displayIndex}">
                                ${itemData.image ? `<img src="${getImageUrl(itemData.image)}" alt="连线图片">` : ''}
                                ${itemData.text ? `<div class="matching-item-text">${itemData.text}</div>` : ''}
                            </div>
                        `;
                    });
                    
                    previewHTML += `
                            </div>
                            <div class="matching-center">
                                <div class="matching-center-line"></div>
                                <div class="matching-center-text">连线区域</div>
                            </div>
                            <div class="matching-column">
                    `;
                    
                    shuffledRightItems.forEach((itemObj, displayIndex) => {
                        const itemData = parseMatchingItemData(itemObj.item);
                        const itemClass = itemData.image ? 'matching-item has-image' : 'matching-item';
                        previewHTML += `
                            <div class="${itemClass}" data-side="right" data-index="${itemObj.originalIndex}" data-display-index="${displayIndex}">
                                ${itemData.image ? `<img src="${getImageUrl(itemData.image)}" alt="连线图片">` : ''}
                                ${itemData.text ? `<div class="matching-item-text">${itemData.text}</div>` : ''}
                            </div>
                        `;
                    });
                    
                    previewHTML += `
                            </div>
                            <svg class="matching-lines" width="100%" height="100%" style="position: absolute; top: 0; left: 0; pointer-events: none;"></svg>
                        </div>
                        <div class="matching-instructions">
                            <div class="matching-instructions-content">
                                <p>📝 <strong>连线说明：</strong>点击左侧项目，再点击对应的右侧项目进行连线</p>
                                <button type="button" class="matching-reset-btn" onclick="resetMatching('${question.id}')" title="重置连线">
                                    🔄
                                </button>
                            </div>
                        </div>
                    `;
                    break;
                    
                case 'sort_question':
                    previewHTML += `
                        <div class="sort-question-container" id="preview-sort-${question.id}">
                            <div class="sort-items-preview">
                    `;
                    // 打乱顺序显示
                    const shuffledItems = [...question.items].sort(() => Math.random() - 0.5);
                    shuffledItems.forEach((item, idx) => {
                        previewHTML += `
                            <div class="sort-item-preview" draggable="true" data-original-index="${question.items.indexOf(item)}" data-current-index="${idx}">
                                <span class="sort-item-number">${idx + 1}</span>
                                <span class="sort-item-text">${item}</span>
                                <span class="sort-item-handle">⋮⋮</span>
                            </div>
                        `;
                    });
                    previewHTML += `
                            </div>
                            <div class="sort-instructions">请拖拽调整顺序</div>
                        </div>
                    `;
                    break;
                    
                case 'table_question':
                    previewHTML += `
                        <div class="table-question-container">
                            <table class="table-preview">
                                <thead>
                                    <tr>
                    `;
                    question.tableData.headers.forEach(header => {
                        previewHTML += `<th>${header}</th>`;
                    });
                    previewHTML += `
                                    </tr>
                                </thead>
                                <tbody>
                    `;
                    question.tableData.rows.forEach((row, rowIndex) => {
                        previewHTML += `<tr>`;
                        row.forEach((cell, colIndex) => {
                            const isAnswerCell = question.answer[`${rowIndex},${colIndex}`] !== undefined;
                            if (isAnswerCell) {
                                // 预览时不应该预填答案，应该是空的输入框
                                previewHTML += `<td><input type="text" class="table-answer-input" id="table-${question.id}-${rowIndex}-${colIndex}" placeholder="请填写答案"></td>`;
                            } else {
                                previewHTML += `<td>${cell}</td>`;
                            }
                        });
                        previewHTML += `</tr>`;
                    });
                    previewHTML += `
                                </tbody>
                            </table>
                        </div>
                    `;
                    break;
                    
                case 'short_answer':
                    previewHTML += `
                        <div class="short-answer-container">
                            <textarea class="short-answer-textarea" 
                                      id="short-answer-${question.id}"
                                      rows="3"
                                      placeholder="请在此处作答..."></textarea>
                        </div>
                    `;
                    break;

                case 'drag_question':
                    previewHTML += renderDragPlayArea(question);
                    break;
            }
            
            previewHTML += `</div>`;

            // 套用 HTML 模板（单题优先，其次整卷默认）
            var previewTpl = getEffectiveTemplate(question);
            if (previewTpl) {
                var questionBlock = previewHTML.substring(blockStart);
                previewHTML = previewHTML.substring(0, blockStart)
                    + applyQuestionTemplate(previewTpl, question, questionIndex + 1, questionBlock);
            }
        });
    }
    
    // 添加提交按钮
    previewHTML += `
        <div class="preview-actions">
            <button type="button" class="preview-btn preview-btn-primary" onclick="submitExam()">提交试卷</button>
        </div>
    `;
    
    previewArea.innerHTML = previewHTML;
    
    // 执行模板内脚本（交互式模板）
    activateTemplateScripts(previewArea);
    
    // 初始化连线题交互
    initMatchingQuestions();
    
    // 初始化拖拽题作答区
    initDragPlayAreas(previewArea);
    
    // 初始化代码高亮
    initCodeHighlighting();
    
    document.getElementById('previewModal').style.display = 'block';
}

function formatRichTextForPreview(htmlContent) {
    if (!htmlContent) return '';
    
    // 简单的HTML标签处理，确保安全显示
    const tempDiv = document.createElement('div');
    tempDiv.innerHTML = htmlContent;
    
    // 保留图片，但确保它们有适当的样式类
    const images = tempDiv.querySelectorAll('img');
    images.forEach(img => {
        // 为预览模式的图片添加样式类
        img.classList.add('preview-question-image');
        // 确保图片有合适的尺寸限制
        if (!img.style.maxWidth) {
            img.style.maxWidth = '300px';
        }
        if (!img.style.height) {
            img.style.height = 'auto';
        }
    });
    
    // 处理表格，添加基础样式类
    const tables = tempDiv.querySelectorAll('table');
    tables.forEach(table => {
        table.classList.add('preview-table');
    });
    
    // 处理代码块，确保在预览时应用高亮
    const codeBlocks = tempDiv.querySelectorAll('pre.code-block code');
    codeBlocks.forEach(codeElement => {
        // 为代码块添加高亮标记，稍后在DOM插入后进行高亮
        codeElement.classList.add('hljs-to-highlight');
    });
    
    return tempDiv.innerHTML;
}

// 初始化代码高亮
function initCodeHighlighting() {
    // 检查 highlight.js 是否已加载
    if (typeof hljs !== 'undefined') {
        // 高亮所有代码块
        const codeBlocks = document.querySelectorAll('pre.code-block code');
        codeBlocks.forEach(block => {
            // 检查代码块是否已经包含HTML标签（已经高亮过）
            if (block.innerHTML.includes('<span class="hljs-')) {
                // 如果已经包含高亮HTML，跳过重新高亮
                return;
            }
            
            // 检查是否已经高亮过，如果是则先清除高亮状态
            if (block.dataset.highlighted) {
                delete block.dataset.highlighted;
            }
            
            // 移除之前的高亮类
            block.classList.remove('hljs-to-highlight');
            block.classList.remove('hljs');
            
            // 确保代码内容是纯文本，避免HTML注入
            const codeText = block.textContent || block.innerText || '';
            if (codeText.trim()) {
                // 清空内容并设置为纯文本
                block.textContent = codeText;
                // 应用语法高亮
                hljs.highlightElement(block);
            }
        });
    } else {
        console.warn('Highlight.js 未加载，代码高亮功能不可用');
    }
}

// 更新学生信息
function updateStudentInfo(field, value) {
    studentInfo[field] = value;
}

// 初始化连线题交互功能
function initMatchingQuestions() {
    // 为所有连线题添加事件监听
    document.querySelectorAll('.matching-container').forEach(container => {
        const questionId = container.id.replace('preview-matching-', '');
        const question = examData.questions.find(q => q.id === questionId);
        
        if (question && question.type === 'matching') {
            initMatchingQuestion(container, question);
        }
    });
    
    // 初始化排序题拖拽功能
    document.querySelectorAll('.sort-question-container').forEach(container => {
        initSortQuestion(container);
    });
}

// 初始化排序题拖拽功能
function initSortQuestion(container) {
    const itemsContainer = container.querySelector('.sort-items-preview');
    const items = container.querySelectorAll('.sort-item-preview');
    
    items.forEach((item, index) => {
        // 设置初始索引
        item.dataset.currentIndex = index;
        
        item.addEventListener('dragstart', function(e) {
            this.classList.add('dragging');
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', this.dataset.currentIndex);
            
            // 使用淡蓝色背景而不是透明度，避免布局问题
            setTimeout(() => {
                this.classList.add('dragging'); // CSS会处理视觉效果
            }, 0);
        });
        
        item.addEventListener('dragend', function(e) {
            this.classList.remove('dragging');
            // 不需要手动设置透明度，CSS类会处理
            
            // 清除所有插入指示器
            container.querySelectorAll('.drop-indicator').forEach(indicator => {
                indicator.remove();
            });
            
            // 安全网：确保所有排序项目都可见
            container.querySelectorAll('.sort-item-preview').forEach(sortItem => {
                sortItem.classList.remove('dragging');
            });
        });
    });
    
    // 为容器添加拖拽事件
    itemsContainer.addEventListener('dragover', function(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'move';
        
        const draggingItem = container.querySelector('.dragging');
        if (!draggingItem) return;
        
        const afterElement = getDragAfterElement(itemsContainer, e.clientY);
        const dropIndicator = getOrCreateDropIndicator();
        
        if (afterElement == null) {
            itemsContainer.appendChild(dropIndicator);
        } else {
            itemsContainer.insertBefore(dropIndicator, afterElement);
        }
    });
    
    itemsContainer.addEventListener('drop', function(e) {
        e.preventDefault();
        const draggedIndex = parseInt(e.dataTransfer.getData('text/plain'));
        const draggingItem = container.querySelector('.dragging');
        const dropIndicator = container.querySelector('.drop-indicator');
        
        if (draggingItem) {
            // 确保拖拽元素恢复正常状态
            draggingItem.classList.remove('dragging');
            
            if (dropIndicator) {
                // 在指示器位置插入拖拽的元素
                dropIndicator.parentNode.insertBefore(draggingItem, dropIndicator);
                dropIndicator.remove();
            }
            
            // 更新所有项目的索引和编号
            updateSortItemsOrder(container);
        }
        
        // 清理所有可能残留的指示器
        container.querySelectorAll('.drop-indicator').forEach(indicator => {
            indicator.remove();
        });
    });
    
    itemsContainer.addEventListener('dragleave', function(e) {
        // 只有当鼠标真正离开容器时才移除指示器
        if (!itemsContainer.contains(e.relatedTarget)) {
            const dropIndicator = container.querySelector('.drop-indicator');
            if (dropIndicator) {
                dropIndicator.remove();
            }
        }
    });
}

// 获取拖拽后应该插入的位置 - 改进版本
function getDragAfterElement(container, y) {
    const draggableElements = [...container.querySelectorAll('.sort-item-preview:not(.dragging)')];
    
    // 如果没有其他元素，返回null（插入到末尾）
    if (draggableElements.length === 0) {
        return null;
    }
    
    // 检查是否在第一个元素之前
    const firstElement = draggableElements[0];
    if (firstElement) {
        const firstBox = firstElement.getBoundingClientRect();
        if (y < firstBox.top + firstBox.height / 2) {
            return firstElement; // 插入到第一个元素之前
        }
    }
    
    // 检查是否在最后一个元素之后
    const lastElement = draggableElements[draggableElements.length - 1];
    if (lastElement) {
        const lastBox = lastElement.getBoundingClientRect();
        if (y > lastBox.bottom - lastBox.height / 2) {
            return null; // 插入到末尾
        }
    }
    
    // 在中间元素之间查找最佳插入位置
    let closestElement = null;
    let closestDistance = Number.POSITIVE_INFINITY;
    
    draggableElements.forEach(child => {
        const box = child.getBoundingClientRect();
        const centerY = box.top + box.height / 2;
        const distance = Math.abs(y - centerY);
        
        if (distance < closestDistance) {
            closestDistance = distance;
            closestElement = child;
        }
    });
    
    if (closestElement) {
        const box = closestElement.getBoundingClientRect();
        const centerY = box.top + box.height / 2;
        
        // 如果鼠标在元素中心线上方，插入到该元素之前
        // 如果鼠标在元素中心线下方，插入到该元素之后
        if (y < centerY) {
            return closestElement;
        } else {
            return closestElement.nextElementSibling;
        }
    }
    
    return null;
}

// 获取或创建拖拽指示器 - 改进版本
function getOrCreateDropIndicator() {
    let indicator = document.querySelector('.drop-indicator');
    if (!indicator) {
        indicator = document.createElement('div');
        indicator.className = 'drop-indicator';
        indicator.innerHTML = '<div class="drop-line"></div>';
    }
    // 添加显示类以触发动画
    setTimeout(() => indicator.classList.add('show'), 10);
    return indicator;
}

// 更新排序项目的顺序和编号
function updateSortItemsOrder(container) {
    const items = container.querySelectorAll('.sort-item-preview');
    items.forEach((item, index) => {
        item.dataset.currentIndex = index;
        const numberSpan = item.querySelector('.sort-item-number');
        if (numberSpan) {
            numberSpan.textContent = index + 1;
        }
    });
}

// 交换排序项目位置（保留原函数以兼容性，但不再使用）
function swapSortItems(container, fromIndex, toIndex) {
    const items = Array.from(container.querySelectorAll('.sort-item-preview'));
    const fromItem = items[fromIndex];
    const toItem = items[toIndex];
    
    // 交换DOM位置
    if (fromIndex < toIndex) {
        toItem.parentNode.insertBefore(fromItem, toItem.nextSibling);
    } else {
        toItem.parentNode.insertBefore(fromItem, toItem);
    }
    
    // 更新索引
    updateSortItemsOrder(container);
}

// 初始化单个连线题
function initMatchingQuestion(container, question) {
    const leftItems = container.querySelectorAll('.matching-item[data-side="left"]');
    const rightItems = container.querySelectorAll('.matching-item[data-side="right"]');
    const svg = container.querySelector('.matching-lines');
    
    // 初始化连线状态
    matchingState.connections[question.id] = {};
    
    // 为左侧项目添加点击事件
    leftItems.forEach(item => {
        item.addEventListener('click', function() {
            const index = parseInt(this.dataset.index);
            
            // 如果已经选中了右侧项目，创建连线
            if (matchingState.selectedRight !== null && matchingState.activeQuestion === question.id) {
                createConnection(question.id, matchingState.selectedLeft, matchingState.selectedRight, svg);
                resetSelection(container);
                updateConnectionCount(question.id);
            } 
            // 否则选中左侧项目
            else {
                resetSelection(container);
                this.classList.add('selected');
                matchingState.activeQuestion = question.id;
                matchingState.selectedLeft = index;
                matchingState.selectedRight = null;
                
                // 创建临时连线
                createTempLine(container, this, svg);
            }
        });
    });
    
    // 为右侧项目添加点击事件
    rightItems.forEach(item => {
        item.addEventListener('click', function() {
            const index = parseInt(this.dataset.index);
            
            // 如果已经选中了左侧项目，创建连线
            if (matchingState.selectedLeft !== null && matchingState.activeQuestion === question.id) {
                createConnection(question.id, matchingState.selectedLeft, index, svg);
                resetSelection(container);
                updateConnectionCount(question.id);
            } 
            // 否则选中右侧项目
            else {
                resetSelection(container);
                this.classList.add('selected');
                matchingState.activeQuestion = question.id;
                matchingState.selectedLeft = null;
                matchingState.selectedRight = index;
            }
        });
    });
    
    // 鼠标移动时更新临时连线
    container.addEventListener('mousemove', function(e) {
        if (matchingState.tempLine && matchingState.selectedLeft !== null) {
            updateTempLine(container, e, svg);
        }
    });
}

// 创建连线
function createConnection(questionId, leftIndex, rightIndex, svg) {
    const connections = matchingState.connections[questionId];
    
    // 检查左侧项目是否已经连接，如果已连接则删除旧连接
    const leftIndexStr = leftIndex.toString();
    if (connections[leftIndexStr] !== undefined) {
        const oldRightIndex = connections[leftIndexStr];
        removeConnection(questionId, leftIndex, oldRightIndex, svg);
    }
    
    // 检查右侧项目是否已经连接，如果已连接则删除旧连接
    for (const leftIdx in connections) {
        if (connections[leftIdx] === rightIndex) {
            removeConnection(questionId, parseInt(leftIdx), rightIndex, svg);
            break;
        }
    }
    
    // 保存新连接 - 确保索引格式一致
    const rightIndexNum = parseInt(rightIndex);
    matchingState.connections[questionId][leftIndexStr] = rightIndexNum;
    
    // 获取左右项目元素
    const leftItem = document.querySelector(`#preview-matching-${questionId} .matching-item[data-side="left"][data-index="${leftIndex}"]`);
    const rightItem = document.querySelector(`#preview-matching-${questionId} .matching-item[data-side="right"][data-index="${rightIndex}"]`);
    
    if (leftItem && rightItem) {
        // 标记项目为已连接
        leftItem.classList.add('connected');
        rightItem.classList.add('connected');
        
        // 绘制连线
        drawConnectionLine(leftItem, rightItem, svg, questionId, leftIndex, rightIndex);
    }
}

// 移除连线
function removeConnection(questionId, leftIndex, rightIndex, svg) {
    const leftIndexStr = leftIndex.toString();
    const rightIndexNum = parseInt(rightIndex);
    
    // 删除连接记录
    delete matchingState.connections[questionId][leftIndexStr];
    
    // 移除连线元素
    const line = svg.querySelector(`line[data-connection="${questionId}-${leftIndex}-${rightIndex}"]`);
    if (line) {
        line.remove();
    }
    
    // 移除项目的已连接状态
    const leftItem = document.querySelector(`#preview-matching-${questionId} .matching-item[data-side="left"][data-index="${leftIndex}"]`);
    const rightItem = document.querySelector(`#preview-matching-${questionId} .matching-item[data-side="right"][data-index="${rightIndex}"]`);
    
    if (leftItem) {
        leftItem.classList.remove('connected');
    }
    if (rightItem) {
        rightItem.classList.remove('connected');
    }
}

// 绘制连线 - 改为直线
function drawConnectionLine(leftItem, rightItem, svg, questionId, leftIndex, rightIndex) {
    const leftRect = leftItem.getBoundingClientRect();
    const rightRect = rightItem.getBoundingClientRect();
    const containerRect = svg.getBoundingClientRect();
    
    // 计算连线起点和终点（项目中心点）
    const startX = leftRect.right - containerRect.left;
    const startY = leftRect.top + leftRect.height / 2 - containerRect.top;
    const endX = rightRect.left - containerRect.left;
    const endY = rightRect.top + rightRect.height / 2 - containerRect.top;
    
    // 创建直线路径
    const line = document.createElementNS("http://www.w3.org/2000/svg", "line");
    line.setAttribute("x1", startX);
    line.setAttribute("y1", startY);
    line.setAttribute("x2", endX);
    line.setAttribute("y2", endY);
    line.setAttribute("class", "matching-line connected");
    line.setAttribute("data-connection", `${questionId}-${leftIndex}-${rightIndex}`);
    
    svg.appendChild(line);
}

// 创建临时连线 - 改为直线
function createTempLine(container, leftItem, svg) {
    // 移除之前的临时连线
    if (matchingState.tempLine) {
        matchingState.tempLine.remove();
    }
    
    const leftRect = leftItem.getBoundingClientRect();
    const containerRect = container.getBoundingClientRect();
    
    // 计算起点
    const startX = leftRect.right - containerRect.left;
    const startY = leftRect.top + leftRect.height / 2 - containerRect.top;
    
    // 创建临时连线（直线）
    const line = document.createElementNS("http://www.w3.org/2000/svg", "line");
    line.setAttribute("x1", startX);
    line.setAttribute("y1", startY);
    line.setAttribute("x2", startX);
    line.setAttribute("y2", startY);
    line.setAttribute("class", "matching-line temp");
    
    svg.appendChild(line);
    matchingState.tempLine = line;
}

// 更新临时连线 - 改为直线
function updateTempLine(container, e, svg) {
    if (!matchingState.tempLine) return;
    
    const containerRect = container.getBoundingClientRect();
    const mouseX = e.clientX - containerRect.left;
    const mouseY = e.clientY - containerRect.top;
    
    // 获取起点（选中的左侧项目）
    const leftItem = container.querySelector('.matching-item[data-side="left"].selected');
    const leftRect = leftItem.getBoundingClientRect();
    const startX = leftRect.right - containerRect.left;
    const startY = leftRect.top + leftRect.height / 2 - containerRect.top;
    
    // 更新临时连线端点
    matchingState.tempLine.setAttribute("x2", mouseX);
    matchingState.tempLine.setAttribute("y2", mouseY);
}

// 重置选择状态
function resetSelection(container) {
    container.querySelectorAll('.matching-item.selected').forEach(item => {
        item.classList.remove('selected');
    });
    
    // 移除临时连线
    if (matchingState.tempLine) {
        matchingState.tempLine.remove();
        matchingState.tempLine = null;
    }
    
    matchingState.selectedLeft = null;
    matchingState.selectedRight = null;
}

// 更新连线计数
function updateConnectionCount(questionId) {
    const count = Object.keys(matchingState.connections[questionId] || {}).length;
    const question = examData.questions.find(q => q.id === questionId);
    const total = question ? question.leftItems.length : 0;
    
    const countElement = document.getElementById(`connection-count-${questionId}`);
    if (countElement) {
        countElement.textContent = `已连线: ${count}/${total}`;
    }
}

// 重置连线题
function resetMatching(questionId) {
    const container = document.getElementById(`preview-matching-${questionId}`);
    if (!container) return;
    
    const svg = container.querySelector('.matching-lines');
    
    // 清除所有连线
    if (svg) {
        svg.innerHTML = '';
    }
    
    // 重置连接状态
    matchingState.connections[questionId] = {};
    
    // 重置项目样式
    container.querySelectorAll('.matching-item').forEach(item => {
        item.classList.remove('connected');
    });
    
    resetSelection(container);
}

// 提交试卷
function submitExam() {
    for (let i = 0; i < examData.questions.length; i++) {
        const q = examData.questions[i];
        if (q.type !== 'fill_blank') continue;
        const dup = findStudentFillBlankDuplicate(q);
        if (dup) {
            alert(`第${i + 1}题填空题的第${dup.firstIndex + 1}空与第${dup.duplicateIndex + 1}空填写了相同答案「${dup.answer}」，请修改后再提交。`);
            const input = document.getElementById(`fill-blank-${q.id}-${dup.duplicateIndex}`);
            if (input) { input.focus(); if (input.scrollIntoView) input.scrollIntoView({ block: 'center' }); }
            return;
        }
    }
    const submissionData = collectSubmissionData();
    submissionResult = gradeExam(submissionData);
    showSubmissionResult(submissionResult);
}

// 收集提交数据
function collectSubmissionData() {
    const submissionData = {
        examId: 'exam_' + Date.now(),
        examTitle: examData.title,
        submitTime: new Date().toISOString(),
        studentInfo: studentInfo,
        answers: [],
        summary: {
            totalQuestions: examData.questions.length,
            answeredQuestions: 0,
            correctAnswers: 0,
            totalScore: 0,
            earnedScore: 0,
            accuracy: 0
        }
    };

    // 收集每道题的答案
    examData.questions.forEach((question) => {
        const userAnswer = getUserAnswer(question);
        const isCorrect = checkAnswer(question, userAnswer);
        // 连线题按正确连接数计算得分
        const earnedScore = calculateEarnedScore(question, userAnswer, isCorrect);
        
        // 获取正确答案（根据题型不同处理）
        let correctAnswer;
        switch(question.type) {
            case 'fill_blank':
                // 填空题的正确答案存储在 question.blanks 数组中（每空可多个可接受答案）
                correctAnswer = (question.blanks || []).map(blank => getBlankAnswers(blank).filter(function (a) { return String(a).trim() !== ''; }));
                break;
            case 'short_answer':
                // 简答题的正确答案和关键词
                correctAnswer = {
                    answer: question.answer,
                    keywords: question.keywords || [],
                    threshold: question.keywordThreshold || 60
                };
                break;
            case 'drag_question':
                // 拖拽题：把各热区的正确答案整理为 { 热区id: 素材value } 便于统一展示
                correctAnswer = {};
                (question.hotspots || []).forEach(h => {
                    correctAnswer[h.id] = h.answer || '';
                });
                break;
            case 'matching':
            case 'sort_question':
            case 'table_question':
            case 'single_choice':
            case 'true_false':
            default:
                // 其他题型的正确答案存储在 question.answer 中
                correctAnswer = question.answer;
        }
        
        submissionData.answers.push({
            questionId: question.id,
            questionType: question.type,
            questionTitle: question.title,
            userAnswer: userAnswer,
            correctAnswer: correctAnswer,
            userAnswerText: formatAnswer(userAnswer, question.type, question),
            correctAnswerText: formatAnswer(correctAnswer, question.type, question),
            options: question.options || null,
            isCorrect: isCorrect,
            score: question.score,
            earnedScore: earnedScore
        });

        // 更新统计信息
        let isAnswered = false;
        if (userAnswer !== null && userAnswer !== undefined) {
            switch(question.type) {
                case 'fill_blank':
                    // 填空题：至少有一个空白被填写
                    isAnswered = Array.isArray(userAnswer) && userAnswer.some(answer => answer.trim() !== '');
                    break;
                case 'multiple_choice':
                    // 多选题：至少选择了一个选项
                    isAnswered = Array.isArray(userAnswer) && userAnswer.length > 0;
                    break;
                case 'matching':
                    // 连线题：至少有一个连线
                    isAnswered = Object.keys(userAnswer).length > 0;
                    break;
                case 'table_question':
                    // 表格题：至少有一个单元格被填写
                    isAnswered = Object.values(userAnswer).some(value => value.trim() !== '');
                    break;
                case 'drag_question':
                    // 拖拽题：至少有一个热区放置了素材
                    isAnswered = Object.keys(userAnswer).some(key => (userAnswer[key] || '') !== '');
                    break;
                case 'short_answer':
                    // 简答题：有文本内容就算已作答
                    isAnswered = userAnswer && userAnswer.toString().trim().length > 0;
                    break;
                default:
                    // 其他题型：有答案就算已作答
                    isAnswered = true;
            }
        }
        
        if (isAnswered) {
            submissionData.summary.answeredQuestions++;
        }
        if (isCorrect) submissionData.summary.correctAnswers++;
        submissionData.summary.totalScore += question.score;
        submissionData.summary.earnedScore += earnedScore;
    });

    submissionData.summary.accuracy = 
        submissionData.summary.totalScore > 0 ? 
        submissionData.summary.earnedScore / submissionData.summary.totalScore : 0;

    return submissionData;
}

// 计算得分（特别处理连线题）
// 同时修复连线题评分显示，增加更详细的统计信息
function calculateEarnedScore(question, userAnswer, isCorrect) {
    if (question.type === 'matching') {
        const correctConnections = question.answer;
        const userConnections = userAnswer || {};
        
        let correctCount = 0;
        let totalCount = Object.keys(correctConnections).length;
        
        if (totalCount === 0) return 0;
        
        // 计算正确连接数
        for (let leftIndex in correctConnections) {
            const leftIndexStr = leftIndex.toString();
            const correctRightIndex = correctConnections[leftIndex];
            const userRightIndex = userConnections[leftIndexStr];
            
            if (userRightIndex === correctRightIndex) {
                correctCount++;
            }
        }
        
        // 按正确比例计算得分
        const correctRatio = correctCount / totalCount;
        return Math.round(question.score * correctRatio);
    }
    
    if (question.type === 'multiple_choice') {
        // 多选：少选按比例给分，含错误选项不得分
        const correctAnswers = question.answer || [];
        const userAnswers = Array.isArray(userAnswer) ? [...new Set(userAnswer)] : [];
        if (correctAnswers.length === 0) return 0;

        const hasWrongChoice = userAnswers.some(choice => !correctAnswers.includes(choice));
        if (hasWrongChoice) return 0;

        if (userAnswers.length >= correctAnswers.length) return question.score;
        return Math.round(question.score * userAnswers.length / correctAnswers.length);
    }
    
    if (question.type === 'fill_blank') {
        // 填空：按空位逐一匹配该空的可接受答案，按答对空数给部分分
        const blanks = question.blanks || [];
        if (blanks.length === 0) return 0;
        const userAnswers = Array.isArray(userAnswer) ? userAnswer : [];
        let matched = 0;
        for (let i = 0; i < blanks.length; i++) {
            const accepted = getBlankAnswers(blanks[i])
                .map(normalizeFillAnswer)
                .filter(function (a) { return a !== ''; });
            if (accepted.length === 0) continue;
            const studentAns = normalizeFillAnswer(userAnswers[i]);
            if (studentAns !== '' && accepted.indexOf(studentAns) !== -1) matched++;
        }
        return Math.round(question.score * matched / blanks.length);
    }
    
    if (question.type === 'table_question') {
        const correctAnswers = question.answer;
        const userAnswers = userAnswer || {};
        
        let correctCount = 0;
        let totalCount = Object.keys(correctAnswers).length;
        
        if (totalCount === 0) return 0;
        
        for (let key in correctAnswers) {
            if (userAnswers[key] && userAnswers[key].toString().trim().toLowerCase() === correctAnswers[key].toString().trim().toLowerCase()) {
                correctCount++;
            }
        }
        
        const correctRatio = correctCount / totalCount;
        return Math.round(question.score * correctRatio);
    }
    
    if (question.type === 'short_answer') {
        // 简答题使用关键词匹配自动评分
        const scoreResult = scoreShortAnswer(userAnswer, question);
        return scoreResult.score;
    }
    
    if (question.type === 'drag_question') {
        // 拖拽题：按热区独立计分，放对几个得几分
        const dragUserAnswers = userAnswer || {};
        let dragScore = 0;
        (question.hotspots || []).forEach(h => {
            const placed = dragUserAnswers[h.id] || '';
            if (h.answer && placed === h.answer) {
                dragScore += (parseInt(h.score, 10) || 0);
            }
        });
        return dragScore;
    }
    
    return isCorrect ? question.score : 0;
}

// 获取用户答案
function getUserAnswer(question) {
    switch(question.type) {
        case 'single_choice':
            const selected = document.querySelector(`input[name="q_${question.id}"]:checked`);
            return selected ? parseInt(selected.id.split('_').pop()) : null;
            
        case 'multiple_choice':
            const selectedOptions = document.querySelectorAll(`input[name="q_${question.id}"]:checked`);
            return Array.from(selectedOptions).map(input => parseInt(input.id.split('_').pop()));
            
        case 'fill_blank':
            const answers = [];
            (question.blanks || []).forEach((blank, index) => {
                const input = document.getElementById(`fill-blank-${question.id}-${index}`);
                answers.push(input ? input.value : '');
            });
            return answers;
            
        case 'true_false':
            const selectedTF = document.querySelector(`input[name="q_${question.id}"]:checked`);
            return selectedTF ? selectedTF.value === 'true' : null;
            
        case 'matching':
            return matchingState.connections[question.id] || {};
            
        case 'sort_question':
            const sortContainer = document.getElementById(`preview-sort-${question.id}`);
            if (sortContainer) {
                const items = Array.from(sortContainer.querySelectorAll('.sort-item-preview'));
                return items.map(item => parseInt(item.dataset.originalIndex));
            }
            return [];
            
        case 'table_question':
            const tableAnswers = {};
            Object.keys(question.answer).forEach(key => {
                const [row, col] = key.split(',');
                const input = document.getElementById(`table-${question.id}-${row}-${col}`);
                tableAnswers[key] = input ? input.value : '';
            });
            return tableAnswers;
            
        case 'short_answer':
            const shortAnswerInput = document.getElementById(`short-answer-${question.id}`);
            return shortAnswerInput ? shortAnswerInput.value : '';
            
        case 'drag_question':
            // 拖拽题：读取每个热区里放置的素材 value
            const dragAnswers = {};
            const dragArea = document.querySelector(`.drag-play[data-drag-qid="${question.id}"]`);
            if (dragArea) {
                dragArea.querySelectorAll('.drag-play-hotspot').forEach(hs => {
                    const placed = hs.querySelector('.drag-play-drop .drag-play-item');
                    dragAnswers[hs.dataset.hotspotId] = placed ? (placed.dataset.itemValue || '') : '';
                });
            }
            return dragAnswers;
            
        default:
            return null;
    }
}

// 检查答案
function checkAnswer(question, userAnswer) {
    if (userAnswer === null || userAnswer === undefined) return false;
    
    let correctCount = 0;
    let totalCount = 0;
    
    switch(question.type) {
        case 'single_choice':
        case 'true_false':
            return userAnswer === question.answer;
            
        case 'multiple_choice':
            if (!Array.isArray(userAnswer) || !Array.isArray(question.answer)) return false;
            
            // 检查用户选择的选项数量是否与正确答案数量相同
            if (userAnswer.length !== question.answer.length) return false;
            
            // 检查每个用户选择的选项是否都在正确答案中
            const sortedUserAnswer = [...userAnswer].sort((a, b) => a - b);
            const sortedCorrectAnswer = [...question.answer].sort((a, b) => a - b);
            
            return sortedUserAnswer.every((answer, index) => answer === sortedCorrectAnswer[index]);
            
            
        case 'fill_blank': {
            if (!Array.isArray(userAnswer)) return false;
            const blanks = question.blanks || [];
            if (blanks.length === 0) return false;
            // 按空位逐空校验：学生答案命中该空任一可接受答案即该空正确
            for (let i = 0; i < blanks.length; i++) {
                const accepted = getBlankAnswers(blanks[i])
                    .map(normalizeFillAnswer)
                    .filter(function (a) { return a !== ''; });
                if (accepted.length === 0) return false;
                const studentAns = normalizeFillAnswer(userAnswer[i]);
                if (studentAns === '' || accepted.indexOf(studentAns) === -1) return false;
            }
            return true;
        }
            
        case 'matching':
            const userConnections = userAnswer;
            const correctConnections = question.answer;
            
            // 检查用户是否完成了所有连线
            if (Object.keys(userConnections).length !== Object.keys(correctConnections).length) {
                return false;
            }
            
            // 检查每个连线是否正确
            for (let leftIndex in correctConnections) {
                // 统一转换为字符串格式进行比较
                const leftIndexStr = leftIndex.toString();
                const correctRightIndex = correctConnections[leftIndex];
                const userRightIndex = userConnections[leftIndexStr];
                
                if (userRightIndex !== correctRightIndex) {
                    return false;
                }
            }
            
            return true;
            
        case 'sort_question':
            if (!Array.isArray(userAnswer) || userAnswer.length !== question.answer.length) {
                return false;
            }
            return userAnswer.every((item, index) => item === question.answer[index]);
            
        case 'table_question':
            const tableCorrectAnswers = question.answer;
            const tableUserAnswers = userAnswer || {};
            
            correctCount = 0;
            totalCount = Object.keys(tableCorrectAnswers).length;
            
            if (totalCount === 0) return false;
            
            for (let key in tableCorrectAnswers) {
                if (tableUserAnswers[key] && tableUserAnswers[key].toString().trim().toLowerCase() === tableCorrectAnswers[key].toString().trim().toLowerCase()) {
                    correctCount++;
                }
            }
            
            return correctCount === totalCount;
            
        case 'short_answer':
            // 简答题使用关键词匹配评分，这里只是检查是否有答案
            return userAnswer && userAnswer.toString().trim().length > 0;
            
        case 'drag_question':
            // 拖拽题：所有热区都放对才算答对
            const dragHotspots = question.hotspots || [];
            if (dragHotspots.length === 0) { return false; }
            for (const dh of dragHotspots) {
                const placed = (userAnswer || {})[dh.id] || '';
                if (!dh.answer || placed !== dh.answer) { return false; }
            }
            return true;
            
        default:
            return false;
    }
}

// 评分
function gradeExam(submissionData) {
    return submissionData;
}

// 修复显示提交结果的函数
function showSubmissionResult(result) {
    const previewArea = document.getElementById('previewArea');
    
    let resultHTML = `
        <div class="submission-result">
            <div class="result-title">试卷提交成功！</div>
            <div class="result-summary">
                <div class="result-item">
                    <div class="result-value">${result.summary.earnedScore}/${result.summary.totalScore}</div>
                    <div class="result-label">总分</div>
                </div>
                <div class="result-item">
                    <div class="result-value">${result.summary.correctAnswers}/${result.summary.totalQuestions}</div>
                    <div class="result-label">正确题数</div>
                </div>
                <div class="result-item">
                    <div class="result-value">${(result.summary.accuracy * 100).toFixed(1)}%</div>
                    <div class="result-label">正确率</div>
                </div>
            </div>
            <div class="result-details">
                <div class="result-details-title">题目详情</div>
    `;
    
    if (showAnswerSetting) {
        result.answers.forEach((answer, index) => {
            const isCorrectClass = answer.isCorrect ? '' : 'incorrect';
            const scoreClass = answer.earnedScore > 0 ? '' : 'zero';
            const question = examData.questions.find(q => q.id === answer.questionId);
            
            // 对于连线题，在题目详情中只显示文本
            let questionTitle = answer.questionTitle;
            if (question && question.type === 'matching') {
                // 移除图片相关的HTML内容，只保留纯文本
                questionTitle = questionTitle.replace(/<img[^>]*>/g, '');
            }
            
            resultHTML += `
                <div class="question-result ${isCorrectClass}">
                    <div class="question-result-header">
                        <div class="question-result-number">第${index + 1}题</div>
                        <div class="question-result-score ${scoreClass}">${answer.earnedScore}/${answer.score}分</div>
                    </div>
                    <div class="question-result-title">${formatRichTextForPreview(questionTitle)}</div>
                    <div class="question-result-answer">
                        <strong>你的答案:</strong> ${answer.userAnswerText || formatAnswer(answer.userAnswer, answer.questionType, question)}<br>
                        <strong>正确答案:</strong> ${answer.correctAnswerText || formatAnswer(answer.correctAnswer, answer.questionType, question)}
                    </div>
                </div>
            `;
        });
        if (result.answers.length === 0) {
            resultHTML += `
                <div class="empty-exam-message">
                    <p>试卷为空，没有题目需要作答。</p>
                </div>
            `;
        }
    } else {
        resultHTML += `
            <div class="empty-exam-message">
                <p>本次测验不显示答案与题目详情。</p>
            </div>
        `;
    }
    
    resultHTML += `
            </div>
        </div>
        <div class="preview-actions">
            <button type="button" class="preview-btn preview-btn-primary" onclick="hidePreview()">返回编辑</button>
        </div>
    `;
    
    previewArea.innerHTML = resultHTML;
    
    // 保存提交记录
    saveSubmission(result);
}

// 修复格式化答案显示函数
function formatAnswer(answer, questionType, question) {
    if (answer === null || answer === undefined) return '未作答';
    
    switch(questionType) {
        case 'single_choice':
            const singleOption = question.options[answer];
            const singleOptionData = parseOptionData(singleOption);
            return `${String.fromCharCode(65 + answer)}. ${singleOptionData.text || ''}`;
        case 'multiple_choice':
            if (Array.isArray(answer)) {
                return answer.map(index => {
                    const option = question.options[index];
                    const optionData = parseOptionData(option);
                    return `${String.fromCharCode(65 + index)}. ${optionData.text || ''}`;
                }).join('、');
            }
            return '未作答';
        case 'true_false':
            return answer ? '正确' : '错误';
        case 'fill_blank':
            if (Array.isArray(answer)) {
                return answer.map((ans, index) => {
                    if (Array.isArray(ans)) {
                        var accepted = ans.map(function (v) { return v == null ? '' : String(v); })
                            .filter(function (v) { return v.trim() !== ''; });
                        return `第${index + 1}空：${accepted.length ? accepted.join(' 或 ') : '未设置'}`;
                    }
                    return `第${index + 1}空：${(ans == null || ans === '') ? '未填写' : ans}`;
                }).join('； ');
            }
            return answer ? answer.toString() : '未作答';
        case 'matching':
            return formatMatchingAnswer(answer, question);
        case 'sort_question':
            if (Array.isArray(answer)) {
                return answer.map((index, pos) => `${pos + 1}. ${question.items[index]}`).join('； ');
            }
            return '未排序';
        case 'table_question':
            const tableAnswers = [];
            Object.keys(answer).forEach(key => {
                const [row, col] = key.split(',');
                tableAnswers.push(`${question.tableData.headers[col]}: ${answer[key]}`);
            });
            return tableAnswers.join('； ') || '未填写';
        case 'drag_question':
            if (typeof answer !== 'object') return '未作答';
            const dragTexts = (question.hotspots || []).map((h, index) => {
                const item = findDragItem(question, answer[h.id]);
                return `热区${index + 1}: ${item ? getDragItemLabel(item) : '未放置'}`;
            });
            return dragTexts.join('； ') || '未作答';
        default:
            return answer.toString();
    }
}

// 新增连线题答案格式化函数
function formatMatchingAnswer(userAnswer, question) {
    const connections = userAnswer;
    const count = Object.keys(connections).length;
    
    if (count === 0) return '未连线';
    
    let result = [];
    for (let leftIndex in connections) {
        const leftItem = question.leftItems[leftIndex];
        const leftData = parseMatchingItemData(leftItem);
        const rightIndex = connections[leftIndex];
        const rightItem = question.rightItems[rightIndex];
        const rightData = parseMatchingItemData(rightItem);
        
        // 只显示文本内容，不显示图片
        result.push(`${leftData.text} → ${rightData.text}`);
    }
    
    return result.join('； ');
}

// 保存提交数据
function saveSubmission(submissionData) {
    // 保存到localStorage
    const submissions = JSON.parse(localStorage.getItem('examSubmissions') || '[]');
    submissions.push(submissionData);
    localStorage.setItem('examSubmissions', JSON.stringify(submissions));
    
    // 在控制台打印提交数据（方便测试查看）
    //console.log('试卷提交数据:', JSON.stringify(submissionData, null, 2));
}


// 隐藏预览
function hidePreview() {
    document.getElementById('previewModal').style.display = 'none';
    // 重置连线状态
    matchingState.connections = {};
    matchingState.activeQuestion = null;
    matchingState.selectedLeft = null;
    matchingState.selectedRight = null;
}

// 更新连线题项目文本内容
function updateMatchingItemText(questionId, side, index, newText) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const currentItem = side === 'left' ? question.leftItems[index] : question.rightItems[index];
        const itemData = parseMatchingItemData(currentItem);
        
        // 更新文本，保留图片
        const newItemData = serializeMatchingItemData(newText, itemData.image);
        
        if (side === 'left') {
            question.leftItems[index] = newItemData;
        } else {
            question.rightItems[index] = newItemData;
        }
        saveExamData();
        
        // 重新渲染以更新答案设置界面
        renderQuestions();
    }
}

// ========== 排序题相关函数 ==========
function updateSortItem(questionId, index, newValue) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.items[index] = newValue;
        saveExamData();
        updateSortPreview(questionId);
    }
}

function addSortItem(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.items.push('项目' + (question.items.length + 1));
        question.answer.push(question.items.length - 1);
        saveExamData();
        renderSingleQuestionOptions(questionId);
    }
}

function deleteSortItem(questionId, index) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.items.length > 2) {
        question.items.splice(index, 1);
        // 重新调整答案数组
        question.answer = question.items.map(function(_, idx) { return idx; });
        saveExamData();
        renderSingleQuestionOptions(questionId);
    } else {
        alert('至少需要保留2个排序项目');
    }
}

function updateSortPreview(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    const previewElement = document.getElementById(`sort-preview-${questionId}`);
    if (question && previewElement) {
        previewElement.innerHTML = question.items.map((item, idx) => 
            `<span class="sort-preview-item">${idx + 1}. ${item}</span>`
        ).join('');
    }
}

// ========== 填空多答案公共辅助 ==========
// 读取某个空的可接受答案数组（兼容旧数据 { answer: 'x' }）
function getBlankAnswers(blank) {
    if (!blank) return [''];
    var list = [];
    if (Array.isArray(blank.answers)) {
        list = blank.answers.slice();
    } else if (blank.answer !== undefined && blank.answer !== null) {
        list = [blank.answer];
    }
    list = list.map(function (v) { return v == null ? '' : String(v); });
    if (list.length === 0) list = [''];
    return list;
}

// 填空答案规范化（去首尾空格 + 忽略大小写），用于判重和评分
function normalizeFillAnswer(text) {
    return (text == null ? '' : String(text)).trim().toLowerCase();
}

// 同步主答案字段 answer（取第一个答案），兼容旧版读取 blank.answer 的逻辑
function syncBlankPrimaryAnswer(blank) {
    if (!blank) return blank;
    var list = getBlankAnswers(blank);
    blank.answers = list;
    blank.answer = list.length ? list[0] : '';
    return blank;
}

// 规范化整道填空题的 blanks
function normalizeFillBlankQuestion(question) {
    if (!question || question.type !== 'fill_blank') return;
    if (!Array.isArray(question.blanks) || question.blanks.length === 0) {
        question.blanks = [{ answers: [''], answer: '' }];
    }
    question.blanks = question.blanks.map(function (blank) { return syncBlankPrimaryAnswer(blank); });
}

function normalizeAllFillBlankQuestions() {
    if (examData && Array.isArray(examData.questions)) {
        examData.questions.forEach(function (q) { normalizeFillBlankQuestion(q); });
    }
}

// 校验单道填空题：每空至少1个答案、最多10个、同一空内不能重复（不同空之间允许相同）
function validateFillBlankQuestion(question) {
    if (!question || question.type !== 'fill_blank') return '';
    var blanks = question.blanks || [];
    if (blanks.length === 0) return '至少需要设置1个空白';
    for (var i = 0; i < blanks.length; i++) {
        var raw = getBlankAnswers(blanks[i]);
        var nonEmpty = raw.map(function (v) { return String(v).trim(); })
            .filter(function (v) { return v !== ''; });
        if (nonEmpty.length === 0) return '第' + (i + 1) + '空至少需要填写1个答案';
        if (raw.length > 10) return '第' + (i + 1) + '空最多允许填写10个答案';
        var seen = {};
        for (var j = 0; j < raw.length; j++) {
            var trimmed = String(raw[j]).trim();
            if (trimmed === '') continue;
            var key = trimmed.toLowerCase();
            if (seen[key] !== undefined) {
                return '第' + (i + 1) + '空的答案「' + trimmed + '」重复了';
            }
            seen[key] = j;
        }
    }
    return '';
}

// 保存前统一校验所有填空题
function validateFillBlanksForSave() {
    if (!examData || !Array.isArray(examData.questions)) return { ok: true, message: '' };
    for (var i = 0; i < examData.questions.length; i++) {
        var q = examData.questions[i];
        if (q.type !== 'fill_blank') continue;
        normalizeFillBlankQuestion(q);
        var err = validateFillBlankQuestion(q);
        if (err) {
            return { ok: false, message: '第' + (i + 1) + '题（填空题）' + err + '，请修改后再保存。' };
        }
    }
    return { ok: true, message: '' };
}

// 学生端提交校验：同一道填空题中，学生填写的非空答案不能相同
function findStudentFillBlankDuplicate(question) {
    if (!question || question.type !== 'fill_blank') return null;
    var answers = getUserAnswer(question);
    if (!Array.isArray(answers)) return null;
    var seen = {};
    for (var i = 0; i < answers.length; i++) {
        var key = normalizeFillAnswer(answers[i]);
        if (key === '') continue;
        if (seen[key] !== undefined) {
            return { firstIndex: seen[key], duplicateIndex: i, answer: String(answers[i]).trim() };
        }
        seen[key] = i;
    }
    return null;
}

// ========== 改进的填空题相关函数 ==========
function refreshFillBlanks(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const summernoteId = `summernote-content-${questionId}`;
        let content = '';
        
        if ($(`#${summernoteId}`).length > 0) {
            content = $(`#${summernoteId}`).summernote('code') || '';
            question.title = content;
        }
        
        const tempDiv = document.createElement('div');
        tempDiv.innerHTML = content;
        const textContent = tempDiv.textContent || tempDiv.innerText || '';
        const blanks = (textContent.match(/___/g) || []).length;
        const currentBlanks = (question.blanks || []).length;
        
        if (blanks > currentBlanks) {
            if (!question.blanks) question.blanks = [];
            for (let i = currentBlanks; i < blanks; i++) {
                question.blanks.push({
                    answers: [`答案${i + 1}`],
                    answer: `答案${i + 1}`
                });
            }
        } else if (blanks < currentBlanks) {
            question.blanks = question.blanks.slice(0, blanks);
        }
        normalizeFillBlankQuestion(question);
        
        saveExamData();
        renderQuestions();
    }
}

function deleteFillBlank(questionId, blankIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.blanks && question.blanks.length > 1) {
        question.blanks.splice(blankIndex, 1);
        normalizeFillBlankQuestion(question);
        saveExamData();
        renderQuestions();
    } else {
        alert('至少需要保留1个空白');
    }
}

// ========== 表格题相关函数 ==========
function updateTableHeader(questionId, index, newValue) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.tableData.headers[index] = newValue;
        saveExamData();
    }
}

function updateTableCell(questionId, rowIndex, colIndex, newValue) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.tableData.rows[rowIndex][colIndex] = newValue;
        saveExamData();
    }
}

function toggleTableAnswer(questionId, rowIndex, colIndex, isAnswer) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const key = `${rowIndex},${colIndex}`;
        if (isAnswer) {
            // 设置为答题区域时，初始化标准答案，清空显示内容
            question.answer[key] = question.answer[key] || '';
            question.tableData.rows[rowIndex][colIndex] = ''; // 清空显示内容
        } else {
            // 取消答题区域时，删除答案设置
            delete question.answer[key];
        }
        saveExamData();
        renderQuestions();
    }
}

function updateTableAnswer(questionId, rowIndex, colIndex, newAnswer) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const key = `${rowIndex},${colIndex}`;
        question.answer[key] = newAnswer;
        saveExamData();
    }
}

function addTableRow(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const newRow = question.tableData.headers.map((_, index) => 
            index === 0 ? `行${question.tableData.rows.length + 1}` : ''
        );
        question.tableData.rows.push(newRow);
        saveExamData();
        renderQuestions();
    }
}

function deleteTableRow(questionId, rowIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.tableData.rows.length > 1) {
        question.tableData.rows.splice(rowIndex, 1);
        // 清理相关答案
        const newAnswer = {};
        Object.keys(question.answer).forEach(key => {
            const [row, col] = key.split(',').map(Number);
            if (row < rowIndex) {
                newAnswer[key] = question.answer[key];
            } else if (row > rowIndex) {
                newAnswer[`${row - 1},${col}`] = question.answer[key];
            }
        });
        question.answer = newAnswer;
        saveExamData();
        renderQuestions();
    } else {
        alert('至少需要保留1行');
    }
}

function addTableColumn(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        question.tableData.headers.push(`列${question.tableData.headers.length + 1}`);
        question.tableData.rows.forEach(row => row.push(''));
        saveExamData();
        renderQuestions();
    }
}

function deleteTableColumn(questionId, colIndex) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.tableData.headers.length > 2) {
        question.tableData.headers.splice(colIndex, 1);
        question.tableData.rows.forEach(row => row.splice(colIndex, 1));
        // 清理相关答案
        const newAnswer = {};
        Object.keys(question.answer).forEach(key => {
            const [row, col] = key.split(',').map(Number);
            if (col < colIndex) {
                newAnswer[key] = question.answer[key];
            } else if (col > colIndex) {
                newAnswer[`${row},${col - 1}`] = question.answer[key];
            }
        });
        question.answer = newAnswer;
        saveExamData();
        renderQuestions();
    } else {
        alert('至少需要保留2列');
    }
}

// ==================== 题库导入功能 ====================

let bankState = {
    banks: [],
    questions: [],
    selectedQuestions: new Set(),
    pageIndex: 1,
    pageSize: 10,
    totalPages: 0,
    total: 0
};

function initBankImport() {
    console.log('initBankImport called');
    const importFromBankBtn = document.getElementById('importFromBankBtn');
    console.log('importFromBankBtn:', importFromBankBtn);
    if (importFromBankBtn) {
        importFromBankBtn.addEventListener('click', function() {
            console.log('Button clicked');
            openBankModal();
        });
    } else {
        console.log('Button not found');
    }
}

function openBankModal() {
    console.log('openBankModal called');
    const modal = document.getElementById('bankModal');
    console.log('Modal element:', modal);
    if (modal) {
        modal.classList.add('show');
        loadBanks();
        loadBankQuestions();
    } else {
        console.log('Modal not found');
        alert('弹窗元素未找到');
    }
}

function closeBankModal() {
    document.getElementById('bankModal').classList.remove('show');
    bankState.selectedQuestions.clear();
    updateSelectedCount();
}

function loadBanks() {
    fetch('QuestionBankApi.ashx?action=getBanks')
        .then(response => response.json())
        .then(function(data) {
            if (data.needUpgrade) {
                document.getElementById('bankQuestionList').innerHTML = 
                    '<div class="bank-empty"><div class="bank-empty-icon">⚠️</div><p>题库表尚未创建</p><p style="font-size:0.875rem;">请先访问 <a href="../manager/dbupgrade.aspx" target="_blank" style="color:#3b82f6;">数据库升级页面</a> 创建题库表</p></div>';
                return;
            }
            if (data.success) {
                bankState.banks = data.data;
                var select = document.getElementById('bankSelect');
                select.innerHTML = '<option value="0">全部题库</option>';
                if (data.data && data.data.length > 0) {
                    data.data.forEach(function(bank) {
                        select.innerHTML += '<option value="' + bank.bankId + '">' + bank.bankName + ' (' + bank.questionCount + '题)</option>';
                    });
                } else {
                    select.innerHTML = '<option value="0">暂无题库</option>';
                }
            }
        })
        .catch(function(err) {
            console.error('加载题库列表失败:', err);
            document.getElementById('bankQuestionList').innerHTML = '<div class="bank-empty"><div class="bank-empty-icon">❌</div><p>加载失败，请刷新重试</p></div>';
        });
}

function loadBankQuestions(page) {
    page = page || 1;
    bankState.pageIndex = page;
    var bankId = document.getElementById('bankSelect').value;
    var questionType = document.getElementById('questionTypeFilter').value;
    var difficulty = document.getElementById('difficultyFilter').value;
    var keyword = document.getElementById('keywordFilter').value;
    
    var url = 'QuestionBankApi.ashx?action=getQuestions&bankId=' + bankId + '&pageIndex=' + page + '&pageSize=' + bankState.pageSize;
    if (questionType && questionType !== '0') url += '&questionType=' + questionType;
    if (difficulty && difficulty !== '0') url += '&difficulty=' + difficulty;
    if (keyword) url += '&keyword=' + encodeURIComponent(keyword);
    
    document.getElementById('bankQuestionList').innerHTML = '<div class="bank-loading">加载中...</div>';
    
    fetch(url)
        .then(response => response.json())
        .then(function(data) {
            if (data.needUpgrade) {
                document.getElementById('bankQuestionList').innerHTML = 
                    '<div class="bank-empty"><div class="bank-empty-icon">⚠️</div><p>题库表尚未创建</p><p style="font-size:0.875rem;">请先访问 <a href="../manager/dbupgrade.aspx" target="_blank" style="color:#3b82f6;">数据库升级页面</a> 创建题库表</p></div>';
                return;
            }
            if (data.success) {
                bankState.questions = data.data;
                bankState.total = data.total;
                bankState.totalPages = data.totalPages;
                renderQuestionList();
                renderPagination();
            } else {
                document.getElementById('bankQuestionList').innerHTML = '<div class="bank-empty"><div class="bank-empty-icon">📭</div><p>' + (data.message || '加载失败') + '</p></div>';
            }
        })
        .catch(function(err) {
            console.error('加载题目列表失败:', err);
            document.getElementById('bankQuestionList').innerHTML = '<div class="bank-empty"><div class="bank-empty-icon">❌</div><p>加载失败，请刷新重试</p></div>';
        });
}

function renderQuestionList() {
    var container = document.getElementById('bankQuestionList');
    
    if (bankState.questions.length === 0) {
        container.innerHTML = '<div class="bank-empty"><div class="bank-empty-icon">📭</div><p>暂无题目</p></div>';
        return;
    }
    
    var html = '';
    bankState.questions.forEach(function(q) {
        var isSelected = bankState.selectedQuestions.has(q.questionId);
        var diffClass = q.difficulty === 1 ? 'easy' : (q.difficulty === 2 ? 'medium' : 'hard');
        
        html += '<div class="bank-question-item ' + (isSelected ? 'selected' : '') + '" onclick="toggleQuestion(' + q.questionId + ')">';
        html += '<div class="bank-question-checkbox">';
        html += '<input type="checkbox" ' + (isSelected ? 'checked' : '') + ' onclick="event.stopPropagation(); toggleQuestion(' + q.questionId + ')">';
        html += '</div>';
        html += '<div class="bank-question-content">';
        html += '<div class="bank-question-meta">';
        html += '<span class="bank-question-type">' + q.questionTypeName + '</span>';
        html += '<span class="bank-question-difficulty ' + diffClass + '">' + q.difficultyName + '</span>';
        html += '</div>';
        html += '<div class="bank-question-text">' + stripHtmlKeepTable(q.questionText || q.questionContent || '', false) + '</div>';
        html += '</div></div>';
    });
    
    container.innerHTML = html;
}

function renderPagination() {
    var container = document.getElementById('bankPagination');
    
    if (bankState.totalPages <= 1) {
        container.innerHTML = '<span>共 ' + bankState.total + ' 题</span>';
        return;
    }
    
    var html = '<button type="button" onclick="loadBankQuestions(' + (bankState.pageIndex - 1) + ')" ' + (bankState.pageIndex <= 1 ? 'disabled' : '') + '>上一页</button>';
    
    var startPage = Math.max(1, bankState.pageIndex - 2);
    var endPage = Math.min(bankState.totalPages, bankState.pageIndex + 2);
    
    for (var i = startPage; i <= endPage; i++) {
        html += '<button type="button" onclick="loadBankQuestions(' + i + ')" class="' + (i === bankState.pageIndex ? 'active' : '') + '">' + i + '</button>';
    }
    
    html += '<button type="button" onclick="loadBankQuestions(' + (bankState.pageIndex + 1) + ')" ' + (bankState.pageIndex >= bankState.totalPages ? 'disabled' : '') + '>下一页</button>';
    html += '<span>共 ' + bankState.total + ' 题</span>';
    
    container.innerHTML = html;
}

function toggleQuestion(questionId) {
    if (bankState.selectedQuestions.has(questionId)) {
        bankState.selectedQuestions.delete(questionId);
    } else {
        bankState.selectedQuestions.add(questionId);
    }
    updateSelectedCount();
    renderQuestionList();
}

function toggleSelectAll() {
    var selectAll = document.getElementById('selectAllQuestions');
    if (selectAll.checked) {
        bankState.questions.forEach(function(q) { bankState.selectedQuestions.add(q.questionId); });
    } else {
        bankState.questions.forEach(function(q) { bankState.selectedQuestions.delete(q.questionId); });
    }
    updateSelectedCount();
    renderQuestionList();
}

function updateSelectedCount() {
    document.getElementById('selectedCount').textContent = bankState.selectedQuestions.size;
}

function searchQuestions(event) {
    if (event.key === 'Enter') {
        loadBankQuestions(1);
    }
}

function importSelectedQuestions() {
    if (bankState.selectedQuestions.size === 0) {
        alert('请先选择要导入的题目');
        return;
    }
    
    var questionIds = Array.from(bankState.selectedQuestions).join(',');
    
    fetch('QuestionBankApi.ashx?action=importQuestions&questionIds=' + questionIds)
        .then(response => response.json())
        .then(function(data) {
            if (data.success && data.data) {
                data.data.forEach(function(q) {
                    var newQuestion = convertToExamQuestion(q);
                    examData.questions.push(newQuestion);
                });
                saveExamData();
                renderQuestions();
                closeBankModal();
                alert('成功导入 ' + data.data.length + ' 道题目');
            } else {
                alert('导入失败：' + (data.message || '未知错误'));
            }
        })
        .catch(function(err) {
            console.error('导入题目失败:', err);
            alert('导入失败，请重试');
        });
}

function convertToExamQuestion(dbQuestion) {
    var questionId = 'q_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
    
    var newQuestion = {
        id: questionId,
        type: dbQuestion.questionType,
        title: dbQuestion.questionContent || dbQuestion.questionTitle || '',
        score: dbQuestion.score || 5
    };
    
    switch(dbQuestion.questionType) {
        case 'single_choice':
            newQuestion.options = dbQuestion.options || ['', '', '', ''];
            newQuestion.answer = 0;
            if (Array.isArray(dbQuestion.options) && dbQuestion.options.length > 0) {
                newQuestion.options = dbQuestion.options.map(function(opt) {
                    var optText = opt.content || opt.Content || opt.label || opt.Label || opt;
                    var optImage = opt.image || opt.Image || null;
                    if (optImage) {
                        return JSON.stringify({ text: optText, image: optImage });
                    }
                    return optText;
                });
                var correctIdx = dbQuestion.options.findIndex(function(opt) {
                    return opt.isCorrect || opt.IsCorrect;
                });
                if (correctIdx >= 0) {
                    newQuestion.answer = correctIdx;
                } else if (dbQuestion.answer) {
                    // 兜底：从answer字段推断正确答案（格式："A", "B", "C"...）
                    var ans = dbQuestion.answer.toString().trim().toUpperCase();
                    var letterIdx = { 'A': 0, 'B': 1, 'C': 2, 'D': 3, 'E': 4, 'F': 5 }[ans];
                    if (letterIdx !== undefined) newQuestion.answer = letterIdx;
                }
            }
            break;
        case 'multiple_choice':
            newQuestion.options = dbQuestion.options || ['', '', '', ''];
            newQuestion.answer = [];
            if (Array.isArray(dbQuestion.options) && dbQuestion.options.length > 0) {
                newQuestion.options = dbQuestion.options.map(function(opt) {
                    var optText = opt.content || opt.Content || opt.label || opt.Label || opt;
                    var optImage = opt.image || opt.Image || null;
                    if (optImage) {
                        return JSON.stringify({ text: optText, image: optImage });
                    }
                    return optText;
                });
                newQuestion.answer = dbQuestion.options
                    .map(function(opt, idx) { return (opt.isCorrect || opt.IsCorrect) ? idx : -1; })
                    .filter(function(idx) { return idx >= 0; });
                if (newQuestion.answer.length === 0 && dbQuestion.answer) {
                    // 兜底：从answer字段推断正确答案（格式："A,B,C"）
                    var letters = dbQuestion.answer.toString().split(/[,，]/);
                    var lm = { 'A': 0, 'B': 1, 'C': 2, 'D': 3, 'E': 4, 'F': 5 };
                    newQuestion.answer = letters
                        .map(function(l) { return lm[l.trim().toUpperCase()]; })
                        .filter(function(idx) { return idx !== undefined; });
                }
            }
            break;
        case 'true_false':
            newQuestion.answer = dbQuestion.answer === '对' || dbQuestion.answer === true;
            break;
        case 'fill_blank':
            newQuestion.blanks = [];
            // 题库格式：| 分隔不同空，## 分隔同一空的多个答案
            var pushFillBlankFromBank = function(ans) {
                var list = (ans == null ? '' : String(ans)).split('##').map(function(v) { return v.trim(); });
                if (list.length === 0) list = [''];
                if (list.length > 10) list = list.slice(0, 10);
                newQuestion.blanks.push({ answers: list, answer: list[0] || '' });
            };
            if (Array.isArray(dbQuestion.answer)) {
                dbQuestion.answer.forEach(function(ans) { pushFillBlankFromBank(ans); });
            } else if (typeof dbQuestion.answer === 'string') {
                dbQuestion.answer.split('|').forEach(function(ans) { pushFillBlankFromBank(ans); });
            }
            if (newQuestion.blanks.length === 0) {
                newQuestion.blanks = [{ answers: [''], answer: '' }];
            }
            break;
        case 'short_answer':
            newQuestion.answer = dbQuestion.answer || '';
            newQuestion.keywords = [];
            newQuestion.keywordThreshold = 60;
            break;
        case 'matching':
            newQuestion.leftItems = [];
            newQuestion.rightItems = [];
            newQuestion.answer = {};
            break;
        case 'sort_question':
            newQuestion.items = [];
            newQuestion.answer = [];
            break;
        default:
            newQuestion.answer = dbQuestion.answer || '';
    }
    
    return newQuestion;
}

function stripHtml(html) {
    if (!html) return '';
    var result = html.replace(/<[^>]*>/g, '');
    result = result.replace(/&nbsp;/g, ' ');
    result = result.replace(/&lt;/g, '<');
    result = result.replace(/&gt;/g, '>');
    result = result.replace(/&amp;/g, '&');
    if (result.length > 100) result = result.substring(0, 100) + '...';
    return result;
}

function stripHtmlKeepTable(html, stripStyle) {
    if (!html) return '';
    var result = html;
    
    result = result.replace(/<\/?(?!(table|tr|td|th|thead|tbody|tfoot|caption)\b)[^>]*>/gi, '');
    
    if (stripStyle) {
        result = result.replace(/<([a-zA-Z]+)\b[^>]*>/g, '<$1>');
    }
    
    result = result.replace(/&nbsp;/g, ' ');
    result = result.replace(/&lt;/g, '<');
    result = result.replace(/&gt;/g, '>');
    result = result.replace(/&amp;/g, '&');
    
    return result;
}

// 初始化应用
window.onload = function() {
    init();
    initBankImport();
    
    // 初始化代码高亮（如果 highlight.js 已加载）
    if (typeof hljs !== 'undefined') {
        hljs.configure({
            languages: ['javascript', 'python', 'java', 'cpp', 'html', 'css', 'sql']
        });
    }
};

// ==================== 图片上传功能 ====================

/**
 * 图片上传配置
 */
const ImageUploadConfig = {
    uploadUrl: 'upimg.ashx?action=image',
    maxFileSize: 5 * 1024 * 1024, // 5MB
    allowedTypes: ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/bmp']
};

/**
 * 通用图片上传函数
 * @param {File} file - 要上传的文件
 * @param {Function} onSuccess - 成功回调函数
 * @param {Function} onError - 错误回调函数
 * @param {Function} onProgress - 进度回调函数（可选）
 */
function uploadImage(file, onSuccess, onError, onProgress) {
    // 验证文件
    if (!validateImageFile(file)) {
        if (onError) onError('文件验证失败');
        return;
    }
    
    // 创建FormData
    const formData = new FormData();
    formData.append('file', file);
    
    // 创建XMLHttpRequest
    const xhr = new XMLHttpRequest();
    
    // 监听上传进度
    if (onProgress && xhr.upload) {
        xhr.upload.addEventListener('progress', function(e) {
            if (e.lengthComputable) {
                const percentComplete = (e.loaded / e.total) * 100;
                onProgress(percentComplete);
            }
        });
    }
    
    // 监听响应
    xhr.addEventListener('load', function() {
        if (xhr.status === 200) {
            const response = xhr.responseText.trim();
            if (response.startsWith('ERROR:')) {
                // 错误响应
                const errorMessage = response.substring(6); // 移除 "ERROR:" 前缀
                if (onError) onError(errorMessage);
            } else {
                // 成功响应，直接返回图片路径字符串
                if (onSuccess) onSuccess(response);
            }
        } else {
            if (onError) onError('网络错误：' + xhr.status);
        }
    });
    
    // 监听错误
    xhr.addEventListener('error', function() {
        if (onError) onError('网络连接失败');
    });
    
    // 发送请求
    xhr.open('POST', ImageUploadConfig.uploadUrl, true);
    xhr.send(formData);
}

/**
 * 验证图片文件
 * @param {File} file - 要验证的文件
 * @returns {boolean} - 验证结果
 */
function validateImageFile(file) {
    if (!file) {
        alert('请选择文件');
        return false;
    }
    
    // 检查文件大小
    if (file.size > ImageUploadConfig.maxFileSize) {
        alert('文件大小不能超过5MB');
        return false;
    }
    
    // 检查文件类型
    if (ImageUploadConfig.allowedTypes.indexOf(file.type) === -1) {
        alert('只支持 JPG、PNG、GIF、BMP 格式的图片');
        return false;
    }
    
    return true;
}

/**
 * 上传图片到服务器（用于富文本编辑器）
 * @param {File} file - 要上传的文件
 * @param {string} questionId - 题目ID
 */
function uploadImageToServer(file, questionId) {
    // 验证文件
    if (!validateImageFile(file)) {
        return;
    }
    
    uploadImage(file,
        function(response) {
            // 上传成功 - response是文件名，需要补全完整路径
            const fullImageUrl = getImageUrl(response);
            const imageHtml = `<img src="${fullImageUrl}">`;
            $(`#summernote-content-${questionId}`).summernote('pasteHTML', imageHtml);
        },
        function(error) {
            // 上传失败 - 显示错误信息
            alert('图片上传失败：' + error);
        }
    );
}

/**
 * 获取图片URL（补全完整路径）
 * @param {string} fileName - 图片文件名
 * @returns {string} - 完整的图片URL
 */
function getImageUrl(fileName) {
    if (!fileName) return '';
    // 完整 URL 或站点绝对路径直接返回
    if (fileName.startsWith('http')) return fileName;
    if (fileName.startsWith('/')) return fileName;
    // 其余视为 uploads 下的相对路径（可能是 业务域/年/月/文件名）
    return '../webform/uploads/' + fileName;
}

/**
 * 处理选项图片上传
 * @param {string} questionId - 题目ID
 * @param {number} optionIndex - 选项索引
 * @param {HTMLInputElement} input - 文件输入元素
 */
function handleOptionImageUpload(questionId, optionIndex, input) {
    const file = input.files[0];
    if (!file) return;
    
    // 显示上传进度
    showUploadProgress(questionId, optionIndex, 'option');
    
    uploadImage(file, 
        function(response) {
            // 上传成功 - response直接是图片路径
            hideUploadProgress(questionId, optionIndex, 'option');
            updateOptionImage(questionId, optionIndex, response);
            input.value = ''; // 清空文件输入
        },
        function(error) {
            // 上传失败
            hideUploadProgress(questionId, optionIndex, 'option');
            alert('图片上传失败：' + error);
            input.value = ''; // 清空文件输入
        },
        function(progress) {
            // 更新进度
            updateUploadProgress(questionId, optionIndex, 'option', progress);
        }
    );
}

/**
 * 处理连线题图片上传
 * @param {string} questionId - 题目ID
 * @param {string} side - 'left' 或 'right'
 * @param {number} itemIndex - 项目索引
 * @param {HTMLInputElement} input - 文件输入元素
 */
function handleImageUpload(questionId, side, itemIndex, input) {
    const file = input.files[0];
    if (!file) return;
    
    // 显示上传进度
    showUploadProgress(questionId, itemIndex, 'matching_' + side);
    
    uploadImage(file,
        function(response) {
            // 上传成功 - response直接是图片路径
            hideUploadProgress(questionId, itemIndex, 'matching_' + side);
            updateMatchingItemImage(questionId, side, itemIndex, response);
            input.value = ''; // 清空文件输入
        },
        function(error) {
            // 上传失败
            hideUploadProgress(questionId, itemIndex, 'matching_' + side);
            alert('图片上传失败：' + error);
            input.value = ''; // 清空文件输入
        },
        function(progress) {
            // 更新进度
            updateUploadProgress(questionId, itemIndex, 'matching_' + side, progress);
        }
    );
}

/**
 * 更新选项图片
 * @param {string} questionId - 题目ID
 * @param {number} optionIndex - 选项索引
 * @param {string} imagePath - 图片相对路径
 */
function updateOptionImage(questionId, optionIndex, imagePath) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question && question.options) {
        // 更新选项数据，支持图片信息
        const option = question.options[optionIndex];
        const optionData = parseOptionData(option);
        optionData.image = imagePath;
        
        // 重新组合选项数据
        question.options[optionIndex] = optionData.text + (imagePath ? `||IMG:${imagePath}` : '');
        
        saveExamData();
        renderQuestions();
    }
}

/**
 * 更新连线题项目图片
 * @param {string} questionId - 题目ID
 * @param {string} side - 'left' 或 'right'
 * @param {number} itemIndex - 项目索引
 * @param {string} imagePath - 图片相对路径
 */
function updateMatchingItemImage(questionId, side, itemIndex, imagePath) {
    const question = examData.questions.find(q => q.id === questionId);
    if (question) {
        const items = side === 'left' ? question.leftItems : question.rightItems;
        if (items && items[itemIndex] !== undefined) {
            const itemData = parseMatchingItemData(items[itemIndex]);
            itemData.image = imagePath;
            
            // 重新组合项目数据
            items[itemIndex] = itemData.text + (imagePath ? `||IMG:${imagePath}` : '');
            
            saveExamData();
            renderQuestions();
        }
    }
}

/**
 * 删除选项图片
 * @param {string} questionId - 题目ID
 * @param {number} optionIndex - 选项索引
 */
function removeOptionImage(questionId, optionIndex) {
    if (confirm('确定要删除这张图片吗？')) {
        const question = examData.questions.find(q => q.id === questionId);
        if (question && question.options) {
            const optionData = parseOptionData(question.options[optionIndex]);
            if (optionData.image) {
                deleteServerImage(optionData.image);
            }
        }
        updateOptionImage(questionId, optionIndex, null);
    }
}

/**
 * 删除连线题项目图片
 * @param {string} questionId - 题目ID
 * @param {string} side - 'left' 或 'right'
 * @param {number} itemIndex - 项目索引
 */
function removeMatchingItemImage(questionId, side, itemIndex) {
    if (confirm('确定要删除这张图片吗？')) {
        const question = examData.questions.find(q => q.id === questionId);
        if (question) {
            const currentItem = side === 'left' ? question.leftItems[itemIndex] : question.rightItems[itemIndex];
            const itemData = parseMatchingItemData(currentItem);
            if (itemData.image) {
                deleteServerImage(itemData.image);
            }
        }
        updateMatchingItemImage(questionId, side, itemIndex, null);
    }
}

function deleteServerImage(fileName) {
    if (!fileName) return;
    var xhr = new XMLHttpRequest();
    xhr.open('GET', 'upimg.ashx?action=delete&file=' + encodeURIComponent(fileName), true);
    xhr.send();
}

/**
 * 显示上传进度
 * @param {string} questionId - 题目ID
 * @param {number} index - 索引
 * @param {string} type - 类型
 */
function showUploadProgress(questionId, index, type) {
    const progressId = `upload-progress-${questionId}-${index}-${type}`;
    
    // 移除已存在的进度条
    const existingProgress = document.getElementById(progressId);
    if (existingProgress) {
        existingProgress.remove();
    }
    
    // 创建进度条
    const progressDiv = document.createElement('div');
    progressDiv.id = progressId;
    progressDiv.className = 'upload-progress';
    progressDiv.innerHTML = `
        <div class="upload-progress-bar">
            <div class="upload-progress-fill" style="width: 0%"></div>
        </div>
        <div class="upload-progress-text">上传中... 0%</div>
    `;
    
    // 找到合适的位置插入进度条
    let targetElement;
    if (type === 'option') {
        targetElement = document.querySelector(`#option-${questionId}-${index}`);
    } else if (type.startsWith('matching_')) {
        const side = type.split('_')[1];
        targetElement = document.querySelector(`#image-input-${side}-${questionId}-${index}`);
        if (targetElement) {
            targetElement = targetElement.parentElement;
        }
    }
    
    if (targetElement) {
        targetElement.appendChild(progressDiv);
    }
}

/**
 * 更新上传进度
 * @param {string} questionId - 题目ID
 * @param {number} index - 索引
 * @param {string} type - 类型
 * @param {number} progress - 进度百分比
 */
function updateUploadProgress(questionId, index, type, progress) {
    const progressId = `upload-progress-${questionId}-${index}-${type}`;
    const progressDiv = document.getElementById(progressId);
    
    if (progressDiv) {
        const progressFill = progressDiv.querySelector('.upload-progress-fill');
        const progressText = progressDiv.querySelector('.upload-progress-text');
        
        if (progressFill) {
            progressFill.style.width = progress + '%';
        }
        if (progressText) {
            progressText.textContent = `上传中... ${Math.round(progress)}%`;
        }
    }
}

/**
 * 隐藏上传进度
 * @param {string} questionId - 题目ID
 * @param {number} index - 索引
 * @param {string} type - 类型
 */
function hideUploadProgress(questionId, index, type) {
    const progressId = `upload-progress-${questionId}-${index}-${type}`;
    const progressDiv = document.getElementById(progressId);
    
    if (progressDiv) {
        progressDiv.remove();
    }
}

/**
 * 解析选项数据（支持图片）
 * @param {string} optionText - 选项文本
 * @returns {Object} - 解析后的选项数据
 */
function parseOptionData(optionText) {
    if (typeof optionText !== 'string') {
        return { text: optionText, image: null };
    }
    
    // 尝试解析 JSON 格式: {"text":"xxx","image":"/path"}
    if (optionText.startsWith('{')) {
        try {
            var parsed = JSON.parse(optionText);
            return {
                text: parsed.text || parsed.Text || '',
                image: parsed.image || parsed.Image || null
            };
        } catch(e) {
            // 不是有效 JSON，继续往下走
        }
    }
    
    // 兼容旧格式: text||IMG:/path
    const parts = optionText.split('||IMG:');
    return {
        text: parts[0] || '',
        image: parts[1] || null
    };
}

/**
 * 解析连线题项目数据（支持图片）
 * @param {string} itemText - 项目文本
 * @returns {Object} - 解析后的项目数据
 */
function parseMatchingItemData(itemText) {
    if (typeof itemText !== 'string') {
        return { text: itemText, image: null };
    }
    
    const parts = itemText.split('||IMG:');
    return {
        text: parts[0] || '',
        image: parts[1] || null
    };
}

// 测试连线题答案检查（调试用）
function debugMatchingAnswer(questionId) {
    const question = examData.questions.find(q => q.id === questionId);
    if (!question || question.type !== 'matching') {
        console.log('不是连线题或题目不存在');
        return;
    }
    
    const userAnswer = matchingState.connections[questionId] || {};
    const correctAnswer = question.answer;
    
    console.log('=== 连线题答案调试 ===');
    console.log('题目ID:', questionId);
    console.log('正确答案:', correctAnswer);
    console.log('用户答案:', userAnswer);
    console.log('正确答案键类型:', Object.keys(correctAnswer).map(k => typeof k));
    console.log('用户答案键类型:', Object.keys(userAnswer).map(k => typeof k));
    
    // 逐个检查连线
    for (let leftIndex in correctAnswer) {
        const leftIndexStr = leftIndex.toString();
        const correctRightIndex = correctAnswer[leftIndex];
        const userRightIndex = userAnswer[leftIndexStr];
        
        console.log(`左侧${leftIndex} -> 正确:${correctRightIndex}, 用户:${userRightIndex}, 匹配:${userRightIndex === correctRightIndex}`);
    }
    
    const isCorrect = checkAnswer(question, userAnswer);
    console.log('最终结果:', isCorrect);
}

// 调试所有连线题的答案设置
function debugAllMatchingQuestions() {
    console.log('=== 所有连线题答案调试 ===');
    const matchingQuestions = examData.questions.filter(q => q.type === 'matching');
    
    if (matchingQuestions.length === 0) {
        console.log('当前试卷中没有连线题');
        return;
    }
    
    matchingQuestions.forEach((question, index) => {
        console.log(`\n连线题 ${index + 1}:`);
        console.log('题目:', question.title.replace(/<[^>]*>/g, ''));
        console.log('左侧项目:', question.leftItems.map(item => item.split('||')[0]));
        console.log('右侧项目:', question.rightItems);
        console.log('当前答案:', question.answer);
        
        const isOneToOne = checkIfOneToOneMapping(question.answer, question.leftItems.length, question.rightItems.length);
        console.log('是否一一对应:', isOneToOne);
        
        if (!isOneToOne) {
            console.log('❌ 需要修复');
        } else {
            console.log('✅ 答案正确');
        }
    });
}

// 在浏览器控制台中可以调用：debugMatchingAnswer('题目ID') 或 debugAllMatchingQuestions()
