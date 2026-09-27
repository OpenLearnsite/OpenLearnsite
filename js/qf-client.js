/*!
 * qf-client.js —— 数据收集表（quickform 式）前端小工具。ES5、无依赖、可选。
 *
 * 用法（H5 里引入即可，也可以自己写 fetch，接口一样）：
 *   <script src="/js/qf-client.js" data-qf="5"></script>
 *   QF.post({ q1: "答案" }, function (err, res) { ... });   // 同一学生重复提交 = 修改
 *   QF.load(function (err, res) { ... });                   // res.mine 为上次提交，可回填表单
 *
 * qid 来源优先级：window.QF_ID（由 /student/qf.aspx 注入）> script 的 data-qf > URL 的 ?qid=
 */
(function (window, document) {
    "use strict";

    var QF = {};
    QF.version = "1.0.0";

    // ---- qid ----
    QF.id = 0;
    if (window.QF_ID !== undefined && window.QF_ID !== null && window.QF_ID !== "") {
        QF.id = parseInt(window.QF_ID, 10) || 0;
    }
    if (!QF.id) {
        var script = document.currentScript;
        if (!script) {
            var list = document.getElementsByTagName("script");
            script = list.length ? list[list.length - 1] : null;
        }
        if (script && script.getAttribute) {
            QF.id = parseInt(script.getAttribute("data-qf"), 10) || 0;
        }
    }
    if (!QF.id) {
        var matched = /[?&]qid=(\d+)/.exec(window.location.search || "");
        if (matched) {
            QF.id = parseInt(matched[1], 10) || 0;
        }
    }

    // ---- 接口地址与学生身份（服务端注入） ----
    QF.api = window.QF_API || "/student/qfc.ashx";
    QF.me = (window.QF_ME === undefined) ? null : window.QF_ME;

    function buildUrl(extra) {
        var url = QF.api + (QF.api.indexOf("?") >= 0 ? "&" : "?") + "qid=" + encodeURIComponent(QF.id);
        if (extra) {
            url += "&" + extra;
        }
        return url;
    }

    function request(method, url, body, cb) {
        var finished = false;
        function finish(err, res) {
            if (finished) {
                return;
            }
            finished = true;
            if (typeof cb === "function") {
                cb(err, res);
            }
        }

        var xhr;
        try {
            xhr = window.XMLHttpRequest ? new window.XMLHttpRequest() : new window.ActiveXObject("Microsoft.XMLHTTP");
        } catch (e) {
            finish(new Error("XMLHttpRequest 不可用"), null);
            return;
        }

        xhr.open(method, url, true);
        if (method === "POST") {
            xhr.setRequestHeader("Content-Type", "application/json; charset=utf-8");
        }

        xhr.onreadystatechange = function () {
            if (xhr.readyState !== 4) {
                return;
            }
            var res = null;
            var text = xhr.responseText || "";
            if (text) {
                try {
                    res = JSON.parse(text);
                } catch (parseError) {
                    res = null;
                }
            }
            if (xhr.status >= 200 && xhr.status < 300 && res && res.success) {
                finish(null, res);
            } else {
                finish(new Error((res && (res.msg || res.code)) || ("HTTP " + xhr.status)), res);
            }
        };

        try {
            xhr.send(method === "POST" ? JSON.stringify(body || {}) : null);
        } catch (sendError) {
            finish(sendError, null);
        }
    }

    /**
     * 提交数据。data 必须是普通对象；同一 qid 同一学生重复提交是“修改”，不会新增。
     * cb(err, res)：成功时 res.updated 为 true 表示改的是已有记录。
     */
    QF.post = function (data, cb) {
        if (!QF.id) {
            if (typeof cb === "function") {
                cb(new Error("缺少 qid"), null);
            }
            return;
        }
        request("POST", buildUrl(""), { action: "submit", data: data || {} }, cb);
    };

    /** 读取自己上次提交（回填表单用）。cb(err, res)，res.mine 为空表示还没提交过。 */
    QF.load = function (cb) {
        if (!QF.id) {
            if (typeof cb === "function") {
                cb(new Error("缺少 qid"), null);
            }
            return;
        }
        request("GET", buildUrl("scope=mine"), null, cb);
    };

    /** 学生收集页地址（发给学生用） */
    QF.pageUrl = function () {
        return "/student/qf.aspx?qid=" + encodeURIComponent(QF.id);
    };

    /** 老师汇总大屏地址 */
    QF.dashUrl = function () {
        return "/teacher/qfdash.aspx?qid=" + encodeURIComponent(QF.id);
    };

    window.QF = QF;
})(window, document);