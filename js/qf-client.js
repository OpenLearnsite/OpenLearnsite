/*!
 * qf-client.js —— 数据收集表（quickform 式）前端小工具。ES5、无依赖、可选。
 *
 * 用法（H5 里引入即可，也可以自己写 fetch，接口一样）：
 *   <script src="/js/qf-client.js" data-qf="5"></script>
 *   QF.post({ q1: "答案" }, function (err, res) { ... });   // 同一学生重复提交 = 修改
 *   QF.load(function (err, res) { ... });                   // res.mine 为上次提交，可回填表单
 *   QF.graded                                              // true = 已被老师批阅，不能再提交（QF.post 直接报错）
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
    // 教师端「详细收集页」预览某个学生时由服务端注入；学生端恒为 0
    QF.sid = parseInt(window.QF_SID, 10) || 0;
    if (!QF.sid) {
        // 兜底：模板把自己的脚本放在注入脚本之前时，window.QF_SID 还没定义，改从 iframe 的 ?sid= 取
        var sidMatched = /[?&]sid=(\d+)/.exec(window.location.search || "");
        if (sidMatched) {
            QF.sid = parseInt(sidMatched[1], 10) || 0;
        }
    }

    // ---- 批阅锁定 ----
    // 老师已在「详细收集页」给这份提交打了数据分：学生不能再改（服务端同样会拒绝）。
    QF.graded = window.QF_GRADED === true;
    QF.gradedMsg = window.QF_GRADED_MSG || "此文件已被老师批阅，无法重新提交。";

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
     * 提交成功后通知外层页面。学生课件页（student/ware.aspx）内嵌收集页时，
     * 用它自动刷新一次，使「已提交/完成课堂活动任务」状态即时更新。
     * 收集页直接作为顶层页面打开时 window.parent === window，不发送。
     */
    function notifyParentSubmitted(err, res) {
        if (err || !res || !res.success) {
            return;
        }
        try {
            if (window.parent && window.parent !== window) {
                window.parent.postMessage(JSON.stringify({ qfSubmitted: true, qid: QF.id }), "*");
            }
        } catch (e) {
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
        // 已批阅：不再发请求，直接把后端的拒绝结果告诉调用方
        if (QF.graded) {
            if (typeof cb === "function") {
                cb(new Error(QF.gradedMsg), { success: false, code: "graded", msg: QF.gradedMsg });
            }
            return;
        }
        request("POST", buildUrl(""), { action: "submit", data: data || {} }, function (err, res) {
            notifyParentSubmitted(err, res);
            if (typeof cb === "function") {
                cb(err, res);
            }
        });
    };

    /** 读取上次提交（回填表单用）。cb(err, res)，res.mine 为空表示还没提交过。
     *  带 QF_SID 时读的是该学生的提交（仅教师端详细收集页会用到）。 */
    QF.load = function (cb) {
        if (!QF.id) {
            if (typeof cb === "function") {
                cb(new Error("缺少 qid"), null);
            }
            return;
        }
        var extra = "scope=mine";
        // 教师预览时服务端已把 sid 挂在 QF.api 上，这里不能再拼一次（重复参数会让服务端解析失败）
        if (QF.sid && QF.api.indexOf("sid=") < 0) {
            extra += "&sid=" + encodeURIComponent(QF.sid);
        }
        request("GET", buildUrl(extra), null, function (err, res) {
            // 以服务端为准刷新批阅状态：页面打开后老师才打分的情况也能挡住提交
            if (res && typeof res.graded !== "undefined") {
                QF.graded = !!res.graded;
                if (res.gradedMsg) {
                    QF.gradedMsg = res.gradedMsg;
                }
            }
            if (typeof cb === "function") {
                cb(err, res);
            }
        });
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