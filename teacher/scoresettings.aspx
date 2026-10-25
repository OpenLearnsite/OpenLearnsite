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
        .score-msg.ok { color: #16a34a; }
        .back-link { margin-bottom: 15px; font-size: 12px; color: #007bff; cursor: pointer; }
        .back-link:hover { text-decoration: underline; }
        .score-emoji-btn { padding: 4px 8px; border: 1px solid #ddd; border-radius: 4px; background: #fff; cursor: pointer; font-size: 14px; line-height: 1; }
        .score-emoji-btn:hover { background: #f0f0f0; }
        .emoji-picker { position: absolute; z-index: 9999; display: none; max-width: 268px; padding: 6px; background: #fff; border: 1px solid #ddd; border-radius: 6px; box-shadow: 0 4px 12px rgba(0,0,0,.15); }
        .emoji-picker button { padding: 4px 6px; border: none; border-radius: 4px; background: none; cursor: pointer; font-size: 18px; line-height: 1; }
        .emoji-picker button:hover { background: #eef2f7; }
        .emoji-picker .emoji-clear { font-size: 12px; color: #666; }
    </style>

    <div class="back-link" onclick="window.history.back();">← 返回上一页</div>

    <div class="score-settings-section">
        <div class="score-settings-title">当前评分项列表</div>
        
        <div class="score-options-list">
            <div class="score-options-title">+ 加分项</div>
            <asp:Repeater ID="rptAddOptions" runat="server">
                <ItemTemplate>
                    <span class="score-option-tag add"><%# string.IsNullOrEmpty(Convert.ToString(Eval("icon"))) ? "" : Eval("icon") + " " %><%# Eval("name") %> <%# Convert.ToInt32(Eval("score")) >= 0 ? "+" + Eval("score") : Eval("score").ToString() %></span>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        
        <div class="score-options-list">
            <div class="score-options-title">- 扣分项</div>
            <asp:Repeater ID="rptSubOptions" runat="server">
                <ItemTemplate>
                    <span class="score-option-tag sub"><%# string.IsNullOrEmpty(Convert.ToString(Eval("icon"))) ? "" : Eval("icon") + " " %><%# Eval("name") %> -<%# Math.Abs(Convert.ToInt32(Eval("score"))) %></span>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">添加评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">类型：</span>
            <select id="ddlAddType" name="ddlAddType" class="score-input" style="width:80px;">
                <option value="add">加分</option>
                <option value="sub">扣分</option>
            </select>
            <span style="font-weight:bold;">图标：</span>
            <input type="text" id="txtAddIcon" name="txtAddIcon" class="score-input" placeholder="可选" maxlength="4" style="width:56px;" />
            <button type="button" class="score-emoji-btn" onclick="toggleEmojiPicker('txtAddIcon', this)" title="选择常用图标">😀</button>
            <span style="font-weight:bold;">名称：</span>
            <input type="text" id="txtAddName" name="txtAddName" class="score-input" placeholder="输入名称" style="width:150px;" />
            <span style="font-weight:bold;">分值：</span>
            <input type="number" id="txtAddScore" name="txtAddScore" class="score-input" placeholder="可填负整数" min="-100" max="100" style="width:90px;" />
            <button type="submit" name="Action" value="AddScoreOption" class="score-btn add" onclick="return validateAdd();">添加评分项</button>
        </div>
        <asp:Label ID="lblAddMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">修改评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">评语：</span>
            <asp:DropDownList ID="DDLEditOption" runat="server" ClientIDMode="Static" CssClass="score-input" style="width:220px;"></asp:DropDownList>
            <span style="font-weight:bold;">图标：</span>
            <input type="text" id="txtEditIcon" name="txtEditIcon" class="score-input" placeholder="留空=清除图标" maxlength="4" style="width:100px;" />
            <button type="button" class="score-emoji-btn" onclick="toggleEmojiPicker('txtEditIcon', this)" title="选择常用图标">😀</button>
            <span style="font-weight:bold;">新名称：</span>
            <input type="text" id="txtEditNewName" name="txtEditNewName" class="score-input" placeholder="留空表示不改" style="width:150px;" />
            <span style="font-weight:bold;">新分值：</span>
            <input type="number" id="txtEditScore" name="txtEditScore" class="score-input" placeholder="可填负整数" min="-100" max="100" style="width:90px;" />
            <button type="submit" name="Action" value="EditScoreOption" class="score-btn add" onclick="return validateEdit();">修改评分项</button>
        </div>
        <asp:Label ID="lblEditMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <div class="score-settings-section">
        <div class="score-settings-title">删除评分项</div>
        <div class="score-input-group">
            <span style="font-weight:bold;">评语：</span>
            <asp:DropDownList ID="DDLDelOption" runat="server" ClientIDMode="Static" CssClass="score-input" style="width:220px;"></asp:DropDownList>
            <button type="submit" name="Action" value="DeleteScoreOption" class="score-btn sub" onclick="return validateDelete();">删除评分项</button>
        </div>
        <asp:Label ID="lblDelMsg" runat="server" CssClass="score-msg"></asp:Label>
    </div>

    <div id="emojiPicker" class="emoji-picker"></div>

    <script type="text/javascript">
        // 按钮本身是 submit，name="Action" value="AddScoreOption" 等会随表单提交；
        // 这里只做前端校验，返回 false 时阻止提交。
        function validateAdd() {
            var name = document.getElementById('txtAddName').value;
            var score = document.getElementById('txtAddScore').value;

            if (!name || !score) {
                alert('请填写名称和分值');
                return false;
            }

            return true;
        }

        // ---- 常用图标选择器 ----
        var EMOJIS = ['✨', '⭐', '🌟', '❓', '🏆', '🤝', '👍', '🎯', '✅', '❌', '📚', '📝',
                      '🧹', '🧠', '💡', '🔥', '🎉', '😊', '😴', '🪑', '🗑️', '💻', '⏳', '🔊', '😠'];
        var emojiTarget = null;

        function toggleEmojiPicker(targetId, btn) {
            var picker = document.getElementById('emojiPicker');
            if (picker.style.display === 'block' && emojiTarget === targetId) {
                picker.style.display = 'none';
                return;
            }
            if (!picker.getAttribute('data-built')) {
                for (var i = 0; i < EMOJIS.length; i++) {
                    var b = document.createElement('button');
                    b.type = 'button';
                    b.textContent = EMOJIS[i];
                    b.onclick = function () { setEmoji(this.textContent); };
                    picker.appendChild(b);
                }
                var clearBtn = document.createElement('button');
                clearBtn.type = 'button';
                clearBtn.className = 'emoji-clear';
                clearBtn.textContent = '清除';
                clearBtn.onclick = function () { setEmoji(''); };
                picker.appendChild(clearBtn);
                picker.setAttribute('data-built', '1');
            }
            emojiTarget = targetId;
            var rect = btn.getBoundingClientRect();
            picker.style.left = (rect.left + window.pageXOffset) + 'px';
            picker.style.top = (rect.bottom + window.pageYOffset + 4) + 'px';
            picker.style.display = 'block';
        }

        function setEmoji(value) {
            if (emojiTarget) {
                var input = document.getElementById(emojiTarget);
                if (input) input.value = value;
            }
            document.getElementById('emojiPicker').style.display = 'none';
        }

        document.addEventListener('click', function (ev) {
            var picker = document.getElementById('emojiPicker');
            if (picker.style.display !== 'block') return;
            if (picker.contains(ev.target)) return;
            if (ev.target.className && String(ev.target.className).indexOf('score-emoji-btn') >= 0) return;
            picker.style.display = 'none';
        });

        // 选择要修改的评语时，把该条当前图标回填到图标框（留空保存即清除图标）
        (function () {
            var opt = document.getElementById('DDLEditOption');
            if (!opt) return;
            opt.onchange = function () {
                var o = this.options[this.selectedIndex];
                document.getElementById('txtEditIcon').value = o ? (o.getAttribute('data-icon') || '') : '';
            };
        })();

        function validateEdit() {
            var opt = document.getElementById('DDLEditOption');
            var newName = document.getElementById('txtEditNewName').value;
            var score = document.getElementById('txtEditScore').value;
            var icon = document.getElementById('txtEditIcon').value;

            if (!opt || !opt.value) {
                alert('请选择要修改的评语');
                return false;
            }

            var origIcon = opt.options[opt.selectedIndex] ? (opt.options[opt.selectedIndex].getAttribute('data-icon') || '') : '';

            if (!newName && !score && icon === origIcon) {
                alert('请至少修改一项（图标、名称或分值）');
                return false;
            }

            return true;
        }

        function validateDelete() {
            var opt = document.getElementById('DDLDelOption');

            if (!opt || !opt.value) {
                alert('请选择要删除的评语');
                return false;
            }

            return confirm('确定要删除该评分项吗？删除后 start.aspx 的快捷评语将同步更新。');
        }
    </script>
</asp:Content>