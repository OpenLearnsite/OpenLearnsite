/**
 * attitude-modal.js — 课堂评价原生 Modal（iframe 方式）
 * 替代 tinybox，保持原有 attitude.aspx / attitudegroup.aspx 功能不变
 */
(function () {
    'use strict';

    /* ---------- DOM 构建 ---------- */
    function buildModal() {
        // overlay
        var ov = document.createElement('div');
        ov.className = 'att-overlay';
        ov.id = 'attOverlay';
        document.body.appendChild(ov);

        // modal
        var m = document.createElement('div');
        m.className = 'att-modal';
        m.id = 'attModal';
        m.innerHTML =
            '<button class="att-close" id="attClose" title="关闭 (Esc)">&times;</button>' +
            '<iframe class="att-iframe" id="attIframe" frameborder="0"></iframe>';
        document.body.appendChild(m);
    }

    /* ---------- 打开 / 关闭 ---------- */
    function openModal(url, width, height) {
        var modal = document.getElementById('attModal');
        var iframe = document.getElementById('attIframe');
        modal.style.width = (width || 400) + 'px';
        modal.style.height = (height || 360) + 'px';
        iframe.src = url;
        document.getElementById('attOverlay').classList.add('is-open');
        modal.classList.add('is-open');
    }

    function closeModal() {
        document.getElementById('attOverlay').classList.remove('is-open');
        document.getElementById('attModal').classList.remove('is-open');
        var iframe = document.getElementById('attIframe');
        iframe.src = 'about:blank';
    }

    /* ---------- 事件绑定 ---------- */
    function bindEvents() {
        document.getElementById('attOverlay').addEventListener('click', closeModal);
        document.getElementById('attClose').addEventListener('click', closeModal);
        document.getElementById('attModal').addEventListener('click', function (e) {
            e.stopPropagation();
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && document.getElementById('attModal').classList.contains('is-open')) {
                closeModal();
            }
        });
    }

    /* ---------- 初始化 ---------- */
    function init() {
        buildModal();
        bindEvents();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    /* ---------- 全局回调（attitude.aspx 提交成功后调用） ---------- */
    window.notifyTeacherAttitudeModalSuccess = function (shouldRefresh) {
        closeModal();
        if (shouldRefresh) {
            setTimeout(function () { location.reload(); }, 300);
        }
    };

    /* ---------- 兼容旧函数签名 ---------- */
    window.attitude = function (q, m, a, c) {
        var url = '../teacher/attitude.aspx?qid=' + q + '&qname=' + m + '&qattitude=' + a + '&qcid=' + c;
        openModal(url, 400, 420);
    };

    window.attitudegroup = function (g, m, q, c) {
        var url = '../teacher/attitudegroup.aspx?sg=' + g + '&ld=' + m + '&qd=' + q + '&qcid=' + c;
        openModal(url, 400, 300);
    };
})();
