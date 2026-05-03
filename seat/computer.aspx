<%@ Page Language="C#" ResponseEncoding="utf-8" AutoEventWireup="true" CodeFile="computer.aspx.cs" Inherits="Seat_computer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>机房电脑布置图</title>
    <script src="../js/jquery-1.8.2.min.js" type="text/javascript"></script>
    <script src="../js/jquery-ui-1.8.24.custom.min.js" type="text/javascript"></script>
    <script src="../js/jquery.cookie.js" type="text/javascript"></script>
    <link href="../js/computer.css" rel="stylesheet" type="text/css" />
    <script src="../js/seatsave.js" type="text/javascript"></script>
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
    <style type="text/css">
        body { background: linear-gradient(160deg, #f0f4ff 0%, #e8f0fe 100%); min-height: 100vh; }
        .cp-wrap { max-width: 860px; margin: 0 auto; padding: 24px 16px; }
        .cp-hero {
            border-radius: 1rem; padding: 18px 24px;
            background: linear-gradient(135deg, #eff6ff 0%, #dbeafe 100%);
            color: #1e3a8a; border: 1px solid #bfdbfe;
            box-shadow: 0 4px 16px rgba(37,99,235,.08); margin-bottom: 16px;
        }
        .cp-hero h1 { margin: 0; font-size: 20px; font-weight: 800; }
        .cp-card {
            border-radius: 1rem; border: 1px solid #dbe6f5;
            background: rgba(255,255,255,.97);
            box-shadow: 0 8px 24px rgba(15,23,42,.06); overflow: hidden; margin-bottom: 16px;
        }
        .cp-toolbar {
            display: flex; flex-wrap: wrap; align-items: center; gap: 8px;
            padding: 14px 18px; background: #f8fafc; border-bottom: 1px solid #e2e8f0;
        }
        .cp-toolbar select, .cp-toolbar input[type=text] {
            height: 36px; padding: 0 10px; border: 1px solid #cbd5e1;
            border-radius: 0.5rem; background: #fff; font-size: 13px; color: #0f172a;
        }
        .cp-toolbar select:focus, .cp-toolbar input[type=text]:focus {
            outline: none; border-color: #60a5fa; box-shadow: 0 0 0 3px rgba(96,165,250,.18);
        }
        .cp-btn {
            display: inline-flex; align-items: center; height: 36px; padding: 0 16px;
            border: 0; border-radius: 0.5rem; font-size: 13px; font-weight: 700;
            cursor: pointer; transition: transform .15s;
        }
        .cp-btn-primary { background: linear-gradient(135deg,#2563eb,#1d4ed8); color: #fff; box-shadow: 0 4px 10px rgba(37,99,235,.2); }
        .cp-btn-primary:hover { transform: translateY(-1px); }
        .cp-btn-ghost {
            background: #eff6ff; color: #1d4ed8; border: 1px solid #bfdbfe;
        }
        .cp-btn-ghost:hover { background: #dbeafe; transform: translateY(-1px); }
        .cp-label { font-size: 13px; color: #475569; font-weight: 600; white-space: nowrap; }
        .cp-msg { font-size: 13px; font-weight: 700; min-width: 160px; }
        .cp-stage { padding: 12px 18px 8px; }
        .cp-footer {
            display: flex; justify-content: center; gap: 12px;
            padding: 10px 18px 14px; border-top: 1px solid #f1f5f9;
        }
        /* 覆盖旧 CSS 中的机房画布样式 */
        .floor { position: static; }
        .house { width: auto; }
        .sortablediv {
            margin: 0 auto; border-radius: 0.5rem;
            border: 2px dashed #bfdbfe; background-color: #f0f7ff;
            background-image: none;
        }
        .computer {
            background-image: none; background-color: #dbeafe;
            border: 1px solid #93c5fd; border-radius: 6px;
            color: #1e40af; font-size: 11px; font-weight: 700;
            line-height: 38px; transition: background-color .15s;
        }
        .computer:hover { background-color: #bfdbfe; }
        /* 单选按钮行内显示 */
        .cp-radio { display: inline-flex; align-items: center; gap: 4px; font-size: 13px; color: #334155; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="cp-wrap">

        <div class="cp-hero">
            <h1>机房电脑布置图</h1>
        </div>

        <div class="cp-card">
            <div class="cp-toolbar">
                <span class="cp-label">列数</span>
                <asp:DropDownList runat="server" ID="ddll" style="width:56px;">
                    <asp:ListItem>3</asp:ListItem>
                    <asp:ListItem>4</asp:ListItem>
                    <asp:ListItem>5</asp:ListItem>
                    <asp:ListItem Selected="True">6</asp:ListItem>
                    <asp:ListItem>7</asp:ListItem>
                    <asp:ListItem>8</asp:ListItem>
                    <asp:ListItem>9</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                </asp:DropDownList>
                <span class="cp-label">总数</span>
                <asp:TextBox ID="TextBoxall" runat="server" style="width:48px;">30</asp:TextBox>
                <asp:RadioButtonList ID="RadioBtnSelect" runat="server" RepeatDirection="Horizontal"
                    RepeatLayout="Flow" ToolTip="电脑编号次序按纵向或横向" CssClass="cp-radio">
                    <asp:ListItem Selected="True" Value="0">纵向</asp:ListItem>
                    <asp:ListItem Value="1">横向</asp:ListItem>
                </asp:RadioButtonList>
                <asp:Button ID="Buttoninit" runat="server" OnClick="Buttoninit_Click"
                    Text="初始化" CssClass="cp-btn cp-btn-primary" />
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(vturn);return false" title="垂直翻转">垂直翻转</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(hturn);return false" title="水平翻转">水平翻转</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(save);return false" title="临时保存">保存</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(reshow);return false" title="恢复上次保存">恢复</button>
                <button type="button" class="cp-btn cp-btn-primary" onclick="$(uploadseat);return false" title="提交到数据库">提交</button>
                <label id="msg" class="cp-msg"></label>
            </div>

            <div class="cp-stage">
                <div id="sortable" class="sortablediv">
                    <asp:Literal ID="myhouse" runat="server">
                    <div></div>
                    </asp:Literal>
                </div>
            </div>

            <div class="cp-footer">
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(lefttoleft);return false">← 左移</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(lefttoright);return false">右移 →</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(toptotop);return false">↑ 上移</button>
                <button type="button" class="cp-btn cp-btn-ghost" onclick="$(toptodown);return false">下移 ↓</button>
            </div>
        </div>

    </div>
    <div id="showMessage" style="display: none;"></div>
    <script type="text/javascript">
        window.__computerConfig = {
            getHid: "<%=getHid() %>",
            this_firstshow: "<%=this.firstshow %>"
        };
    </script>
    <script type="text/javascript" src="../js/computer.js"></script>
    </form>
</body>
</html>
