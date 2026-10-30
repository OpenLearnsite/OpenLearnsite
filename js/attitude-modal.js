/**
 * attitude-modal.js — 课堂评价原生 Modal（iframe 方式）
 * 替代 tinybox，保持原有 attitude.aspx / attitudegroup.aspx 功能不变
 *
 * v62（2026-10-17）：
 *   openModal 支持「高度自适应」——height 传 0 时按 iframe 内容实际高度撑开，
 *   上限 70vh。原来写死 400×420，服务器上 12 条评语放 4 列时底部「确定」被裁掉。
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

        if (height) {
            // 固定高度（老行为）
            modal.style.height = height + 'px';
            iframe.style.height = '100%';
            iframe.onload = null;
        } else {
            // 高度自适应：同源可读内容高度；跨域/读不到就给个稳妥的 520
            modal.style.height = 'auto';
            iframe.style.height = '180px';
            iframe.onload = function () {
                var h = 0;
                try {
                    var doc = iframe.contentDocument;
                    var b = doc.body ? doc.body.scrollHeight : 0;
                    var de = doc.documentElement ? doc.documentElement.scrollHeight : 0;
                    h = Math.max(b, de);
                } catch (e) {
                    h = 0;
                }
                if (!h) { h = 520; }
                // v65：明细列表会让内容变高 —— 上限由 70vh 放到 85vh，尽量不出滚动条
                var max = Math.round(window.innerHeight * 0.85);
                if (h > max) { h = max; }
                if (h < 180) { h = 180; }
                iframe.style.height = h + 'px';
            };
        }

        iframe.src = url;
        document.getElementById('attOverlay').classList.add('is-open');
        modal.classList.add('is-open');
    }

    function closeModal() {
        document.getElementById('attOverlay').classList.remove('is-open');
        document.getElementById('attModal').classList.remove('is-open');
        var iframe = document.getElementById('attIframe');
        iframe.onload = null;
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
        // v65：带时间戳，避免浏览器复用旧页面 —— 刚加的分要立刻能在明细里看到
        var url = '../teacher/attitude.aspx?qid=' + q + '&qname=' + m + '&qattitude=' + a + '&qcid=' + c
            + '&_t=' + (new Date().getTime());
        openModal(url, 520, 0);   // v65：加了「本课表现分明细」后 400 偏窄，加宽到 520；高度仍自适应（上限 85vh）
    };

    window.attitudegroup = function (g, m, q, c) {
        var url = '../teacher/attitudegroup.aspx?sg=' + g + '&ld=' + m + '&qd=' + q + '&qcid=' + c;
        openModal(url, 560, 0);
    };
})();
