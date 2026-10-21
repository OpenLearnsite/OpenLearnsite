/* 环节评价 · 学生自评卡片交互
   按 class 选择器工作，避免用户控件 ClientID 前缀问题。 */
(function () {
    'use strict';

    function refresh(panel) {
        var picked = panel.querySelectorAll('input[type=radio]:checked');
        var counter = panel.querySelector('.gauge-panel-count');
        if (counter) {
            counter.textContent = String(picked.length);
        }
        var labels = panel.querySelectorAll('.gauge-level');
        for (var i = 0; i < labels.length; i++) {
            labels[i].classList.remove('is-on');
        }
        for (var j = 0; j < picked.length; j++) {
            if (picked[j].parentNode) {
                picked[j].parentNode.classList.add('is-on');
            }
        }
    }

    function setMsg(panel, cls, text) {
        var msg = panel.querySelector('.gauge-panel-msg');
        if (!msg) {
            return;
        }
        msg.className = 'gauge-panel-msg' + (cls ? ' ' + cls : '');
        msg.textContent = text || '';
    }

    function submit(panel, button) {
        var total = parseInt(panel.getAttribute('data-count') || '0', 10);
        if (total <= 0) {
            return;
        }

        var sel = [];
        var score = 0;
        for (var i = 1; i <= total; i++) {
            var radio = panel.querySelector('input[name="gaugeItem' + i + '"]:checked');
            if (!radio) {
                setMsg(panel, 'is-err', '第 ' + i + ' 项还没选，请全部选完再保存。');
                return;
            }
            sel.push(i + ':' + radio.value);
            score += parseInt(radio.value, 10);
        }

        button.disabled = true;
        var originText = button.textContent;
        button.textContent = '保存中…';

        var data = new FormData();
        data.append('lid', panel.getAttribute('data-lid') || '');
        data.append('cid', panel.getAttribute('data-cid') || '');
        data.append('mid', panel.getAttribute('data-mid') || '');
        data.append('gid', panel.getAttribute('data-gid') || '');
        data.append('sel', sel.join('|'));

        var url = panel.getAttribute('data-url') || '';

        fetch(url, {
            method: 'POST',
            body: data,
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        })
            .then(function (res) { return res.json(); })
            .then(function (result) {
                button.disabled = false;
                if (result && result.ok) {
                    var state = panel.querySelector('.gauge-panel-state');
                    if (state) {
                        state.className = 'gauge-panel-state is-done';
                        state.textContent = '已保存 ' + result.score + '/' + (total * 3);
                    }
                    button.textContent = '重新保存';
                    setMsg(panel, 'is-ok', '自评已保存，随时可以修改后重新保存。');
                } else {
                    button.textContent = originText;
                    setMsg(panel, 'is-err', (result && result.msg) ? result.msg : '保存失败，请稍后再试。');
                }
            })
            .catch(function () {
                button.disabled = false;
                button.textContent = originText;
                setMsg(panel, 'is-err', '网络异常，保存失败。');
            });
    }

    function setup(panel) {
        if (panel.getAttribute('data-bound') === '1') {
            return;
        }
        panel.setAttribute('data-bound', '1');

        panel.addEventListener('change', function () { refresh(panel); });
        refresh(panel);

        var button = panel.querySelector('.gauge-panel-submit');
        if (button) {
            button.addEventListener('click', function () { submit(panel, button); });
        }
    }

    function init() {
        var panels = document.querySelectorAll('.gauge-panel');
        for (var i = 0; i < panels.length; i++) {
            setup(panels[i]);
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
