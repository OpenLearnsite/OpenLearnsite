<%@ Page Title="评分项设置" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="scoresettings.aspx.cs" Inherits="Teacher_scoresettings" %>
<%@ Register Assembly="Anthem" Namespace="Anthem" TagPrefix="anthem" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .score-settings-section { margin-bottom: 20px; padding: 20px; background: #f8f9fa; border-radius: 8px; }
        .score-settings-title { font-size: 16px; font-weight: bold; color: #333; margin-bottom: 15px; }
        .score-options-list { margin-bottom: 20px; }
        .score-options-title { font-size: 14px; font-weight: bold; color: #333; margin-bottom: 10px; }
        .score-option-tag { display: inline-block; padding: 6px 12px; margin: 5px; border-radius: 4px; font-size: 12px; }
        .score-option-tag.add { background: #28a745; color: white; }
        .score-option-tag.sub { background: #dc3545; color: white; }
        .score-input-group { display: flex; flex-wrap: wrap; gap: 10px; align-items: center; margin-bottom: 15px; }
        .score-input { padding: 6px 10px; font-size: 12px; border: 1px solid #ddd; border-radius: 4px; }
        .score-btn { padding: 8px 16px; border: none; border-radius: 4px; font-size: 12px; cursor: pointer; }
        .score-btn.add { background: #28a745; color: white; }
        .score-btn.sub { background: #dc3545; color: white; }
        .score-btn:hover { opacity: 0.8; }
        .score-msg { font-size: 12px; color: #dc3545; margin-top: 5px; }
        .back-link { margin-bottom: 15px; font-size: 12px; color: #007bff; cursor: pointer; }
        .back-link:hover { text-decoration: underline; }
    </style>

    <div class="back-link" onclick="window.history.back();">← 返回上一页</div>

    <div class="score-settings-section">
        <div class="score-settings-title">当前评分项列表</div>
        
        <div class="score-options-list">
            <div class="score-options-title">+ 加分项</div>
            <asp:Repeater ID="rptAddOptions" runat="server">
                <ItemTemplate>
                    <span class="score-option-tag add"><%# Eval("name") %> +<%# Math.Abs(Convert.ToInt32(Eval("score"))) %></span>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        
        <div class="score-options-list">
            <div class="score-options-title">- 扣分项</div>
            <asp:Repeater ID="rptSubOptions" runat="server">
                <ItemTemplate>
                    <span class="score-option-tag sub"><%# Eval("name") %> -<%# Math.Abs(Convert.ToInt32(Eval("score"))) %></span>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">添加评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">类型：</span>
            <select id="ddlAddType" class="score-input" style="width:80px;">
                <option value="add">加分</option>
                <option value="sub">扣分</option>
            </select>
            <span style="font-weight:bold;">名称：</span>
            <input type="text" id="txtAddName" class="score-input" placeholder="输入名称" style="width:150px;" />
            <span style="font-weight:bold;">分值：</span>
            <input type="number" id="txtAddScore" class="score-input" placeholder="输入分值" min="1" max="100" style="width:80px;" />
            <button class="score-btn add" onclick="addScoreOption()">添加评分项</button>
        </div>
        <asp:Label ID="lblAddMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">修改评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">类型：</span>
            <select id="ddlEditType" class="score-input" style="width:80px;">
                <option value="add">加分</option>
                <option value="sub">扣分</option>
            </select>
            <span style="font-weight:bold;">原名称：</span>
            <input type="text" id="txtEditOldName" class="score-input" placeholder="输入原名称" style="width:150px;" />
            <span style="font-weight:bold;">新名称：</span>
            <input type="text" id="txtEditNewName" class="score-input" placeholder="输入新名称" style="width:150px;" />
            <span style="font-weight:bold;">新分值：</span>
            <input type="number" id="txtEditScore" class="score-input" placeholder="输入新分值" min="1" max="100" style="width:80px;" />
            <button class="score-btn add" onclick="editScoreOption()">修改评分项</button>
        </div>
        <asp:Label ID="lblEditMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">删除评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">类型：</span>
            <select id="ddlDelType" class="score-input" style="width:80px;">
                <option value="add">加分</option>
                <option value="sub">扣分</option>
            </select>
            <span style="font-weight:bold;">名称：</span>
            <input type="text" id="txtDelName" class="score-input" placeholder="输入要删除的名称" style="width:150px;" />
            <button class="score-btn sub" onclick="deleteScoreOption()">删除评分项</button>
        </div>
        <asp:Label ID="lblDelMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <script type="text/javascript">
        function addScoreOption() {
            var type = document.getElementById('ddlAddType').value;
            var name = document.getElementById('txtAddName').value;
            var score = document.getElementById('txtAddScore').value;
            
            if (!name || !score) {
                alert('请填写名称和分值');
                return;
            }
            
            var form = document.forms[0];
            var hiddenAction = document.createElement('input');
            hiddenAction.type = 'hidden';
            hiddenAction.name = 'Action';
            hiddenAction.value = 'AddScoreOption';
            form.appendChild(hiddenAction);
            form.submit();
        }

        function editScoreOption() {
            var type = document.getElementById('ddlEditType').value;
            var oldName = document.getElementById('txtEditOldName').value;
            var newName = document.getElementById('txtEditNewName').value;
            var score = document.getElementById('txtEditScore').value;
            
            if (!oldName) {
                alert('请输入原名称');
                return;
            }
            
            if (!newName && !score) {
                alert('请至少修改一项（名称或分值）');
                return;
            }
            
            var form = document.forms[0];
            var hiddenAction = document.createElement('input');
            hiddenAction.type = 'hidden';
            hiddenAction.name = 'Action';
            hiddenAction.value = 'EditScoreOption';
            form.appendChild(hiddenAction);
            form.submit();
        }

        function deleteScoreOption() {
            var type = document.getElementById('ddlDelType').value;
            var name = document.getElementById('txtDelName').value;
            
            if (!name) {
                alert('请输入要删除的名称');
                return;
            }
            
            if (!confirm('确定要删除该评分项吗？')) {
                return;
            }
            
            var form = document.forms[0];
            var hiddenAction = document.createElement('input');
            hiddenAction.type = 'hidden';
            hiddenAction.name = 'Action';
            hiddenAction.value = 'DeleteScoreOption';
            form.appendChild(hiddenAction);
            form.submit();
        }
    </script>
</asp:Content>