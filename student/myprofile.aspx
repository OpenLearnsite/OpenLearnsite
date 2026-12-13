<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="myprofile.aspx.cs" Inherits="Student_myprofile" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <style>
        .pfx-page { display: flex; flex-direction: column; gap: 1.5rem; }
        .pfx-body { display: flex; gap: 1.25rem; align-items: flex-start; }
        .pfx-nav {
            width: 190px; flex: 0 0 190px;
            background: #fff; border: 1px solid #e2e8f0; border-radius: 1rem;
            box-shadow: 0 4px 12px rgba(15, 23, 42, .04);
            padding: .5rem; display: flex; flex-direction: column; gap: .25rem;
        }
        .pfx-tab {
            display: flex; align-items: center; gap: .55rem;
            padding: .65rem .8rem; border-radius: .7rem;
            font-size: .9rem; font-weight: 600; color: #475569;
            background: transparent; border: 0; cursor: pointer; text-align: left;
            white-space: nowrap; transition: background .18s, color .18s;
        }
        .pfx-tab:hover { background: #f1f5f9; color: #1e293b; }
        .pfx-tab.active { background: #eff6ff; color: #1d4ed8; box-shadow: inset 0 0 0 1px #bfdbfe; }
        .pfx-tab i { width: 18px; text-align: center; font-size: .95rem; }
        .pfx-main {
            flex: 1 1 auto; min-width: 0;
            background: #fff; border: 1px solid #e2e8f0; border-radius: 1rem;
            box-shadow: 0 4px 12px rgba(15, 23, 42, .04);
            overflow: hidden;
        }
        .pfx-frame { display: block; width: 100%; border: none; height: clamp(480px, calc(100vh - 280px), 1000px); }
        @media (max-width: 900px) {
            .pfx-body { flex-direction: column; }
            .pfx-nav { width: 100%; flex: none; flex-direction: row; overflow-x: auto; }
            .pfx-frame { height: clamp(420px, calc(100vh - 320px), 900px); }
        }
    </style>

    <!-- Page Header -->
    <div class="flex items-center gap-4 mb-6 p-5 bg-gradient-to-r from-blue-600 to-indigo-600 rounded-2xl shadow text-white">
        <div class="w-12 h-12 rounded-xl bg-white/20 flex items-center justify-center flex-shrink-0">
            <svg class="w-7 h-7" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"/></svg>
        </div>
        <div class="min-w-0">
            <h2 class="text-xl font-bold tracking-tight truncate">我的资料</h2>
            <p class="text-blue-100 text-sm mt-0.5">个人信息 · 学习档案</p>
        </div>
    </div>

    <div class="pfx-page">
        <div class="pfx-body">
            <nav class="pfx-nav" aria-label="资料导航">
                <button type="button" class="pfx-tab active" data-url="../profile/mygroup.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-users" aria-hidden="true"></i>小组
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/mysign.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-check-square-o" aria-hidden="true"></i>签到
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/myterm.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-trophy" aria-hidden="true"></i>成果
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/myphoto.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-picture-o" aria-hidden="true"></i>相片
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/myname.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-pencil" aria-hidden="true"></i>姓名
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/mysex.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-male" aria-hidden="true"></i>性别
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/mypwd.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-lock" aria-hidden="true"></i>密码
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/myclass.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-building-o" aria-hidden="true"></i>班级
                </button>
                <button type="button" class="pfx-tab" data-url="../profile/mychange.aspx" onclick="pfxSwitch(this)">
                    <i class="fa fa-star" aria-hidden="true"></i>组长
                </button>
            </nav>

            <div class="pfx-main">
                <iframe id="pfxFrame" class="pfx-frame" src="../profile/mygroup.aspx" title="我的资料"></iframe>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function pfxSwitch(btn) {
            var tabs = document.querySelectorAll('.pfx-tab');
            for (var i = 0; i < tabs.length; i++) {
                tabs[i].className = 'pfx-tab';
            }
            btn.className = 'pfx-tab active';
            var url = btn.getAttribute('data-url');
            var frame = document.getElementById('pfxFrame');
            if (url && frame) {
                frame.src = url;
            }
        }
    </script>
</asp:Content>
