<%@ Page Language="C#" AutoEventWireup="true" CodeFile="coopview.aspx.cs" Inherits="vibeoffice_coopview" ResponseEncoding="utf-8" %>
<!doctype html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>全班协作情况 - 在线 Office</title>
    <link rel="stylesheet" href="integration/admin.css" />
    <link rel="stylesheet" href="integration/coopview.css" />
</head>
<body>
    <div class="cv-page">
        <div class="cv-head">
            <div>
                <h1>全班协作情况 <span class="cv-sub">在线 Office</span></h1>
                <p class="cv-activity">活动：<%= Server.HtmlEncode(ActivityTitle) %><span id="cvSummary"></span></p>
            </div>
            <div class="cv-actions">
                <a class="adm-btn" href="<%= EditUrl %>">返回编辑活动</a>
                <button type="button" id="cvRefresh" class="adm-btn">立即刷新</button>
            </div>
        </div>

        <% if (!IsCoop) { %>
        <div class="cv-msg">该活动未开启「协作文档」，无法查看协作情况。请先到活动编辑页勾选协作文档并保存。</div>
        <% } else { %>
        <div id="cvNotice" class="cv-notice" hidden></div>
        <div id="cvGroups" class="cv-groups">
            <div class="cv-msg">正在读取在线情况…</div>
        </div>
        <% } %>
    </div>

    <% if (IsCoop) { %>
    <script type="text/javascript">
        (function () {
            var lid = <%= Lid %>;
            var apiUrl = 'api/presence.aspx?lid=' + lid + '&all=1';
            var groupsEl = document.getElementById('cvGroups');
            var noticeEl = document.getElementById('cvNotice');
            var summaryEl = document.getElementById('cvSummary');
            var timer = 0;
            var failCount = 0;
            var lastData = null;

            function clear(node) {
                while (node && node.firstChild) node.removeChild(node.firstChild);
            }

            function make(tag, cls, text) {
                var el = document.createElement(tag);
                if (cls) el.className = cls;
                if (text != null) el.textContent = text;
                return el;
            }

            function shortTime(t) {
                t = t || '';
                return t.length >= 16 ? t.substring(11, 16) : t;
            }

            function render(data) {
                lastData = data;
                clear(groupsEl);
                if (!data || !data.ok) {
                    groupsEl.appendChild(make('div', 'cv-msg', (data && data.message) || '读取失败，请稍后重试。'));
                    return;
                }
                if (data.notice) {
                    noticeEl.textContent = data.notice;
                    noticeEl.hidden = false;
                } else {
                    noticeEl.hidden = true;
                }

                var groups = data.groups || [];
                var totalOnline = 0, totalMembers = 0;
                for (var i = 0; i < groups.length; i++) {
                    totalOnline += groups[i].onlineCount || 0;
                    totalMembers += groups[i].memberCount || 0;
                }
                if (summaryEl) {
                    summaryEl.textContent = '　在线 ' + totalOnline + ' / ' + totalMembers + ' 人 · 共 ' + groups.length + ' 组（每 2 秒自动刷新）';
                }

                if (!groups.length) {
                    groupsEl.appendChild(make('div', 'cv-msg', '目前没有可显示的小组或在线成员。请确认班级已分组，并已点「开始上课」。'));
                    return;
                }

                for (var gi = 0; gi < groups.length; gi++) {
                    var g = groups[gi];
                    var card = make('section', 'cv-card');

                    var head = make('div', 'cv-card-head');
                    var leaderName = '';
                    var ms = g.members || [];
                    for (var mi = 0; mi < ms.length; mi++) {
                        if (ms[mi].leader) { leaderName = ms[mi].sname || ms[mi].snum; break; }
                    }
                    var title = make('div', 'cv-card-title');
                    title.appendChild(make('span', 'cv-group-name', g.groupTitle || ('第 ' + g.sgroup + ' 组')));
                    if (leaderName) title.appendChild(make('span', 'cv-leader', '组长：' + leaderName));
                    title.appendChild(make('span', 'cv-count', '在线 ' + (g.onlineCount || 0) + '/' + (g.memberCount || 0)));
                    head.appendChild(title);

                    var ver = g.version || { n: 0 };
                    var verText = ver.n > 0
                        ? ('当前第 ' + ver.n + ' 版' + (ver.lastSname ? (' · 最后保存：' + ver.lastSname + ' ' + shortTime(ver.time)) : ''))
                        : '尚未保存过文档';
                    head.appendChild(make('span', 'cv-ver', verText));

                    if (g.sgroup > 0) {
                        var hist = make('a', 'adm-btn cv-open', '历史版本');
                        hist.href = 'coophistory.aspx?lid=' + lid + '&gid=' + g.sgroup;
                        hist.target = '_blank';
                        head.appendChild(hist);

                        var link = make('a', 'adm-btn cv-open', '只读打开组文件');
                        link.href = 'open.aspx?lid=' + lid + '&gid=' + g.sgroup;
                        link.target = '_blank';
                        head.appendChild(link);
                    }
                    card.appendChild(head);

                    var list = make('div', 'cv-members');
                    for (var k = 0; k < ms.length; k++) {
                        var m = ms[k];
                        var row = make('div', 'cv-member' + (m.online ? ' is-online' : ' is-offline'));
                        row.appendChild(make('i', 'cv-dot'));
                        var name = make('span', 'cv-name', (m.sname || m.snum || '') + (m.leader ? '（组长）' : ''));
                        row.appendChild(name);
                        row.appendChild(make('span', 'cv-status', m.online ? '在线' : '离线'));
                        if (m.online) {
                            var posLabel = (m.pos && m.pos.label && m.pos.type && m.pos.type !== 'none') ? m.pos.label : '在线';
                            row.appendChild(make('span', 'cv-pos', posLabel));
                            if (m.dirty) row.appendChild(make('span', 'cv-dirty', '未保存'));
                            var tab = document.createElement('span');
                            tab.className = 'cv-tab';
                            row.appendChild(tab);

                            var kick = make('button', 'cv-kick', '下线');
                            kick.type = 'button';
                            kick.setAttribute('data-snum', m.snum || '');
                            kick.addEventListener('click', function () {
                                var snum = this.getAttribute('data-snum');
                                if (!snum) return;
                                if (!confirm('确定让该学生暂时下线吗？5 分钟内会拒绝其在线心跳。')) return;
                                fetch('api/presence.aspx?lid=' + lid + '&kick=' + encodeURIComponent(snum),
                                    { credentials: 'same-origin', cache: 'no-store' })
                                    .then(function (r) { return r.json(); })
                                    .then(function (d) {
                                        if (!d || !d.ok) alert((d && d.message) || '下线失败');
                                        poll();
                                    })
                                    .catch(function () { alert('下线失败'); });
                            });
                            row.appendChild(kick);
                        }
                        list.appendChild(row);
                    }
                    card.appendChild(list);
                    groupsEl.appendChild(card);
                }
            }

            function poll() {
                clearTimeout(timer);
                fetch(apiUrl, { credentials: 'same-origin', cache: 'no-store' })
                    .then(function (r) {
                        if (!r.ok) throw new Error('HTTP ' + r.status);
                        return r.json();
                    })
                    .then(function (data) {
                        failCount = 0;
                        if (!data || !data.ok) {
                            if (lastData) {
                                noticeEl.textContent = '协作信息不可用，保留上次数据并继续重试…';
                                noticeEl.hidden = false;
                            } else {
                                render(data);
                            }
                        } else {
                            render(data);
                        }
                        timer = setTimeout(poll, 2000);
                    })
                    .catch(function () {
                        failCount++;
                        if (lastData) {
                            noticeEl.textContent = '协作信息暂不可用，重试中…';
                            noticeEl.hidden = false;
                        } else if (failCount >= 2) {
                            clear(groupsEl);
                            groupsEl.appendChild(make('div', 'cv-msg', '协作信息暂不可用，重试中…'));
                        }
                        timer = setTimeout(poll, failCount >= 3 ? 5000 : 2000);
                    });
            }

            document.getElementById('cvRefresh').addEventListener('click', poll);
            poll();
        })();
    </script>
    <% } %>
</body>
</html>
