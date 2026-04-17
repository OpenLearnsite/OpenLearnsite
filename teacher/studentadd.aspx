<%@ Page Title="" Language="C#"  StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="studentadd.aspx.cs" Inherits="Teacher_studentadd" ResponseEncoding="utf-8" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
        <meta charset="utf-8" />
<title></title>
    <style type="text/css">
        /* modal 内嵌场景：去掉页面背景和外边距 */
        html, body { margin: 0; padding: 0; background: transparent; }

        .sa-form {
            padding: 1rem 1.1rem 0.75rem;
            font-family: inherit;
        }

        /* 紧凑网格：12列 */
        .sa-grid {
            display: grid;
            grid-template-columns: repeat(12, minmax(0, 1fr));
            gap: 0.55rem 0.7rem;
        }

        .sa-grid .sa-f { display: flex; flex-direction: column; gap: 0.18rem; }
        .sa-f--3  { grid-column: span 3; }
        .sa-f--4  { grid-column: span 4; }
        .sa-f--6  { grid-column: span 6; }
        .sa-f--12 { grid-column: span 12; }

        .sa-label {
            font-size: 0.75rem;
            font-weight: 600;
            color: #475569;
            letter-spacing: 0.02em;
        }

        .sa-input, .sa-select {
            width: 100%;
            box-sizing: border-box;
            height: 2rem;
            padding: 0 0.6rem;
            border: 1px solid #cbd5e1;
            border-radius: 0.5rem;
            font-size: 0.85rem;
            color: #0f172a;
            background: #fff;
            transition: border-color 0.15s, box-shadow 0.15s;
            outline: none;
        }

        .sa-input:focus, .sa-select:focus {
            border-color: #3b82f6;
            box-shadow: 0 0 0 3px rgba(59,130,246,0.12);
        }

        .sa-input[readonly] {
            background: #f1f5f9;
            color: #94a3b8;
            cursor: default;
        }

        /* 分隔线 */
        .sa-divider {
            grid-column: span 12;
            border: none;
            border-top: 1px solid #e2e8f0;
            margin: 0.1rem 0;
        }

        /* 反馈 + 操作行 */
        .sa-footer {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-top: 0.8rem;
            padding-top: 0.65rem;
            border-top: 1px solid #e2e8f0;
        }

        .sa-msg {
            font-size: 0.8rem;
            color: #0f172a;
            min-height: 1.2em;
        }

        .sa-btn {
            height: 2.1rem;
            padding: 0 1.2rem;
            border: none;
            border-radius: 0.5rem;
            background: #2563eb;
            color: #fff;
            font-size: 0.85rem;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.15s;
        }

        .sa-header {
            display: flex;
            align-items: center;
            gap: 0.6rem;
            padding: 0.75rem 1.1rem 0;
            margin-bottom: 0.1rem;
        }

        .sa-header__icon {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 2rem;
            height: 2rem;
            border-radius: 0.5rem;
            background: #eff6ff;
            color: #2563eb;
            flex-shrink: 0;
        }

        .sa-header__title {
            margin: 0;
            font-size: 1rem;
            font-weight: 700;
            color: #0f172a;
            letter-spacing: 0.01em;
        }

        .sa-header__sub {
            margin: 0;
            font-size: 0.75rem;
            color: #64748b;
        }

        .sa-btn:hover { background: #1d4ed8; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="sa-header">
            <div class="sa-header__icon">
                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><line x1="19" y1="8" x2="19" y2="14"/><line x1="22" y1="11" x2="16" y2="11"/>
                </svg>
            </div>
            <div>
                <h2 class="sa-header__title">新增学生</h2>
                <p class="sa-header__sub">初始密码 12345，成绩与表现默认为 0</p>
            </div>
        </div>
        <div class="sa-form">
            <div class="sa-grid">
                <%-- 学号（只读） --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= Tsnum.ClientID %>">学号</label>
                    <asp:TextBox ID="Tsnum" runat="server" ReadOnly="True" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 姓名 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= Tsname.ClientID %>">姓名</label>
                    <asp:TextBox ID="Tsname" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 入学年份 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= DDLyear.ClientID %>">入学年份</label>
                    <asp:DropDownList ID="DDLyear" runat="server" CssClass="sa-select"></asp:DropDownList>
                </div>
                <%-- 性别 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= DDLsex.ClientID %>">性别</label>
                    <asp:DropDownList ID="DDLsex" runat="server" CssClass="sa-select"></asp:DropDownList>
                </div>
                <%-- 年级 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= DDLgrade.ClientID %>">年级</label>
                    <asp:DropDownList ID="DDLgrade" runat="server" CssClass="sa-select"></asp:DropDownList>
                </div>
                <%-- 班级 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= DDLclass.ClientID %>">班级</label>
                    <asp:DropDownList ID="DDLclass" runat="server" CssClass="sa-select"></asp:DropDownList>
                </div>
                <%-- 班主任 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= Tsheadtheacher.ClientID %>">班主任</label>
                    <asp:TextBox ID="Tsheadtheacher" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 授课教师 --%>
                <div class="sa-f sa-f--3">
                    <label class="sa-label" for="<%= Tsparents.ClientID %>">授课教师</label>
                    <asp:TextBox ID="Tsparents" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 学校电话 --%>
                <div class="sa-f sa-f--6">
                    <label class="sa-label" for="<%= Tsphone.ClientID %>">学校电话</label>
                    <asp:TextBox ID="Tsphone" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 学校地址 --%>
                <div class="sa-f sa-f--6">
                    <label class="sa-label" for="<%= Tsaddress.ClientID %>">学校地址</label>
                    <asp:TextBox ID="Tsaddress" runat="server" CssClass="sa-input"></asp:TextBox>
                </div>
                <%-- 隐藏的只读字段，保持后端逻辑不变 --%>
                <asp:TextBox ID="Tspwd" runat="server" ReadOnly="True" style="display:none">12345</asp:TextBox>
                <asp:TextBox ID="Tsattitude" runat="server" ReadOnly="True" style="display:none">0</asp:TextBox>
                <asp:TextBox ID="Tsscore" runat="server" ReadOnly="True" style="display:none">0</asp:TextBox>
            </div>

            <div class="sa-footer">
                <span class="sa-msg"><asp:Label ID="Labelmsg" runat="server"></asp:Label></span>
                <asp:Button ID="Btnadd" runat="server" OnClick="Btnadd_Click" Text="添加学生" CssClass="sa-btn" />
            </div>
        </div>
    </form>
</body>
</html>
