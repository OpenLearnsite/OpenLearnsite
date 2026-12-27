const lid = document.getElementById('HiddenLid').value;
const done = document.getElementById('HiddenDone').value;
const cid = document.getElementById('HiddenCid').value;
const eid = document.getElementById('HiddenEid').value;
const Examjson = document.getElementById('HiddenExamjson').value;
// StudentAnswersRaw 直接在 script 标签中定义，已经是解析后的 JavaScript 对象
let studentAnswers = null;
if (typeof StudentAnswersRaw !== 'undefined' && StudentAnswersRaw !== null) {
    studentAnswers = StudentAnswersRaw;
} else {
    // 兼容性：如果没有 script 标签中的变量，尝试从 hidden input 获取
    const hiddenInput = document.getElementById('HiddenStudentAnswers');
    if (hiddenInput) {
        try {
            studentAnswers = JSON.parse(hiddenInput.value);
        } catch (e) {
            // 解析失败，保持 null
        }
    }
}
const jsonData = decodeURIComponent(atob(Examjson));

// 读取乱序设置
var eorderSettingRaw = (typeof EorderSettingRaw !== 'undefined' && EorderSettingRaw !== null) ? EorderSettingRaw : null;
var eorderSetting = {};
if (eorderSettingRaw) {
    try { eorderSetting = typeof eorderSettingRaw === 'string' ? JSON.parse(eorderSettingRaw) : eorderSettingRaw; } catch(e) {}
}
var shuffleQuestions = eorderSetting.sq === true;
var shuffleOptions = eorderSetting.so === true;
// 显示答案：选中时学生交卷后显示答案与题目详情，未选中只显示成绩
var showAnswerSetting = eorderSetting.sa === true;
// 允许订正：缺省允许；未选中时隐藏订正按钮并禁止订正
var allowCorrectSetting = eorderSetting.ac !== false;
// 学生已完成答题时恢复原始顺序显示
if (done === '1') {
    shuffleQuestions = false;
    shuffleOptions = false;
}

let examData = {
    eid: eid,
    cid: cid,
    timestamp: null,
    title: "信息科技测验",
    description: "请仔细阅读题目并作答",
    enableAiAssessment: false,
    questions: []
};

// 连线题状态管理
let matchingState = {
    activeQuestion: null,
    selectedLeft: null,
    selectedRight: null,
    connections: {},
    tempLine: null
};

// 提交结果
let submissionResult = null;
const startTimestamp = Date.now();
let studentInfo = {};
if (typeof StudentInfoRaw !== 'undefined' && StudentInfoRaw !== null) {
    studentInfo = StudentInfoRaw;
}
// 初始化
document.addEventListener('DOMContentLoaded', function() {
    loadExamData();
    syncAssessmentCopy();
    
    // 同步教师乱序复选框状态
    var sqCb = document.getElementById('previewShuffleQuestionsCb');
    var soCb = document.getElementById('previewShuffleOptionsCb');
    var saCb = document.getElementById('previewShowAnswerCb');
    var acCb = document.getElementById('previewAllowCorrectCb');
    if (sqCb) sqCb.checked = shuffleQuestions;
    if (soCb) soCb.checked = shuffleOptions;
    if (saCb) saCb.checked = showAnswerSetting;
    if (acCb) acCb.checked = allowCorrectSetting;
    
    renderExam();
    setupEventListeners();
    initCodeHighlighting();
    
    // 教师端切换乱序时重新渲染并保存
    if (sqCb) {
        sqCb.addEventListener('change', function() {
            shuffleQuestions = this.checked;
            renderExam();
            saveEorderSetting();
        });
    }
    if (soCb) {
        soCb.addEventListener('change', function() {
            shuffleOptions = this.checked;
            renderExam();
            saveEorderSetting();
        });
    }
    if (saCb) {
        saCb.addEventListener('change', function() {
            showAnswerSetting = this.checked;
            saveEorderSetting();
        });
    }
    if (acCb) {
        acCb.addEventListener('change', function() {
            allowCorrectSetting = this.checked;
            saveEorderSetting();
            syncCorrectButton();
        });
    }
    
    // 如果已答题，设置学生答案并检查订正状态
    if (done === '1') {
        setTimeout(function() {
            // 尝试设置学生答案
            if (studentAnswers) {
                setStudentAnswers(studentAnswers);
            }
            
            // 检查是否已订正，并按「允许订正」开关同步订正按钮
            const hiddenIsRev = document.getElementById('HiddenIsRev');
            const isRev = hiddenIsRev ? hiddenIsRev.value : 'false';
            syncCorrectButton();
            
            // 自动显示正确答案（仅开启「显示答案」时）
            if (isRev === 'true' && showAnswerSetting) { showCorrectAnswers(); }
        }, 500);
    }
});

function getAssessmentCopy(enableAi) {
    return enableAi ? {
        loadingTitle: '正在提交测验并生成 AI 评估',
        loadingDesc: '系统正在提交测验结果，请稍候。',
        summaryLabel: 'AI 简短反馈'
    } : {
        loadingTitle: '正在提交测验并生成规则评估摘要',
        loadingDesc: '系统正在提交测验结果，并生成规则评估摘要，请稍候。',
        summaryLabel: '规则评估摘要'
    };
}

function syncAssessmentCopy() {
    var copy = getAssessmentCopy(!!examData.enableAiAssessment);
    var loadingTitle = document.getElementById('examAiLoadingTitle');
    var loadingDesc = document.getElementById('examAiLoadingDesc');
    var summaryLabel = document.getElementById('examAiSummaryLabel');

    if (loadingTitle) loadingTitle.textContent = copy.loadingTitle;
    if (loadingDesc) loadingDesc.textContent = copy.loadingDesc;
    if (summaryLabel) summaryLabel.textContent = copy.summaryLabel;
}

// 设置学生答案（用于已答题时的回显）
function setStudentAnswers(answerData) {
    if (!answerData || !answerData.answers) return;

    var answers = answerData.answers;
    for (var i = 0; i < answers.length; i++) {
        var answer = answers[i];
        var questionId = answer.questionId;
        var userAnswer = answer.userAnswer;
        var questionType = answer.questionType;
        var isCorrect = answer.isCorrect;

        if (userAnswer === null || userAnswer === undefined) continue;

        var questionContainer = document.querySelector('.preview-question[data-question-id="' + questionId + '"]');
        if (!questionContainer) {
            questionContainer = document.querySelector('.preview-question');
        }
        if (questionContainer) {
            if (isCorrect) {
                questionContainer.style.backgroundColor = 'rgba(144, 238, 144, 0.3)';
            } else {
                questionContainer.style.backgroundColor = 'rgba(255, 182, 193, 0.3)';
            }
        }

        switch (questionType) {
            case 'single_choice':
                var singleIndex = parseInt(userAnswer);
                if (!isNaN(singleIndex)) {
                    var radioId = 'q_' + questionId + '_' + singleIndex;
                    var radio = document.getElementById(radioId);
                    if (radio) {
                        radio.checked = true;
                        // 如果答错了，标记错误选项为红色
                        if (!isCorrect) {
                            radio.parentElement.style.color = 'red';
                            radio.parentElement.style.fontWeight = 'bold';
                        }
                    }
                }
                break;

            case 'multiple_choice':
                if (Array.isArray(userAnswer)) {
                    for (var j = 0; j < userAnswer.length; j++) {
                        var checkboxId = 'q_' + questionId + '_' + userAnswer[j];
                        var checkbox = document.getElementById(checkboxId);
                        if (checkbox) {
                            checkbox.checked = true;
                            // 如果答错了，标记错误选项为红色
                            if (!isCorrect) {
                                checkbox.parentElement.style.color = 'red';
                                checkbox.parentElement.style.fontWeight = 'bold';
                            }
                        }
                    }
                }
                break;

            case 'true_false':
                var tfValue = userAnswer.toString().toLowerCase();
                var tfRadio = document.getElementById('q_' + questionId + '_' + tfValue);
                if (tfRadio) {
                    tfRadio.checked = true;
                    // 如果答错了，标记错误选项为红色
                    if (!isCorrect) {
                        tfRadio.parentElement.style.color = 'red';
                        tfRadio.parentElement.style.fontWeight = 'bold';
                    }
                }
                break;
                
            case 'fill_blank':
                if (Array.isArray(userAnswer)) {
                    var blanks = document.querySelectorAll('.fill-blank-input[id^="fill-blank-' + questionId + '"]');
                    for (var k = 0; k < blanks.length; k++) {
                        if (userAnswer[k] !== undefined) {
                            blanks[k].value = userAnswer[k];
                        }
                    }
                }
                break;
                
            case 'short_answer':
                var textarea = document.getElementById('short-answer-' + questionId);
                if (textarea) textarea.value = userAnswer.toString();
                break;
                
            case 'matching':
                // 连线题：{ leftIndex: rightIndex, ... }
                if (typeof userAnswer === 'object' && userAnswer !== null) {
                    matchingState.connections[questionId] = userAnswer;
                    // 渲染连线
                    var matchingContainer = document.getElementById('preview-matching-' + questionId);
                    if (matchingContainer) {
                        var svg = matchingContainer.querySelector('svg');
                        if (svg) {
                            // 清空现有连线
                            const lines = svg.querySelectorAll('.matching-line');
                            lines.forEach(line => line.remove());
                            
                            // 重新创建连线
                            Object.keys(userAnswer).forEach(leftIndexStr => {
                                const leftIndex = parseInt(leftIndexStr);
                                const rightIndex = userAnswer[leftIndexStr];
                                createConnection(questionId, leftIndex, rightIndex, svg);
                            });
                        }
                    }
                }
                break;
                
            case 'sort_question':
                // 排序题：[originalIndex1, originalIndex2, ...]
                if (Array.isArray(userAnswer)) {
                    var sortContainer = document.getElementById('preview-sort-' + questionId);
                    if (sortContainer) {
                        var sortItemsContainer = sortContainer.querySelector('.sort-items-preview');
                        var sortItems = Array.from(sortItemsContainer.querySelectorAll('.sort-item-preview'));
                        // 按照用户答案重新排序
                        userAnswer.forEach((originalIndex, displayIndex) => {
                            var item = sortItems.find(i => parseInt(i.dataset.originalIndex) === originalIndex);
                            if (item) {
                                item.dataset.currentIndex = displayIndex;
                                item.querySelector('.sort-item-number').textContent = displayIndex + 1;
                                // 重新排列DOM元素到正确的容器
                                sortItemsContainer.appendChild(item);
                            }
                        });
                        // 重新初始化拖拽功能
                        initSortQuestion(sortContainer);
                    }
                }
                break;
                
            case 'table_question':
                // 表格题：{ "row,col": "value", ... }
                if (typeof userAnswer === 'object' && userAnswer !== null) {
                    Object.keys(userAnswer).forEach(key => {
                        var [row, col] = key.split(',');
                        var input = document.getElementById('table-' + questionId + '-' + row + '-' + col);
                        if (input) {
                            input.value = userAnswer[key];
                        }
                    });
                }
                break;

            case 'drag_question':
                // 拖拽题：{ 热区id: 素材value, ... }
                var dragQuestion = examData.questions.find(function (q) { return q.id === questionId; });
                if (dragQuestion) {
                    applyDragAnswer(dragQuestion, userAnswer);
                }
                break;
        }
    }
}

