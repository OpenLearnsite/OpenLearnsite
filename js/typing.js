/**
 * 课堂打字活动引擎（student/typing.aspx 专用）
 * 复用平台已有打字练习的交互习惯：照打范文、键位提示、实时统计、防粘贴。
 * 内容由学案活动下发；打完（或限时结束）后只做提示，由学生自己点“完成并提交数据”，
 * 不做自动上传——避免网络异常时界面卡在“正在上传数据…”无法恢复。
 */
(function () {
    var task = window.__typingTask;
    if (!task) {
        return;
    }

    // 与后端防作弊口径保持一致
    var MIN_SECONDS = 10;
    var MIN_CHARS = 10;
    // 上传超时（毫秒）：超时后恢复按钮并给出提示，不让页面无限等待
    var UPLOAD_TIMEOUT = 45000;

    var input = document.getElementById('typingInput');
    var promptText = document.getElementById('promptText');
    var promptNote = document.getElementById('promptNote');
    var msgBox = document.getElementById('typingMsg');
    var btnFinish = document.getElementById('btnFinish');
    var resultPanel = document.getElementById('typingResult');
    var keyPad = document.getElementById('typingKeyPad');

    if (!input || !promptText) {
        return;
    }

    // 单词 / 词语题型：显示框内容居中，与上方"汉语意思 / 拼音提示"对齐；
    // 短文题型保持左对齐——多行段落居中会逐行参差，不利于逐行跟读。
    if (task.itemMode) {
        promptText.className = (promptText.className ? promptText.className + ' ' : '') + 'is-centered';
    }

    var items = [];
    for (var i = 0; i < task.items.length; i++) {
        var raw = task.items[i];
        if (raw && raw.c) {
            items.push({ c: String(raw.c), n: raw.n ? String(raw.n) : '' });
        }
    }

    var state = {
        idx: 0,
        completedChars: 0,
        completedCorrect: 0,
        seconds: 0,
        started: false,
        allDone: false,
        timeUp: false,
        finished: false,
        submitting: false,
        timer: null,
        textDisplay: '',
        textTarget: '',
        lastKeyId: ''
    };

    function isSpaceChar(ch) {
        return ch === ' ' || ch === '\t' || ch === '\u3000' || ch === '\r' || ch === '\n'
            || ch === '\u200B' || ch === '\uFEFF';
    }

    function norm(text) {
        if (!text) {
            return '';
        }
        var src = String(text);
        var out = '';
        for (var i = 0; i < src.length; i++) {
            if (!isSpaceChar(src.charAt(i))) {
                out += src.charAt(i);
            }
        }
        return out;
    }

    function posMatch(typed, target) {
        var count = 0;
        var len = Math.min(typed.length, target.length);
        for (var i = 0; i < len; i++) {
            if (typed.charAt(i) === target.charAt(i)) {
                count++;
            }
        }
        return count;
    }

    function esc(text) {
        return String(text === undefined || text === null ? '' : text)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
    }

    function currentItem() {
        if (state.idx >= items.length) {
            return null;
        }
        return items[state.idx];
    }

    function currentTargetNorm() {
        if (task.itemMode) {
            var item = currentItem();
            return item ? norm(item.c) : '';
        }
        return state.textTarget;
    }

    var inputCursor = 0;
    // IME 输入状态：中文拼音未上屏时 input.value 里是临时拼音串，
    // 计时器每秒刷新统计会把它算成“已输入”，导致进度与正确率虚高，这里用上屏快照规避。
    var composing = false;
    var composingBase = '';

    /** 已上屏的输入内容（屏蔽输入法未确认的拼音串） */
    function rawInput() {
        return composing ? composingBase : input.value;
    }

    function computeStats() {
        var typed;
        var correct;
        if (task.itemMode) {
            var target = currentTargetNorm();
            inputCursor = Math.min(norm(rawInput()).length, target.length);
            typed = state.completedChars + inputCursor;
            correct = state.completedCorrect + posMatch(norm(rawInput()), target);
        } else {
            var value = norm(rawInput());
            inputCursor = Math.min(value.length, state.textTarget.length);
            typed = inputCursor;
            correct = posMatch(value, state.textTarget);
        }

        if (typed > task.totalChars) {
            typed = task.totalChars;
        }
        if (correct > typed) {
            correct = typed;
        }

        return {
            typed: typed,
            correct: correct,
            wrong: typed - correct,
            completion: task.totalChars > 0 ? typed / task.totalChars : 0,
            accuracy: typed > 0 ? correct / typed : 0,
            speed: state.seconds > 0 ? Math.round((correct * 60) / state.seconds) : 0
        };
    }

    /** 按“已输入字符”给范文着色，保留空格与换行便于阅读 */
    function renderColored(display, typedNorm) {
        var html = '';
        var ni = 0;
        for (var i = 0; i < display.length; i++) {
            var ch = display.charAt(i);
            if (isSpaceChar(ch)) {
                html += (ch === '\n') ? '<br/>' : '&nbsp;';
                continue;
            }

            var cls = 'typing-ch';
            if (ni < typedNorm.length) {
                cls += (typedNorm.charAt(ni) === ch) ? ' is-right' : ' is-wrong';
            } else if (ni === typedNorm.length) {
                cls += ' is-current';
            }
            html += '<span class="' + cls + '">' + esc(ch) + '</span>';
            ni++;
        }
        return html;
    }

    function pinyinOf(ch) {
        if (typeof window.trans === 'function') {
            try {
                return String(window.trans(ch) || '').trim();
            } catch (e) {
                return '';
            }
        }
        return '';
    }

    function buildPinyinNote(text) {
        if (!text) {
            return '';
        }
        var parts = [];
        for (var i = 0; i < text.length; i++) {
            parts.push(pinyinOf(text.charAt(i)));
        }
        return parts.join(' ').replace(/\s+/g, ' ').trim();
    }

    /** 全部打完 / 限时结束后的统一提示文案 */
    function doneTipHtml() {
        return '<span class="typing-all-done">已打完，请点击右侧「完成并提交数据」</span>';
    }

    // 带声调韵母还原成键位字母（ā→a、ǚ→v 等），用于中文题型的首字母提示
    var TONE_BASE = {
        'ā': 'a', 'á': 'a', 'ǎ': 'a', 'à': 'a',
        'ē': 'e', 'é': 'e', 'ě': 'e', 'è': 'e',
        'ī': 'i', 'í': 'i', 'ǐ': 'i', 'ì': 'i',
        'ō': 'o', 'ó': 'o', 'ǒ': 'o', 'ò': 'o',
        'ū': 'u', 'ú': 'u', 'ǔ': 'u', 'ù': 'u',
        'ǖ': 'v', 'ǘ': 'v', 'ǚ': 'v', 'ǜ': 'v', 'ü': 'v',
        'ń': 'n', 'ň': 'n', 'ǹ': 'n', 'ḿ': 'm'
    };

    /** 某个汉字的拼音首字母（键盘上实际要按的那一个键） */
    function pinyinInitial(ch) {
        var py = pinyinOf(ch);
        if (!py) {
            return '';
        }
        var first = py.charAt(0);
        if (TONE_BASE[first]) {
            return TONE_BASE[first];
        }
        return /^[a-zA-Z]$/.test(first) ? first.toLowerCase() : '';
    }

    function render() {
        if (task.itemMode) {
            var item = currentItem();
            if (!item) {
                promptText.innerHTML = doneTipHtml();
                promptNote.innerHTML = '';
                clearKey();
                return;
            }

            promptText.innerHTML = renderColored(item.c, norm(rawInput()));

            var note = item.n;
            if (!note && task.isChinese) {
                note = buildPinyinNote(norm(item.c));
            }
            setNote(note, task.isEnglish ? '汉语意思' : '拼音提示');
            updateKeyHint();
            return;
        }

        promptText.innerHTML = renderColored(state.textDisplay, norm(rawInput()));
        if (task.isChinese) {
            // 用当前已上屏内容实时定位，避免沿用上一次统计的光标导致拼音慢一个字
            var cursor = Math.min(norm(rawInput()).length, state.textTarget.length);
            var nextChar = cursor < state.textTarget.length ? state.textTarget.charAt(cursor) : '';
            setNote(nextChar ? pinyinOf(nextChar) : '', '当前字拼音');
        }
        updateKeyHint();
    }

    function setNote(text, label) {
        if (!promptNote) {
            return;
        }
        if (!text) {
            promptNote.innerHTML = '';
            return;
        }
        // 题库释义可能有多行（多条词性），换行转成 <br/> 显示
        var body = esc(text).replace(/\r\n|\r|\n/g, '<br/>');
        promptNote.innerHTML = '<span class="typing-note-label">' + esc(label) + '</span>' + body;
    }

    function setText(id, text) {
        var el = document.getElementById(id);
        if (el) {
            el.textContent = text;
        }
    }

    function tip(text, isError) {
        if (!msgBox) {
            return;
        }
        msgBox.textContent = text || '';
        msgBox.className = isError ? 'typing-msg is-error' : 'typing-msg';
    }

    function updateStats() {
        var s = computeStats();

        setText('statProgress', s.typed + ' / ' + task.totalChars);
        setText('statCompletion', Math.round(s.completion * 100) + '%');
        setText('statAccuracy', Math.round(s.accuracy * 100) + '%');
        setText('statWrong', s.wrong + ' 字');
        setText('statSpeed', s.speed + ' 字/分');
        setText('statTime', state.seconds + ' 秒');
        setText('statGoal', task.goalSpd > 0 ? (task.goalSpd + ' 字/分') : '未设置');
        setText('statCountdown', task.seconds > 0 ? (Math.max(0, task.seconds - state.seconds) + ' 秒') : '不限时');

        return s;
    }

    function stopTimer() {
        if (state.timer) {
            window.clearInterval(state.timer);
            state.timer = null;
        }
    }

    function markStarted() {
        if (state.started || state.finished || state.timeUp) {
            return;
        }
        state.started = true;
        state.timer = window.setInterval(tick, 1000);
    }

    /** 已经打完（或时间到）之后不再自动上传，只提示学生手动提交 */
    function markAllDone() {
        if (state.allDone || state.finished) {
            return;
        }
        state.allDone = true;
        stopTimer();
        render();
        updateStats();
        highlightFinish();
        tip('已全部打完！请点击右侧「完成并提交数据」提交本次数据。', false);
    }

    function highlightFinish() {
        if (btnFinish && !btnFinish.disabled) {
            btnFinish.className = 'typing-btn typing-btn--primary is-ready';
        }
    }

    function clearFinishHighlight() {
        if (btnFinish) {
            btnFinish.className = 'typing-btn typing-btn--primary';
        }
    }

    function tick() {
        if (state.finished || state.allDone) {
            return;
        }
        state.seconds++;
        updateStats();
        if (task.seconds > 0 && state.seconds >= task.seconds) {
            timeUp();
        }
    }

    /** 限时结束：停止计时并锁定输入，等待学生手动提交 */
    function timeUp() {
        if (state.timeUp || state.finished) {
            return;
        }
        state.timeUp = true;
        stopTimer();

        input.readOnly = true;
        if (task.itemMode) {
            var item = currentItem();
            if (item) {
                promptText.innerHTML = '<span class="typing-all-done">时间到！请点击右侧「完成并提交数据」</span>';
            } else {
                promptText.innerHTML = doneTipHtml();
                promptNote.innerHTML = '';
            }
        } else {
            promptText.innerHTML = '<span class="typing-all-done">时间到！请点击右侧「完成并提交数据」</span>';
        }

        clearKey();
        updateStats();
        highlightFinish();
        tip('时间到！请点击右侧「完成并提交数据」提交本次数据。', false);
    }

    // 符号键 → 虚拟键盘键帽 id（typing.aspx #keyboard 的命名），
    // 原先只认字母数字，标点符号从不亮键帽，这里补齐。
    var SYMBOL_KEY_IDS = {
        '~': 'keyDHSY', '`': 'keyDHSY',
        '!': 'key1', '@': 'key2', '#': 'key3', '$': 'key4', '%': 'key5',
        '^': 'key6', '&': 'key7', '*': 'key8', '(': 'key9', ')': 'key0',
        '_': 'keyJHSY', '-': 'keyJHSY', '+': 'keyDHJH', '=': 'keyDHJH',
        '|': 'keyXXSX', '\\': 'keyXXSX',
        '{': 'keyZKH', '[': 'keyZKH', '}': 'keyYKH', ']': 'keyYKH',
        ':': 'keyFHMH', ';': 'keyFHMH', '"': 'keyDYSY', "'": 'keyDYSY',
        '<': 'keyDHXY', ',': 'keyDHXY', '>': 'keyJHDY', '.': 'keyJHDY',
        '?': 'keyXXWH', '/': 'keyXXWH'
    };

    function keyIdOf(ch) {
        if (!ch) {
            return '';
        }
        if (ch === ' ') {
            return 'keyKG';
        }
        if (/^[a-zA-Z0-9]$/.test(ch)) {
            return 'key' + ch.toUpperCase();
        }
        return SYMBOL_KEY_IDS[ch] || '';
    }

    function highlightKey(ch) {
        // 手势键盘钩子：无论键帽能否亮出，手指提示都要跟上
        if (window.TypingHand) {
            window.TypingHand.show(ch);
        }
        var keyId = keyIdOf(ch);
        if (!keyId) {
            return;
        }

        if (state.lastKeyId) {
            var old = document.getElementById(state.lastKeyId);
            if (old) {
                old.style.backgroundImage = 'url(../images/fingering/keycom.gif)';
            }
        }

        var el = document.getElementById(keyId);
        if (el) {
            el.style.backgroundImage = 'url(../images/fingering/keycom2.gif)';
            state.lastKeyId = keyId;
        }
    }

    function clearKey() {
        if (window.TypingHand) {
            window.TypingHand.clear();
        }
        if (!state.lastKeyId) {
            return;
        }
        var el = document.getElementById(state.lastKeyId);
        if (el) {
            el.style.backgroundImage = 'url(../images/fingering/keycom.gif)';
        }
        state.lastKeyId = '';
    }

    /**
     * 刷新虚拟键盘的键位提示。
     * 关键点：不能只在“输入之后”才高亮——那样每个单词的首字母永远不会亮，
     * 学生会看到提示总比手慢一拍。这里在每次渲染（含进入新单词）时都提前亮出下一个待按键，
     * 与平台 Finger.js 的 nextword() 行为保持一致。
     */
    function updateKeyHint() {
        if (state.finished || state.timeUp || state.allDone) {
            clearKey();
            return;
        }

        var value = norm(rawInput());
        var target = task.itemMode ? currentTargetNorm() : state.textTarget;
        if (!target) {
            clearKey();
            return;
        }

        if (task.isEnglish) {
            // 英文：提前亮出下一个待输入的字母（含每个单词的首字母）
            highlightKey(target.charAt(value.length));
            return;
        }

        // 中文：输入法敲的是拉丁字母，提前亮出下一个汉字拼音的首字母
        var initial = pinyinInitial(target.charAt(value.length));
        if (initial) {
            highlightKey(initial);
        } else {
            clearKey();
        }
    }

    function advanceItem() {
        var target = currentTargetNorm();
        state.completedChars += target.length;
        state.completedCorrect += target.length;
        state.idx++;
        input.value = '';
        clearKey();
        render();
        updateStats();
    }

    function onInput() {
        if (state.finished || state.submitting || state.timeUp) {
            return;
        }
        markStarted();

        if (task.itemMode) {
            var target = currentTargetNorm();
            if (!target) {
                // 已全部打完，后续输入不再计入
                return;
            }

            var value = norm(input.value);

            if (value.length > target.length) {
                var overflow = value.length - target.length;
                input.value = input.value.substring(0, input.value.length - overflow);
                value = norm(input.value);
            }

            // 键位提示统一交给 render() → updateKeyHint() 处理（进入新词也要立刻亮起）
            render();
            updateStats();

            if (target.length > 0 && value === target) {
                advanceItem();
                if (state.idx >= items.length) {
                    markAllDone();
                }
            }
            return;
        }

        render();
        var s = updateStats();

        if (s.typed >= task.totalChars) {
            markAllDone();
        }
    }

    /** 学生手动点“完成并提交数据”时调用；不再有自动提交分支 */
    function finish() {
        if (state.finished || state.submitting) {
            return;
        }

        var s = computeStats();

        var tooLittle = (s.typed < MIN_CHARS && state.seconds < MIN_SECONDS);
        var noContent = s.typed === 0;

        if (noContent || tooLittle) {
            tip('打字数量太少（至少 10 字或练习 10 秒以上），请先练习一会儿再点完成。', true);
            showAgainButton();
            return;
        }

        state.submitting = true;
        if (btnFinish) {
            btnFinish.disabled = true;
        }
        clearFinishHighlight();
        tip('正在提交数据，请稍候…', false);

        var form = new FormData();
        form.append('id', task.id);
        form.append('totalChars', task.totalChars);
        form.append('typedChars', s.typed);
        form.append('correctChars', s.correct);
        form.append('wrongChars', s.wrong);
        form.append('seconds', state.seconds);

        var xhr = new XMLHttpRequest();
        var settled = false;

        function release() {
            state.submitting = false;
            if (btnFinish && !state.finished) {
                btnFinish.disabled = false;
            }
        }

        function onTimeout() {
            if (settled) {
                return;
            }
            settled = true;
            release();
            tip('提交超时，数据可能未保存。请检查网络后再次点击「完成并提交数据」。', true);
        }

        xhr.open('POST', task.saveUrl, true);
        xhr.timeout = UPLOAD_TIMEOUT;
        xhr.ontimeout = onTimeout;
        xhr.onerror = onTimeout;
        xhr.onabort = onTimeout;
        xhr.onreadystatechange = function () {
            if (xhr.readyState !== 4) {
                return;
            }
            if (settled) {
                return;
            }
            settled = true;

            release();

            if (xhr.status === 0) {
                tip('提交失败：网络中断或请求超时。请检查网络后再次点击「完成并提交数据」。', true);
                return;
            }

            if (xhr.status !== 200) {
                tip('提交失败（HTTP ' + xhr.status + '）。请稍后再次点击「完成并提交数据」。', true);
                return;
            }

            var data = null;
            try {
                data = JSON.parse(xhr.responseText);
            } catch (e) {
                data = null;
            }

            if (!data) {
                tip('提交返回内容异常，请再次点击「完成并提交数据」。', true);
                return;
            }

            if (!data.success) {
                tip(data.message || '本次数据未记录。', true);
                showAgainButton();
                return;
            }

            state.finished = true;
            stopTimer();
            showResult(data);
        };
        xhr.send(form);
    }

    function showAgainButton() {
        var again = document.getElementById('btnAgain');
        if (again) {
            again.style.display = '';
        }
    }

    function showResult(data) {
        if (input) {
            input.readOnly = true;
        }
        clearFinishHighlight();
        if (btnFinish) {
            btnFinish.disabled = true;
            btnFinish.textContent = data.locked ? '数据已锁定' : '数据已提交';
        }
        // 学生视线所在的区域也要换成结果文案，避免停留在“请点击提交”上
        if (promptText) {
            promptText.innerHTML = data.locked
                ? '<span class="typing-all-done">教师已批阅，数据已锁定</span>'
                : '<span class="typing-all-done">数据已提交，谢谢！</span>';
        }
        if (promptNote) {
            promptNote.innerHTML = '';
        }
        clearKey();

        if (!resultPanel) {
            tip(data.message || '数据已提交。', false);
            showAgainButton();
            return;
        }

        // 得分按学分（0~10）展示，服务端已折算；旧字段 score 为百分制备用
        var credit = (typeof data.credit === 'number') ? data.credit : Math.round((data.score || 0) / 10);
        setText('resScore', credit);
        setText('resSpeed', data.speed);
        setText('resAccuracy', Math.round((data.accuracy || 0) * 100) + ' %');
        setText('resCompletion', Math.round((data.completion || 0) * 100) + ' %');
        setText('resTyped', data.typedChars + ' / ' + data.totalChars);
        setText('resTime', data.seconds + ' 秒');
        setText('resPass', data.passed ? '达标' : '未达标');
        setText('resMessage', data.message || '');
        setText('resRank', data.rankMessage || (data.rankSynced ? '已同步排行榜' : '未同步排行榜'));

        resultPanel.removeAttribute('hidden');
        tip('', false);
        showAgainButton();

        try {
            resultPanel.scrollIntoView({ behavior: 'smooth', block: 'center' });
        } catch (e) {
            resultPanel.scrollIntoView();
        }
    }

    function bind() {
        input.addEventListener('input', function () {
            if (!composing) {
                onInput();
            }
        });
        input.addEventListener('compositionstart', function () {
            composing = true;
            // 记住上屏内容，未确认的拼音串不计入统计与进度
            composingBase = input.value;
        });
        input.addEventListener('compositionend', function () {
            composing = false;
            composingBase = '';
            onInput();
        });
        input.addEventListener('paste', function (e) {
            e.preventDefault();
            return false;
        });
        input.addEventListener('drop', function (e) {
            e.preventDefault();
            return false;
        });
        input.addEventListener('dragover', function (e) {
            e.preventDefault();
            return false;
        });

        if (btnFinish) {
            btnFinish.addEventListener('click', function () {
                finish();
            });
        }

        var againBtn = document.getElementById('btnAgain');
        if (againBtn) {
            againBtn.addEventListener('click', function () {
                window.location.href = window.location.href;
            });
        }

        var missionBtn = document.getElementById('btnMission');
        var missionPanel = document.getElementById('typingMission');
        if (missionBtn && missionPanel) {
            missionBtn.addEventListener('click', function () {
                if (missionPanel.hasAttribute('hidden')) {
                    missionPanel.removeAttribute('hidden');
                } else {
                    missionPanel.setAttribute('hidden', 'hidden');
                }
            });
        }
    }

    function init() {
        if (items.length === 0) {
            tip('本次打字活动没有可用内容，请联系任课教师。', true);
            if (btnFinish) {
                btnFinish.disabled = true;
            }
            return;
        }

        if (!task.itemMode) {
            var display = '';
            for (var i = 0; i < items.length; i++) {
                if (display.length > 0) {
                    display += '\n';
                }
                display += items[i].c;
            }
            state.textDisplay = display;
            state.textTarget = norm(display);
        }

        if (keyPad) {
            keyPad.style.display = task.itemMode || task.isEnglish ? '' : 'none';
        }

        bind();
        render();
        updateStats();
        try {
            input.focus();
        } catch (e) {
            // 忽略聚焦异常
        }
    }

    function ready() {
        init();
    }

    if (window.jQuery) {
        window.jQuery(ready);
    } else if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', ready);
    } else {
        ready();
    }
})();