// 从localStorage加载试卷数据
function loadExamData() {
    if(jsonData) {
        examData = JSON.parse(jsonData);
        if (typeof examData.enableAiAssessment !== 'boolean') {
            examData.enableAiAssessment = false;
        }
        examData.eid = eid;//设定当前试卷ID，很重要
        examData.cid = cid; 
    }
}

// 渲染试卷
function renderExam() {
    const examTitle = document.getElementById('examTitle');
    const examDescription = document.getElementById('examDescription');
    const questionsContainer = document.getElementById('questionsContainer');
    const emptyState = document.getElementById('emptyState');

    const total_score = examData.questions.reduce((sum, q) => sum + q.score, 0);
    if (examTitle) {
        examTitle.textContent = examData.title || '课堂测验';
    }
    examDescription.textContent = examData.description +"    满分为"+total_score+"分";

    if (examData.questions.length === 0) {
        questionsContainer.style.display = 'none';
        emptyState.style.display = 'block';
        return;
    }

    // 应用乱序设置
    if (shuffleOptions) {
        examData.questions.forEach(function(q) {
            if ((q.type === 'single_choice' || q.type === 'multiple_choice') && Array.isArray(q.options)) {
                var indices = q.options.map(function(_, i) { return i; });
                // Fisher-Yates shuffle
                for (var si = indices.length - 1; si > 0; si--) {
                    var sj = Math.floor(Math.random() * (si + 1));
                    var tmp = indices[si]; indices[si] = indices[sj]; indices[sj] = tmp;
                }
                q._shuffledOptionIndices = indices;
            }
        });
    }

    // 题目乱序：同类型放一起（不混排）
    if (shuffleQuestions) {
        // 按类型分组
        var groups = {};
        examData.questions.forEach(function(q, idx) {
            if (!groups[q.type]) groups[q.type] = [];
            groups[q.type].push(idx);
        });
        // 每组内Fisher-Yates shuffle
        var typeKeys = Object.keys(groups);
        typeKeys.forEach(function(t) {
            var arr = groups[t];
            for (var si = arr.length - 1; si > 0; si--) {
                var sj = Math.floor(Math.random() * (si + 1));
                var tmp = arr[si]; arr[si] = arr[sj]; arr[sj] = tmp;
            }
        });
        // 按类型顺序拼接（保持类型之间的相对顺序）
        var squestionOrder = [];
        typeKeys.forEach(function(t) { squestionOrder = squestionOrder.concat(groups[t]); });
        examData._shuffledQuestionOrder = squestionOrder;
    }

    questionsContainer.style.display = 'block';
    emptyState.style.display = 'none';

    var questionOrder = examData._shuffledQuestionOrder || null;
    var questions = examData.questions;

    let html = '';
    if (questionOrder) {
        questionOrder.forEach(function(origIdx, displayIdx) {
            html += renderQuestion(questions[origIdx], displayIdx);
        });
    } else {
        questions.forEach((question, index) => {
            html += renderQuestion(question, index);
        });
    }

    questionsContainer.innerHTML = html;

    // 执行模板内脚本（交互式模板）
    activateTemplateScripts(questionsContainer);

    // 初始化交互式题型
    setTimeout(() => {
        initMatchingQuestions();
        // 初始化拖拽题作答区
        initDragPlayAreas(questionsContainer);
        // 渲染完成后恢复自动保存的答案
        restoreLocalAnswers();
        // 添加自动保存事件监听（每次渲染后重新绑定）
        setupAutoSave();
    }, 100);
}

// 渲染单个题目
function renderQuestion(question, index) {
    const questionNumber = index + 1;
    let html = '';

    switch(question.type) {
        case 'single_choice':
            html = renderSingleChoice(question, questionNumber);
            break;
        case 'multiple_choice':
            html = renderMultipleChoice(question, questionNumber);
            break;
        case 'fill_blank':
            html = renderFillBlank(question, questionNumber);
            break;
        case 'true_false':
            html = renderTrueFalse(question, questionNumber);
            break;
        case 'matching':
            html = renderMatching(question, questionNumber);
            break;
        case 'sort_question':
            html = renderSortQuestion(question, questionNumber);
            break;
        case 'table_question':
            html = renderTableQuestion(question, questionNumber);
            break;
        case 'short_answer':
            html = renderShortAnswer(question, questionNumber);
            break;
        case 'drag_question':
            html = renderDragQuestion(question, questionNumber);
            break;
        default:
            html = `<div class="question-item">未知题型</div>`;
    }

    // 套用 HTML 模板（单题优先，其次整卷默认）；无模板则用系统默认渲染
    var tpl = getQuestionTemplate(question);
    if (tpl) {
        html = applyQuestionTemplate(tpl, question, questionNumber, html);
    }

    return html;
}

// ================= HTML 模板渲染 =================
var QUESTION_TYPE_LABELS = {
    single_choice: '单选题',
    multiple_choice: '多选题',
    fill_blank: '填空题',
    true_false: '判断题',
    matching: '连线题',
    sort_question: '排序题',
    table_question: '表格题',
    short_answer: '简答题',
    drag_question: '拖拽题'
};

// 题目最终生效的模板：单题优先，其次整卷默认
function getQuestionTemplate(question) {
    if (question && question.htmlTemplate && String(question.htmlTemplate).trim()) { return question.htmlTemplate; }
    if (examData && examData.htmlTemplate && String(examData.htmlTemplate).trim()) { return examData.htmlTemplate; }
    return '';
}

// 用模板包裹题目正文；{{question}} 为正文插入点，缺省则追加到末尾
function applyQuestionTemplate(tpl, question, number, bodyHtml) {
    var hasSlot = /\{\{\s*question\s*\}\}/i.test(tpl);
    var out = tpl
        .replace(/\{\{\s*number\s*\}\}/gi, String(number))
        .replace(/\{\{\s*score\s*\}\}/gi, String(question.score != null ? question.score : ''))
        .replace(/\{\{\s*title\s*\}\}/gi, formatRichTextForPreview(question.title || ''))
        .replace(/\{\{\s*type\s*\}\}/gi, QUESTION_TYPE_LABELS[question.type] || '题目');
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

// 渲染单选题
function renderSingleChoice(question, questionNumber) {
    let optionsHtml = '';
    var optIndices = question._shuffledOptionIndices || question.options.map(function(_, i) { return i; });
    optIndices.forEach(function(origIdx, displayPos) {
        const option = question.options[origIdx];
        const optionData = parseOptionData(option);
        optionsHtml += `
            <div class="preview-option">
                <input type="radio" name="q_${question.id}" id="q_${question.id}_${origIdx}" value="q_${question.id}_${origIdx}">
                <label for="q_${question.id}_${origIdx}">
                    <strong>${String.fromCharCode(65 + displayPos)}.</strong> 
                    ${optionData.text ? `<span class="option-text">${escapeHtml(optionData.text)}</span>` : ''}
                    ${optionData.image ? `<img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-preview-image">` : ''}
                </label>
            </div>
        `;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${withQuestionTypeTag(formatRichTextForPreview(question.title), '[单选]')}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            ${optionsHtml}
        </div>
    `;
}

// 渲染多选题
function renderMultipleChoice(question, questionNumber) {
    let optionsHtml = '';
    var optIndices = question._shuffledOptionIndices || question.options.map(function(_, i) { return i; });
    optIndices.forEach(function(origIdx, displayPos) {
        const option = question.options[origIdx];
        const optionData = parseOptionData(option);
        optionsHtml += `
            <div class="preview-option">
                <input type="checkbox" name="q_${question.id}" id="q_${question.id}_${origIdx}" value="q_${question.id}_${origIdx}">
                <label for="q_${question.id}_${origIdx}">
                    <strong>${String.fromCharCode(65 + displayPos)}.</strong> 
                    ${optionData.text ? `<span class="option-text">${escapeHtml(optionData.text)}</span>` : ''}
                    ${optionData.image ? `<img src="${getImageUrl(optionData.image)}" alt="选项图片" class="option-preview-image">` : ''}
                </label>
            </div>
        `;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${withQuestionTypeTag(formatRichTextForPreview(question.title), '[多选]')}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            ${optionsHtml}
        </div>
    `;
}

// 渲染填空题
// ========== 填空多答案辅助函数 ==========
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

// 填空答案规范化（去首尾空格 + 忽略大小写）
function normalizeFillAnswer(text) {
    return (text == null ? '' : String(text)).trim().toLowerCase();
}

// 学生端校验：同一道填空题中，学生填写的非空答案不能相同
function checkStudentFillBlankUniqueness(actionName) {
    var displayNumberMap = {};
    if (examData._shuffledQuestionOrder) {
        examData._shuffledQuestionOrder.forEach(function (origIdx, displayIdx) {
            displayNumberMap[origIdx] = displayIdx + 1;
        });
    }
    for (var qi = 0; qi < examData.questions.length; qi++) {
        var q = examData.questions[qi];
        if (!q || q.type !== 'fill_blank') continue;
        var answers = getUserAnswer(q);
        if (!Array.isArray(answers)) continue;
        var seen = {};
        for (var i = 0; i < answers.length; i++) {
            var key = normalizeFillAnswer(answers[i]);
            if (key === '') continue;
            if (seen[key] !== undefined) {
                var qno = displayNumberMap[qi] || (qi + 1);
                var rawAnswer = String(answers[i] == null ? '' : answers[i]).trim();
                alert('第' + qno + '题填空题的第' + (seen[key] + 1) + '空与第' + (i + 1)
                    + '空填写了相同答案「' + rawAnswer + '」，请修改后再' + (actionName || '提交') + '。');
                var input = document.getElementById('fill-blank-' + q.id + '-' + i);
                if (input) {
                    input.focus();
                    if (input.scrollIntoView) input.scrollIntoView({ block: 'center' });
                }
                return false;
            }
            seen[key] = i;
        }
    }
    return true;
}

function renderFillBlank(question, questionNumber) {
    // 先做标签白名单处理（保留 <p>/<br> 等结构），再在文本节点里把 ___ 替换成输入框，
    // 这样题目里的分段、分行都能保留显示，而不是被压成一行纯文本。
    const tempDiv = document.createElement('div');
    tempDiv.innerHTML = formatRichTextForPreview(question.title || '');

    const blanks = question.blanks || [];
    let blankIndex = 0;

    const textNodes = [];
    const walker = document.createTreeWalker(tempDiv, NodeFilter.SHOW_TEXT, null, false);
    let node;
    while ((node = walker.nextNode())) {
        if (node.nodeValue && node.nodeValue.indexOf('___') !== -1) {
            textNodes.push(node);
        }
    }

    textNodes.forEach(function (textNode) {
        const parts = textNode.nodeValue.split('___');
        const frag = document.createDocumentFragment();
        parts.forEach(function (part, i) {
            if (i > 0) {
                const blank = blanks[blankIndex] || {};
                const answerList = getBlankAnswers(blank);
                const answerLength = answerList.reduce(function (maxLen, ans) {
                    return Math.max(maxLen, String(ans || '').length);
                }, 5);
                const inputWidth = Math.max(60, Math.min(200, answerLength * 12 + 20));
                const input = document.createElement('input');
                input.type = 'text';
                input.className = 'fill-blank-input';
                input.id = 'fill-blank-' + question.id + '-' + blankIndex;
                input.style.width = inputWidth + 'px';
                frag.appendChild(input);
                blankIndex++;
            }
            if (part) {
                frag.appendChild(document.createTextNode(part));
            }
        });
        textNode.parentNode.replaceChild(frag, textNode);
    });

    return `
        <div class="preview-question fill-blank-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${tempDiv.innerHTML}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
        </div>
    `;
}

// 渲染判断题
function renderTrueFalse(question, questionNumber) {
    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="preview-option">
                <input type="radio" name="q_${question.id}" id="q_${question.id}_true" value="true">
                <label for="q_${question.id}_true">正确</label>
            </div>
            <div class="preview-option">
                <input type="radio" name="q_${question.id}" id="q_${question.id}_false" value="false">
                <label for="q_${question.id}_false">错误</label>
            </div>
        </div>
    `;
}

// 渲染连线题
function renderMatching(question, questionNumber) {
    // 创建随机打乱的项目数组，保持原始索引信息
    const shuffledLeftItems = question.leftItems.map((item, index) => ({
        item: item,
        originalIndex: index
    })).sort(() => Math.random() - 0.5);
    
    const shuffledRightItems = question.rightItems.map((item, index) => ({
        item: item,
        originalIndex: index
    })).sort(() => Math.random() - 0.5);
    
    let leftItemsHtml = '';
    let rightItemsHtml = '';
    
    shuffledLeftItems.forEach((itemObj, displayIndex) => {
        const itemData = parseMatchingItemData(itemObj.item);
        const itemClass = itemData.image ? 'matching-item has-image' : 'matching-item';
        leftItemsHtml += `
            <div class="${itemClass}" data-side="left" data-index="${itemObj.originalIndex}" data-display-index="${displayIndex}">
                ${itemData.image ? `<img src="${getImageUrl(itemData.image)}" alt="连线图片">` : ''}
                ${itemData.text ? `<div class="matching-item-text">${escapeHtml(itemData.text)}</div>` : ''}
            </div>
        `;
    });
    
    shuffledRightItems.forEach((itemObj, displayIndex) => {
        const itemData = parseMatchingItemData(itemObj.item);
        const itemClass = itemData.image ? 'matching-item has-image' : 'matching-item';
        rightItemsHtml += `
            <div class="${itemClass}" data-side="right" data-index="${itemObj.originalIndex}" data-display-index="${displayIndex}">
                ${itemData.image ? `<img src="${getImageUrl(itemData.image)}" alt="连线图片">` : ''}
                ${itemData.text ? `<div class="matching-item-text">${escapeHtml(itemData.text)}</div>` : ''}
            </div>
        `;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="matching-container" id="preview-matching-${question.id}">
                <div class="matching-column">
                    ${leftItemsHtml}
                </div>
                <div class="matching-column">
                    ${rightItemsHtml}
                </div>
                <svg class="matching-lines" width="100%" height="100%" style="position: absolute; top: 0; left: 0; pointer-events: none;"></svg>
            </div>
            <div class="matching-instructions">
                <div class="matching-instructions-content">
                    <p>📝 <strong>连线说明：</strong>点击左侧项目，再点击对应的右侧项目进行连线</p>
                    <button  type="button"  class="matching-reset-btn" onclick="resetMatching('${question.id}')" title="重置连线">
                        🔄
                    </button>
                </div>
            </div>
        </div>
    `;
}

// 解析连线题项目数据（文本和图片）
function parseMatchingItemData(item) {
    if (typeof item !== 'string') {
        return { text: item, image: null };
    }
    
    if (item.includes('||IMG:')) {
        const parts = item.split('||IMG:');
        return {
            text: parts[0] || '',
            image: parts[1] || null
        };
    }
    
    return { text: item, image: null };
}

// 渲染排序题
function renderSortQuestion(question, questionNumber) {
    let itemsHtml = '';
    // 打乱顺序显示
    const shuffledItems = [...question.items].sort(() => Math.random() - 0.5);
    shuffledItems.forEach((item, idx) => {
        itemsHtml += `
            <div class="sort-item-preview" draggable="true" data-original-index="${question.items.indexOf(item)}" data-current-index="${idx}">
                <span class="sort-item-number">${idx + 1}</span>
                <span class="sort-item-text">${escapeHtml(item)}</span>
                <span class="sort-item-handle">⋮⋮</span>
            </div>
        `;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="sort-question-container" id="preview-sort-${question.id}">
                <div class="sort-items-preview">
                    ${itemsHtml}
                </div>
                <div class="sort-instructions">请拖拽调整顺序</div>
            </div>
        </div>
    `;
}

// ================= 拖拽题 =================

// 渲染拖拽题
function renderDragQuestion(question, questionNumber) {
    var items = (question.dragItems || []).slice();
    // 答题时按设置打乱素材顺序
    if (question.randomOrder !== false) {
        items.sort(function () { return Math.random() - 0.5; });
    }

    var hotspotsHtml = '';
    (question.hotspots || []).forEach(function (h, index) {
        hotspotsHtml += `
            <div class="drag-play-hotspot" data-hotspot-id="${h.id}"
                 style="left:${h.x}%;top:${h.y}%;width:${h.width}%;height:${h.height}%;">
                <span class="drag-play-num">${index + 1}</span>
                <div class="drag-play-drop"></div>
            </div>
        `;
    });

    var itemsHtml = '';
    items.forEach(function (item) {
        itemsHtml += `
            <div class="drag-play-item" draggable="true" data-item-value="${escapeDragAttr(item.value)}">
                ${item.type === 'image'
                    ? `<img src="${getImageUrl(item.value)}" alt="素材">`
                    : `<span>${escapeHtml(item.value)}</span>`}
            </div>
        `;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="drag-play" data-drag-qid="${question.id}"${typeof question.dragTargetScale === 'number' ? ` data-drag-scale="${question.dragTargetScale}"` : ''}>
                <div class="drag-play-stage">
                    <div class="drag-play-canvas">
                        ${question.targetImage ? `<img class="drag-play-img" src="${getImageUrl(question.targetImage)}" alt="目标图">` : ''}
                        ${hotspotsHtml}
                    </div>
                </div>
                <div class="drag-play-pool">${itemsHtml}</div>
                <div class="drag-play-hint">请将下方素材拖到图上对应的位置，点击已放置的素材可退回</div>
            </div>
        </div>
    `;
}

// 属性转义（escapeHtml 不处理引号，会破坏 HTML 属性）
function escapeDragAttr(text) {
    return String(text == null ? '' : text)
        .replace(/&/g, '&amp;')
        .replace(/"/g, '&quot;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;');
}

// 初始化所有拖拽题作答区
function initDragPlayAreas(root) {
    var scope = root || document;
    scope.querySelectorAll('.drag-play').forEach(function (area) {
        if (area.dataset.dragReady === '1') { return; }
        area.dataset.dragReady = '1';
        initDragPlayArea(area);
    });
}

// 应用目标图显示宽度：跟随编辑端写入题目的 dragTargetScale（字段不存在时按「适应宽度」自适应：
// 小图 1:1、大图缩到容器宽）。热区坐标为百分比，缩放不影响拖动命中与判分。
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
    // 向下取整，避免取整后比容器宽 1px 而出现多余滚动条
    canvas.style.width = Math.floor(img.naturalWidth * scale) + 'px';
}

// 窗口尺寸变化时，只重算未固定比例的画布（跟随编辑端比例的不动）
window.addEventListener('resize', function () {
    document.querySelectorAll('.drag-play[data-drag-qid]').forEach(function (area) {
        if (!parseFloat(area.dataset.dragScale)) { applyDragPlayScale(area); }
    });
});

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
            autoSaveDebounced();
        });
    });

    // 点击已放置的素材，退回素材池
    area.addEventListener('click', function (e) {
        var item = closestByClass(e.target, 'drag-play-item', area);
        if (!item || !pool || item.parentElement === pool) { return; }
        pool.appendChild(item);
        autoSaveDebounced();
    });
}

// 把答案回填到拖拽题作答区（答案回显 / 本地草稿恢复共用）
function applyDragAnswer(question, answerMap) {
    if (!answerMap || typeof answerMap !== 'object') { return; }
    var area = document.querySelector('.drag-play[data-drag-qid="' + question.id + '"]');
    if (!area) { return; }
    var pool = area.querySelector('.drag-play-pool');
    Object.keys(answerMap).forEach(function (hotspotId) {
        var value = answerMap[hotspotId];
        if (!value) { return; }
        var hs = area.querySelector('.drag-play-hotspot[data-hotspot-id="' + hotspotId + '"]');
        var drop = hs ? hs.querySelector('.drag-play-drop') : null;
        if (!drop) { return; }
        var item = Array.prototype.slice.call(area.querySelectorAll('.drag-play-item'))
            .find(function (el) { return el.dataset.itemValue === value; });
        if (!item) { return; }
        var existing = drop.querySelector('.drag-play-item');
        if (existing && pool) { pool.appendChild(existing); }
        drop.appendChild(item);
    });
}

// 从元素向上查找最近的指定 class 祖先（可指定停止边界）
function closestByClass(el, className, stopAt) {
    while (el && el !== stopAt) {
        if (el.classList && el.classList.contains(className)) { return el; }
        el = el.parentElement;
    }
    return null;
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

// 渲染表格题
function renderTableQuestion(question, questionNumber) {
    let headersHtml = '';
    let rowsHtml = '';

    question.tableData.headers.forEach(header => {
        headersHtml += `<th>${escapeHtml(header)}</th>`;
    });

    question.tableData.rows.forEach((row, rowIndex) => {
        rowsHtml += `<tr>`;
        row.forEach((cell, colIndex) => {
            const isAnswerCell = question.answer[`${rowIndex},${colIndex}`] !== undefined;
            if (isAnswerCell) {
                // 预览时不应该预填答案，应该是空的输入框
                rowsHtml += `<td><input type="text" class="table-answer-input" id="table-${question.id}-${rowIndex}-${colIndex}" placeholder="请填写答案"></td>`;
            } else {
                rowsHtml += `<td>${escapeHtml(cell)}</td>`;
            }
        });
        rowsHtml += `</tr>`;
    });

    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="table-question-container">
                <table class="table-preview">
                    <thead>
                        <tr>
                            ${headersHtml}
                        </tr>
                    </thead>
                    <tbody>
                        ${rowsHtml}
                    </tbody>
                </table>
            </div>
        </div>
    `;
}

// 渲染简答题
function renderShortAnswer(question, questionNumber) {
    return `
        <div class="preview-question" data-question-id="${question.id}">
            <div class="question-header-modern">
                <div class="question-number-left">${questionNumber}</div>
                <div class="question-content-center">
                    <div class="question-title-preview">${formatRichTextForPreview(question.title)}</div>
                </div>
                <div class="question-score-right">${question.score}分</div>
            </div>
            <div class="short-answer-container">
                <textarea class="short-answer-textarea"
                          id="short-answer-${question.id}"
                          rows="3"
                          placeholder="请在此处作答..."></textarea>
            </div>
        </div>
    `;
}

// 格式化选项文本（处理图片）
function formatOptionText(option) {
    if (typeof option !== 'string') return option;
    
    if (option.includes('||IMG:')) {
        const parts = option.split('||IMG:');
        const text = parts[0];
        const imageName = parts[1];
        const imageUrl = getImageUrl(imageName);
        return `${text}<br><img src="${imageUrl}" class="option-image" alt="选项图片">`;
    }
    
    return option;
}

// 解析选项数据（文本和图片）
function parseOptionData(option) {
    if (typeof option !== 'string') {
        return { text: option, image: null };
    }
    
    if (option.includes('||IMG:')) {
        const parts = option.split('||IMG:');
        return {
            text: parts[0] || '',
            image: parts[1] || null
        };
    }
    
    return { text: option, image: null };
}

// 格式化富文本
function formatRichText(html) {
    if (!html) return '';
    
    let formatted = html;
    
    // 处理图片路径
    formatted = formatted.replace(
        /src="([^"]+)"/g,
        (match, src) => {
            if (src.includes('uploads/')) {
                return `src="${src}"`;
            }
            return match;
        }
    );
    
    // 处理代码块
    formatted = formatted.replace(
        /<pre><code>([\s\S]*?)<\/code><\/pre>/g,
        (match, code) => {
            return `<div class="code-block"><code>${escapeHtml(code)}</code></div>`;
        }
    );
    
    return formatted;
}

// 格式化富文本用于预览
function formatRichTextForPreview(htmlContent) {
    if (!htmlContent) return '';
    
    // 简单的HTML标签处理，确保安全显示
    const tempDiv = document.createElement('div');
    tempDiv.innerHTML = htmlContent;
    
    // 过滤掉不需要的HTML标签（保留必要的标签，包括段落、换行和表格标签）
    const allowedTags = ['img', 'br', 'b', 'strong', 'i', 'em', 'code', 'pre', 'p', 'div', 'ul', 'ol', 'li', 'table', 'tr', 'td', 'th', 'thead', 'tbody', 'tfoot', 'caption'];
    const allElements = tempDiv.querySelectorAll('*');
    
    allElements.forEach(element => {
        const tagName = element.tagName.toLowerCase();
        if (!allowedTags.includes(tagName)) {
            // 将元素的内容移动到父元素中，然后移除该元素
            const parent = element.parentNode;
            while (element.firstChild) {
                parent.insertBefore(element.firstChild, element);
            }
            parent.removeChild(element);
        }
    });
    
    // 处理表格，添加基础样式类
    const tables = tempDiv.querySelectorAll('table');
    tables.forEach(table => {
        table.classList.add('preview-table');
    });
    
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
    
    // 处理代码块，确保在预览时应用高亮
    const codeBlocks = tempDiv.querySelectorAll('pre.code-block code');
    codeBlocks.forEach(codeElement => {
        // 为代码块添加高亮标记，稍后在DOM插入后进行高亮
        codeElement.classList.add('hljs-to-highlight');
    });
    
    return tempDiv.innerHTML;
}

// 将题型标记内联插入到题目标题内容中，避免标题为块级元素时标记独自换行
function withQuestionTypeTag(htmlContent, tagText) {
    const tagHtml = `<span class="question-type-tag">${tagText}</span>`;
    if (!htmlContent) return tagHtml;

    // 标题若以块级元素开头（如 <p>），把标记插入到该元素内部开头，保证与标题同一行
    const match = htmlContent.match(/^(\s*<[a-zA-Z][^>]*>)/);
    if (match) {
        return match[1] + tagHtml + htmlContent.slice(match[1].length);
    }

    return tagHtml + htmlContent;
}

// 转义HTML
function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// 获取图片URL
function getImageUrl(fileName) {
    if (!fileName) return '';
    if (fileName.startsWith('http')) return fileName;
    if (fileName.startsWith('/')) return fileName;
    return `../webform/uploads/${fileName}`;
}

// 保存乱序设置到数据库
function saveEorderSetting() {
    var sqCb = document.getElementById('previewShuffleQuestionsCb');
    var soCb = document.getElementById('previewShuffleOptionsCb');
    var saCb = document.getElementById('previewShowAnswerCb');
    var acCb = document.getElementById('previewAllowCorrectCb');
    var eorderVal = JSON.stringify({
        sq: sqCb ? sqCb.checked : false,
        so: soCb ? soCb.checked : false,
        sa: saCb ? saCb.checked : showAnswerSetting,
        ac: acCb ? acCb.checked : allowCorrectSetting
    });
    var xhr = new XMLHttpRequest();
    xhr.open('POST', 'upimg.ashx?action=eorder', true);
    xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
    xhr.onreadystatechange = function() {
        if (xhr.readyState === 4 && xhr.status !== 200) {
            console.warn('保存乱序设置失败');
        }
    };
    xhr.send('eid=' + encodeURIComponent(eid) + '&eorder=' + encodeURIComponent(eorderVal));
}

// ===== 答案自动保存 (localStorage) =====
var _saveTimer = null;
function getAutoSaveKey() {
    var uid = (studentInfo && studentInfo.id) || 'anonymous';
    return 'exam_answers_' + uid + '_' + eid;
}

function saveAnswersToLocalStorage() {
    var answers = {};
    examData.questions.forEach(function(q) {
        var answer = getUserAnswer(q);
        if (answer !== null && answer !== undefined) {
            answers[q.id.toString()] = { type: q.type, answer: answer };
        }
    });
    try {
        localStorage.setItem(getAutoSaveKey(), JSON.stringify(answers));
    } catch(e) {}
}

function loadAnswersFromLocalStorage() {
    try {
        var raw = localStorage.getItem(getAutoSaveKey());
        return raw ? JSON.parse(raw) : null;
    } catch(e) { return null; }
}

function restoreLocalAnswers() {
    if (done === '1') return; // 已提交不用恢复
    var saved = loadAnswersFromLocalStorage();
    if (!saved) return;
    
    Object.keys(saved).forEach(function(questionId) {
        var item = saved[questionId];
        var qType = item.type;
        var answer = item.answer;
        if (answer === null || answer === undefined) return;
        
        switch (qType) {
            case 'single_choice':
                var radio = document.getElementById('q_' + questionId + '_' + answer);
                if (radio) radio.checked = true;
                break;
            case 'multiple_choice':
                if (Array.isArray(answer)) {
                    answer.forEach(function(idx) {
                        var cb = document.getElementById('q_' + questionId + '_' + idx);
                        if (cb) cb.checked = true;
                    });
                }
                break;
            case 'true_false':
                var tf = document.querySelector('input[name="q_' + questionId + '"][value="' + answer + '"]');
                if (tf) tf.checked = true;
                break;
            case 'fill_blank':
                if (Array.isArray(answer)) {
                    answer.forEach(function(val, idx) {
                        var input = document.getElementById('fill-blank-' + questionId + '-' + idx);
                        if (input) input.value = val;
                    });
                }
                break;
            case 'short_answer':
                var textarea = document.getElementById('short-answer-' + questionId);
                if (textarea) textarea.value = answer;
                break;
            case 'table_question':
                if (typeof answer === 'object') {
                    Object.keys(answer).forEach(function(key) {
                        var input = document.getElementById('table-' + questionId + '-' + key);
                        if (input) input.value = answer[key];
                    });
                }
                break;
            case 'matching':
                if (typeof answer === 'object') {
                    if (!matchingState.connections[questionId]) {
                        matchingState.connections[questionId] = {};
                    }
                    Object.keys(answer).forEach(function(leftKey) {
                        matchingState.connections[questionId][leftKey] = answer[leftKey];
                    });
                    // 重新绘制连线
                    var container = document.getElementById('preview-matching-' + questionId);
                    if (container) {
                        var svg = container.querySelector('.matching-lines');
                        if (svg) {
                            Object.keys(answer).forEach(function(leftKey) {
                                var leftIdx = parseInt(leftKey);
                                var rightIdx = answer[leftKey];
                                var leftItem = container.querySelector('.matching-item[data-side="left"][data-index="' + leftIdx + '"]');
                                var rightItem = container.querySelector('.matching-item[data-side="right"][data-index="' + rightIdx + '"]');
                                if (leftItem && rightItem) {
                                    leftItem.classList.add('connected');
                                    rightItem.classList.add('connected');
                                    drawConnectionLine(leftItem, rightItem, svg, questionId, leftIdx, rightIdx);
                                }
                            });
                        }
                    }
                }
                break;
            case 'sort_question':
                // 排序题通过改变DOM顺序恢复
                if (Array.isArray(answer) && answer.length > 0) {
                    var sortContainer = document.getElementById('preview-sort-' + questionId);
                    if (sortContainer) {
                        var itemsContainer = sortContainer.querySelector('.sort-items-preview');
                        if (itemsContainer) {
                            var items = Array.from(itemsContainer.querySelectorAll('.sort-item-preview'));
                            var sortedItems = answer.map(function(origIdx) {
                                return items.find(function(el) { return parseInt(el.dataset.originalIndex) === origIdx; });
                            }).filter(function(el) { return el; });
                            if (sortedItems.length === items.length) {
                                // 暂时不支持通过DOM重排恢复（drag/drop太复杂）
                            }
                        }
                    }
                }
                break;
            case 'drag_question':
                // 拖拽题：把素材重新放回对应热区
                var dragQuestion = examData.questions.find(function (q) { return q.id === questionId; });
                if (dragQuestion) {
                    applyDragAnswer(dragQuestion, answer);
                }
                break;
        }
    });
}

function clearLocalAnswers() {
    try {
        localStorage.removeItem(getAutoSaveKey());
    } catch(e) {}
}

// 自动保存的防抖函数
function autoSaveDebounced() {
    if (_saveTimer) clearTimeout(_saveTimer);
    _saveTimer = setTimeout(function() {
        saveAnswersToLocalStorage();
        _saveTimer = null;
    }, 500);
}

// 绑定自动保存事件监听
function setupAutoSave() {
    var container = document.getElementById('questionsContainer');
    if (!container) return;
    
    // 移除旧监听再添加，避免重复绑定
    container.removeEventListener('change', autoSaveDebounced);
    container.removeEventListener('input', autoSaveDebounced);
    container.removeEventListener('click', autoSaveDebounced);
    
    // 单选/多选/判断题的 change 事件
    container.addEventListener('change', autoSaveDebounced);
    // 填空/简答/表格的 input 事件
    container.addEventListener('input', autoSaveDebounced);
    // 连线题/排序题的 click 事件（连线完成后 state 已更新）
    container.addEventListener('click', function(e) {
        if (e.target.closest('.matching-item') || e.target.closest('.sort-item-preview')) {
            autoSaveDebounced();
        }
    });
}

// 初始化连线题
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
                createConnection(question.id, index, matchingState.selectedRight, svg);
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

// 设置事件监听器
function setupEventListeners() {    
    const submitBtn = document.getElementById('submitBtn');
    const submitImg = document.getElementById('submitImg');
    const submitScore = document.getElementById('submitScore');
    const correctBtn = document.getElementById('correctBtn');
    
    if(done=="0"){
        if (submitBtn) {
            submitBtn.addEventListener('click', submitExam);
        }
    }
    else{
        if (submitBtn) submitBtn.style.display = 'none';
        if (submitImg) submitImg.style.display = 'block';
        if (submitScore) submitScore.style.display = 'block';
        
        // 添加订正确事件监听
        if (correctBtn) {
            correctBtn.addEventListener('click', correctExam);
        }
    }
}

// 收集用户答案
function collectUserAnswers() {
    const userAnswers = {};
    
    examData.questions.forEach((question) => {
        const userAnswer = getUserAnswer(question);
        if (userAnswer !== null && userAnswer !== undefined) {
            userAnswers[question.id.toString()] = userAnswer;
        }
    });
    
    return userAnswers;
}

// 按「允许订正」开关与已订正状态同步按钮显示
function syncCorrectButton() {
    const correctBtn = document.getElementById('correctBtn');
    if (!correctBtn) return;
    if (done !== '1' || !allowCorrectSetting) {
        correctBtn.style.display = 'none';
        return;
    }
    const hiddenIsRev = document.getElementById('HiddenIsRev');
    const isRev = hiddenIsRev ? hiddenIsRev.value === 'true' : false;
    correctBtn.style.display = 'inline-flex';
    if (isRev) {
        correctBtn.innerHTML = '<span class="btn-icon">✓</span><span class="btn-text">已订正</span>';
        correctBtn.style.backgroundColor = '#22c55e';
        correctBtn.style.cursor = 'default';
        correctBtn.onclick = null;
    } else {
        correctBtn.innerHTML = '<span class="btn-icon">✏</span><span class="btn-text">订正</span>';
        correctBtn.style.backgroundColor = '';
        correctBtn.style.cursor = '';
    }
}

// 订正考试
function correctExam() {
    if (!allowCorrectSetting) return;
    const hiddenIsRev = document.getElementById('HiddenIsRev');
    if (hiddenIsRev && hiddenIsRev.value === 'true') return;
    // 填空题同一题内学生填写的答案不能重复
    if (!checkStudentFillBlankUniqueness('订正')) {
        return;
    }
    // 收集学生当前的答案
    const userAnswers = collectUserAnswers();
    
    // 检查是否有未回答的题目
    if (Object.keys(userAnswers).length === 0) {
        alert("请先修改答案再进行订正！");
        return;
    }
    
    let correctCount = 0;
    let totalQuestions = examData.questions.length;
    let totalScore = 0;
    let score = 0;

    // 计算总分
    examData.questions.forEach(question => {
        totalScore += question.score ? parseInt(question.score) : 10;
    });

    // 遍历所有题目进行判断
    examData.questions.forEach(question => {
        const questionId = question.id.toString();
        const userAnswer = userAnswers[questionId];

        if (userAnswer !== undefined) {
            // 判断答案是否正确
            const isCorrect = checkAnswer(question, userAnswer);

            // 累加得分
            if (isCorrect) {
                score += question.score ? parseInt(question.score) : 10;
                correctCount++;
            }

            // 更新题目背景色
            const questionContainer = document.querySelector('.preview-question[data-question-id="' + questionId + '"]');
            if (questionContainer) {
                if (isCorrect) {
                    questionContainer.style.backgroundColor = 'rgba(144, 238, 144, 0.3)'; // 正确 - 淡绿色
                } else {
                    questionContainer.style.backgroundColor = 'rgba(255, 182, 193, 0.3)'; // 错误 - 淡红色
                }
            }
        }
    });



    // 显示订正结果
    alert(`订正好了！\n正确题目：${correctCount}/${totalQuestions}\n得分：${score}分`);
    
    // 如果达到试卷总分，更新订正状态
    if (score >= totalScore) {
        updateArevStatus();
    }
}

// 更新订正状态到服务器
function updateArevStatus() {
    const aid = document.getElementById('HiddenAnswerAid') ? document.getElementById('HiddenAnswerAid').value : '';
    if (aid) {
        fetch('preview.aspx', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: 'action=updateArev&aid=' + aid
        })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                // 更新隐藏字段
                const isRevField = document.getElementById('HiddenIsRev');
                if (isRevField) {
                    isRevField.value = 'true';
                }
                // 修改订正按钮为"已订正"
                syncCorrectButton();
                // 自动显示正确答案（仅开启「显示答案」时）
                if (showAnswerSetting) {
                    showCorrectAnswers();
                }
            }
        })
        .catch(() => {
            // 静默处理错误，不影响用户体验
        });
    }
}

// 显示正确答案
function showCorrectAnswers() {
    examData.questions.forEach(question => {
        const questionId = question.id.toString();
        const correctAnswer = question.answer;
        
        // 找到题目容器
        const questionContainer = document.querySelector('.preview-question[data-question-id="' + questionId + '"]');
        if (!questionContainer) return;
        
        // 检查是否已经显示了正确答案
        if (questionContainer.querySelector('.correct-answer-display')) {
            return;
        }
        
        // 生成正确答案的HTML
        let correctAnswerHTML = '';
        
        // 单选题
        if (question.type === 'single_choice') {
            if (correctAnswer !== undefined && correctAnswer !== null) {
                const correctIndex = parseInt(correctAnswer);
                if (!isNaN(correctIndex) && question.options && question.options[correctIndex]) {
                    correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${String.fromCharCode(65 + correctIndex)}. ${escapeHtml(question.options[correctIndex])}</div>`;
                }
            }
        }
        // 多选题
        else if (question.type === 'multiple_choice') {
            if (Array.isArray(correctAnswer) && question.options) {
                const correctOptions = correctAnswer.map(index => `${String.fromCharCode(65 + parseInt(index))}. ${escapeHtml(question.options[parseInt(index)])}`).join('、');
                correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${correctOptions}</div>`;
            }
        }
        // 判断题
        else if (question.type === 'true_false') {
            if (correctAnswer !== undefined && correctAnswer !== null) {
                const correctText = correctAnswer.toString().toLowerCase() === 'true' ? '正确' : '错误';
                correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${correctText}</div>`;
            }
        }
        // 填空题
        else if (question.type === 'fill_blank') {
            if (question.blanks && Array.isArray(question.blanks) && question.blanks.length > 0) {
                const correctBlanks = question.blanks.map((blank, index) => {
                    const list = getBlankAnswers(blank).filter(function (a) { return String(a).trim() !== ''; });
                    return `第${index + 1}空：${list.length ? list.map(escapeHtml).join(' 或 ') : '未设置'}`;
                }).join('；');
                correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${correctBlanks}</div>`;
            } else if (correctAnswer !== undefined && correctAnswer !== null) {
                correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${escapeHtml(correctAnswer)}</div>`;
            }
        }
        // 简答题
        else if (question.type === 'short_answer') {
            if (correctAnswer !== undefined && correctAnswer !== null) {
                correctAnswerHTML = `<div class="correct-answer-display"><strong>参考答案：</strong>${escapeHtml(correctAnswer)}</div>`;
            }
        }
        // 连线题
        else if (question.type === 'matching') {
            if (correctAnswer && typeof correctAnswer === 'object') {
                const matches = [];
                for (const leftIndex in correctAnswer) {
                    if (correctAnswer.hasOwnProperty(leftIndex)) {
                        const rightIndex = correctAnswer[leftIndex];
                        const leftItem = question.leftItems && question.leftItems[leftIndex] ? question.leftItems[leftIndex] : `左侧${parseInt(leftIndex) + 1}`;
                        const rightItem = question.rightItems && question.rightItems[rightIndex] ? question.rightItems[rightIndex] : `右侧${parseInt(rightIndex) + 1}`;
                        matches.push(`${leftItem} → ${rightItem}`);
                    }
                }
                if (matches.length > 0) {
                    correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${matches.join('；')}</div>`;
                }
            }
        }
        // 排序题
        else if (question.type === 'sort_question') {
            if (Array.isArray(correctAnswer) && correctAnswer.length > 0) {
                const correctOrder = correctAnswer.map((index, order) => {
                    const item = question.items && question.items[index] ? question.items[index] : `选项${parseInt(index) + 1}`;
                    return `${order + 1}. ${escapeHtml(item)}`;
                }).join('；');
                correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${correctOrder}</div>`;
            }
        }
        // 表格题
        else if (question.type === 'table_question') {
            if (correctAnswer !== undefined && correctAnswer !== null) {
                if (typeof correctAnswer === 'object') {
                    correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${escapeHtml(JSON.stringify(correctAnswer))}</div>`;
                } else {
                    correctAnswerHTML = `<div class="correct-answer-display"><strong>正确答案：</strong>${escapeHtml(correctAnswer)}</div>`;
                }
            }
        }
        
        // 如果有正确答案，添加到题目容器中
        if (correctAnswerHTML) {
            let targetElement = questionContainer.querySelector('.question-content');
            if (!targetElement) {
                targetElement = questionContainer.querySelector('.question-options');
            }
            if (!targetElement) {
                targetElement = questionContainer;
            }
            
            const answerDiv = document.createElement('div');
            answerDiv.className = 'correct-answer-display';
            answerDiv.innerHTML = correctAnswerHTML;
            targetElement.appendChild(answerDiv);
        }
    });
}

function submitExam() {
    // 检查是否有未回答的题目
    const unansweredQuestions = checkUnansweredQuestions();
    
    if (unansweredQuestions.length > 0) {
        const questionNumbers = unansweredQuestions.map(q => q.number).join(', ');
        alert(`您还有以下题目未回答：${questionNumbers}\n请完成所有题目后再提交答卷。`);
        return;
    }
    // 填空题同一题内学生填写的答案不能重复
    if (!checkStudentFillBlankUniqueness('提交')) {
        return;
    }
    
    const finished = confirm("确定要提交答卷吗？");
    
    if (!finished) {
        return;
    }
    
    // 提交前清除本地自动保存的答案
    clearLocalAnswers();
    
    const endTimestamp = Date.now();
    const submissionData = collectSubmissionData();
    const result = gradeExam(submissionData);

    submissionResult = result;
    showResultModal(result);

    // 隐藏浮动按钮，因为结果页面有返回按钮
    const floatingButtons = document.querySelector('.floating-buttons');
    if (floatingButtons) {
        floatingButtons.style.display = 'none';
    }
    const score = result.earnedScore;
    //const spend = Math.ceil((endTimestamp - startTimestamp) / (1000 * 60));
    const spend = Math.floor((endTimestamp - startTimestamp) / 1000);
    const qcount = examData.questions ? examData.questions.length : 0;
    const adataStr = JSON.stringify(submissionData);
    const totalScore = result.totalScore;

    if (examData.enableAiAssessment) {
        showExamAiLoading('系统正在提交测验结果，请稍候。');
        submitExamWithAi(score, spend, qcount, totalScore, adataStr);
        return;
    }

    submitExamWithoutAi(score, spend, qcount, totalScore, adataStr);
}

// 检查未回答的题目
function checkUnansweredQuestions() {
    const unanswered = [];
    
    // 构建原始索引 → 显示序号的映射（题目乱序时使用）
    var displayNumberMap = {};
    if (examData._shuffledQuestionOrder) {
        examData._shuffledQuestionOrder.forEach(function(origIdx, displayIdx) {
            displayNumberMap[origIdx] = displayIdx + 1;
        });
    }
    
    examData.questions.forEach((question, index) => {
        const userAnswer = getUserAnswer(question);
        let isAnswered = false;
        
        if (userAnswer !== null && userAnswer !== undefined) {
            switch(question.type) {
                case 'fill_blank':
                    isAnswered = Array.isArray(userAnswer) && userAnswer.some(answer => answer.trim() !== '');
                    break;
                case 'matching':
                    isAnswered = Object.keys(userAnswer).length > 0;
                    break;
                case 'table_question':
                    isAnswered = Object.values(userAnswer).some(value => value.trim() !== '');
                    break;
                case 'short_answer':
                    isAnswered = userAnswer && userAnswer.toString().trim().length > 0;
                    break;
                case 'multiple_choice':
                    isAnswered = Array.isArray(userAnswer) && userAnswer.length > 0;
                    break;
                case 'single_choice':
                case 'true_false':
                    isAnswered = userAnswer !== null;
                    break;
                case 'sort_question':
                    isAnswered = Array.isArray(userAnswer) && userAnswer.length > 0;
                    break;
                case 'drag_question':
                    // 拖拽题：至少有一个热区放置了素材
                    isAnswered = Object.keys(userAnswer).some(key => (userAnswer[key] || '') !== '');
                    break;
                default:
                    isAnswered = true;
            }
        }
        
        if (!isAnswered) {
            var displayNumber = displayNumberMap[index] || (index + 1);
            unanswered.push({ 
                id: question.id, 
                number: displayNumber, 
                type: question.type 
            });
        }
    });
    
    return unanswered;
}

function submitExamWithoutAi(score, spend, qcount, totalScore, adataStr) {
    showExamAiLoading('系统正在提交测验结果，并生成规则评估摘要，请稍候。', false);
    submitExamWithAi(score, spend, qcount, totalScore, adataStr, false);
}

function submitExamWithAi(score, spend, qcount, totalScore, adataStr, enableAi) {
    if (enableAi === undefined) enableAi = true;
    var formData = new FormData();
    formData.append('Lid', lid);
    formData.append('Cid', cid);
    formData.append('Eid', eid);
    formData.append('Ascore', score);
    formData.append('Aspent', spend);
    formData.append('Qcount', qcount);
    formData.append('TotalScore', totalScore);
    formData.append('Adata', adataStr);
    formData.append('EnableAiAssessment', enableAi ? '1' : '0');

    var xhr = new XMLHttpRequest();
    xhr.open('POST', 'uploadanswer.ashx', true);

    xhr.onreadystatechange = function() {
        if (xhr.readyState !== 4) return;

        if (xhr.status !== 200) {
            closeExamAiLoading();
            submitExamXhr(score, spend, adataStr);
            return;
        }

        var payload = parseExamAiSseData(xhr.responseText);
        if (!payload || payload.ok !== true) {
            closeExamAiLoading();
            submitExamXhr(score, spend, adataStr);
            return;
        }

        if (window.LearnStatus && typeof window.LearnStatus.submitted === 'function') {
            window.LearnStatus.submitted();
        }

        showExamAiLoading(payload.message || (enableAi ? '提交成功，AI 测验评估已生成。' : '提交成功，规则评估摘要已生成。'), enableAi);

        var summaryBox = document.getElementById('examAiSummary');
        var summaryText = document.getElementById('examAiSummaryText');
        if (summaryBox && summaryText && payload.summary) {
            summaryText.innerHTML = payload.summary;
            summaryBox.style.display = 'block';
        }

        window.setTimeout(function () { closeExamAiLoading(); }, 2000);
    };

    xhr.send(formData);
}

// 降级用的 XHR 提交方式（不含 AI 评估）
function submitExamXhr(score, spend, adataStr) {
    var formData = new FormData();
    formData.append('Lid', lid);
    formData.append('Cid', cid);
    formData.append('Eid', eid);
    formData.append('Ascore', score);
    formData.append('Aspend', spend);
    formData.append('Adata', adataStr);

    var xhr = new XMLHttpRequest();
    xhr.open('POST', 'upimg.ashx?action=answer', true);

    xhr.onreadystatechange = function() {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {
                var response = xhr.responseText;
                if (response.startsWith('ERROR:')) {
                    alert('保存失败：' + response.substring(6));
                    return;
                }
                if (window.LearnStatus && typeof window.LearnStatus.submitted === 'function') {
                    window.LearnStatus.submitted();
                }
            } else {
                alert('保存失败：服务器错误 ' + xhr.status);
            }
        }
    };

    xhr.send(formData);
}

// AI 评估加载遮罩层
function showExamAiLoading(message) {
    var loading = document.getElementById('examAiLoading');
    var title = document.getElementById('examAiLoadingTitle');
    var desc = document.getElementById('examAiLoadingDesc');
    var enableAi = examData && typeof examData.enableAiAssessment === 'boolean' ? examData.enableAiAssessment : false;
    if (arguments.length > 1) enableAi = !!arguments[1];
    var copy = getAssessmentCopy(enableAi);
    if (title) title.textContent = copy.loadingTitle;
    if (desc && message) desc.innerHTML = message;
    else if (desc) desc.textContent = copy.loadingDesc;
    if (loading) loading.style.display = 'flex';
}

function closeExamAiLoading() {
    var loading = document.getElementById('examAiLoading');
    if (loading) loading.style.display = 'none';
}

function parseExamAiSseData(data) {
    try { return JSON.parse(data); } catch (e) { return null; }
}

// 收集提交数据
function collectSubmissionData() {
    const submissionData = {
        examId: 'exam_' + Date.now(),
        examTitle: examData.title,
        submitTime: new Date().toISOString(),
        studentInfo: studentInfo || {},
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

    examData.questions.forEach((question) => {
        const userAnswer = getUserAnswer(question);
        const isCorrect = checkAnswer(question, userAnswer);
        const earnedScore = calculateEarnedScore(question, userAnswer, isCorrect);
        
        let correctAnswer;
        switch(question.type) {
            case 'fill_blank':
                correctAnswer = (question.blanks || []).map(blank =>
                    getBlankAnswers(blank).filter(function (a) { return String(a).trim() !== ''; })
                );
                break;
            case 'short_answer':
                correctAnswer = {
                    answer: question.answer,
                    keywords: question.keywords || [],
                    threshold: question.keywordThreshold || 60
                };
                break;
            case 'drag_question':
                // 拖拽题：把各热区的正确答案整理为 { 热区id: 素材value }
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

        let isAnswered = false;
        if (userAnswer !== null && userAnswer !== undefined) {
            switch(question.type) {
                case 'fill_blank':
                    isAnswered = Array.isArray(userAnswer) && userAnswer.some(answer => answer.trim() !== '');
                    break;
                case 'matching':
                    isAnswered = Object.keys(userAnswer).length > 0;
                    break;
                case 'table_question':
                    isAnswered = Object.values(userAnswer).some(value => value.trim() !== '');
                    break;
                case 'drag_question':
                    // 拖拽题：至少有一个热区放置了素材
                    isAnswered = Object.keys(userAnswer).some(key => (userAnswer[key] || '') !== '');
                    break;
                case 'short_answer':
                    isAnswered = userAnswer && userAnswer.toString().trim().length > 0;
                    break;
                default:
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

// 评分简答题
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
    
    let matchedCount = 0;
    const matchedKeywords = [];
    
    keywords.forEach(keyword => {
        if (answer.includes(keyword)) {
            matchedCount++;
            matchedKeywords.push(keyword);
        }
    });
    
    const matchPercentage = (matchedCount / keywords.length) * 100;
    
    let score = 0;
    if (matchPercentage >= threshold) {
        score = question.score;
    } else if (matchPercentage >= threshold * 0.5) {
        score = Math.round(question.score * 0.7);
    } else if (matchPercentage > 0) {
        score = Math.round(question.score * 0.3);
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

function calculateEarnedScore(question, userAnswer, isCorrect) {
    if (question.type === 'matching') {
        const correctConnections = question.answer;
        const userConnections = userAnswer || {};
        
        let correctCount = 0;
        let totalCount = Object.keys(correctConnections).length;
        
        if (totalCount === 0) return 0;
        
        for (let leftIndex in correctConnections) {
            const leftIndexStr = leftIndex.toString();
            const correctRightIndex = correctConnections[leftIndex];
            const userRightIndex = userConnections[leftIndexStr];
            
            if (userRightIndex === correctRightIndex) {
                correctCount++;
            }
        }
        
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

// 评分试卷
function gradeExam(submissionData) {
    return {
        totalScore: submissionData.summary.totalScore,
        earnedScore: submissionData.summary.earnedScore,
        scorePercentage: submissionData.summary.totalScore > 0 ? (submissionData.summary.earnedScore / submissionData.summary.totalScore * 100).toFixed(2) : 0,
        correctCount: submissionData.summary.correctAnswers,
        totalCount: submissionData.summary.totalQuestions,
        answeredCount: submissionData.summary.answeredQuestions,
        submissionData: submissionData
    };
}

// 显示结果（与模态预览页面保持一致）
function showResultModal(result) {
    const questionsContainer = document.getElementById('questionsContainer');
    const emptyState = document.getElementById('emptyState');
    const examInfo = document.querySelector('.exam-info');
    
    // 隐藏exam-info区域
    if (examInfo) {
        examInfo.style.display = 'none';
    }
    
    // 隐藏空状态提示
    if (emptyState) {
        emptyState.style.display = 'none';
    }
    
    // 确保questionsContainer可见，用于显示结果
    if (questionsContainer) {
        questionsContainer.style.display = 'block';
    }
    
    let resultHTML = `
        <div class="submission-result">
            <div class="result-title">试卷提交成功！</div>
            <div class="result-summary">
                <div class="result-item">
                    <div class="result-value">${result.submissionData.summary.earnedScore}/${result.submissionData.summary.totalScore}</div>
                    <div class="result-label">总分</div>
                </div>
                <div class="result-item">
                    <div class="result-value">${result.submissionData.summary.correctAnswers}/${result.submissionData.summary.totalQuestions}</div>
                    <div class="result-label">正确题数</div>
                </div>
                <div class="result-item">
                    <div class="result-value">${(result.submissionData.summary.accuracy * 100).toFixed(1)}%</div>
                    <div class="result-label">正确率</div>
                </div>
            </div>
            <div class="result-details">
                <div class="result-details-title">题目详情</div>
    `;

    //显示答案开关：未选中时交卷后只显示成绩，不给题目详情、你的答案与正确答案
    if (showAnswerSetting) {
    result.submissionData.answers.forEach((answer, index) => {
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
                    <div><strong>你的答案:</strong> ${answer.userAnswerText || formatAnswer(answer.userAnswer, answer.questionType, question)}</div>
                    <div><strong>正确答案:</strong> ${answer.correctAnswerText || formatAnswer(answer.correctAnswer, answer.questionType, question)}</div>
                </div>
            </div>
        `;
    });
    //<div class="question-good-answer"><strong>正确答案:</strong> ${formatAnswer(answer.correctAnswer, answer.questionType, question)}</div>
    // 如果没有题目，显示提示信息
    if (result.submissionData.answers.length === 0) {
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
    `;
    
    questionsContainer.innerHTML = resultHTML;
    
    // 保存提交记录
    saveSubmission(result.submissionData);
}



// 格式化答案显示函数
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
        case 'short_answer':
            return answer ? answer.toString() : '未作答';
        default:
            return answer.toString();
    }
}

// 连线题答案格式化函数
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

// 初始化代码高亮
function initCodeHighlighting() {
    document.querySelectorAll('pre code').forEach((block) => {
        // 检查代码块是否已经包含HTML标签（已经高亮过）
        if (block.innerHTML.includes('<span class="hljs-')) {
            // 如果已经包含高亮HTML，跳过重新高亮
            return;
        }
        
        // 检查是否已经高亮过，如果是则先清除高亮状态
        if (block.dataset.highlighted) {
            delete block.dataset.highlighted;
        }
        // 移除已有的hljs类，避免重复高亮
        block.classList.remove('hljs');
        
        // 确保代码内容是纯文本，避免HTML注入
        const codeText = block.textContent || block.innerText || '';
        if (codeText.trim()) {
            // 清空内容并设置为纯文本
            block.textContent = codeText;
            // 应用代码高亮
            hljs.highlightElement(block);
        }
    });
}

document.addEventListener('click', function(e) {
    var img = e.target.closest('.option-preview-image, .option-image, .matching-item img');
    if (!img) return;
    var overlay = document.getElementById('imageOverlay');
    var overlayImg = document.getElementById('imageOverlayImg');
    overlayImg.src = img.src;
    overlay.style.display = 'flex';
    e.stopPropagation();
});
