<%@ Page Title="" Language="C#" ResponseEncoding="utf-8" EnableEventValidation = "false" StylesheetTheme="Teacher" AutoEventWireup="true"
    CodeFile="coursetotal.aspx.cs" Inherits="Teacher_coursetotal" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title></title>

    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div style="text-align: center;">        
            <asp:Label ID="LabelGradeClass" runat="server" Font-Bold="True" Font-Size="12pt"></asp:Label>
            <asp:DropDownList ID="DDLCid" runat="server" Font-Names="Arial"  AutoPostBack="True" 
              onselectedindexchanged="DDLCid_SelectedIndexChanged">
          </asp:DropDownList>
            <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="12pt">学习汇总</asp:Label>
            <br />
            <div style="margin: auto; text-align: center">
            <center>
                <asp:DataList ID="DataList1" runat="server" RepeatColumns="6" 
                    RepeatDirection="Horizontal"  CellPadding="3" 
                    onitemdatabound="DataList1_ItemDataBound">
                    <ItemTemplate>
                    <div style="border: 1px solid #E3E3E3; margin: auto; padding: 2px; width: 120px; font-size: 11pt; background-color: #E7F2FE; text-align: left; font-family: Arial;">
                        <asp:Label ID="LabelName" runat="server" Text='<%# Eval("Sgtitle") %>'  ForeColor="#0033CC" Font-Bold="True"></asp:Label>
                        <br />&nbsp;总分：<asp:Label ID="LabelGroup" runat="server" Text='<%# Eval("Sgscore") %>'></asp:Label>                        
                        <br />&nbsp;平均：<asp:Label ID="LabelAvg" runat="server" Text='<%# Eval("Svscore") %>'></asp:Label>                        
                        <br />&nbsp;合作：<asp:Label ID="LabelCooperation" runat="server" Text='<%# Eval("Sgwork") %>'></asp:Label>
                        <br />&nbsp;表现：<asp:Label ID="Labelattitude" runat="server" Text='<%# Eval("Sgattitude") %>'></asp:Label>                        
                        </div>
                    </ItemTemplate>
                </asp:DataList>
        <asp:RadioButtonList ID="RBsortGroup" runat="server" AutoPostBack="True" 
             onselectedindexchanged="RBsortGroup_SelectedIndexChanged" 
            RepeatDirection="Horizontal" RepeatLayout="Flow">
            <Items>
                <asp:ListItem Value="0" Selected="True">默认排序</asp:ListItem>
                <asp:ListItem Value="1">总分排序</asp:ListItem>
                <asp:ListItem Value="2">均分排序</asp:ListItem>
                <asp:ListItem Value="3">合作排序</asp:ListItem>
                <asp:ListItem Value="4">表现排序</asp:ListItem>
            </Items>
        </asp:RadioButtonList>
                <br />
                <asp:GridView ID="GridViewclass" runat="server" OnRowDataBound="GridViewclass_RowDataBound"
                    TabIndex="1" CellPadding="3" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None"
                    BorderWidth="1px" Font-Names="Arial"  HorizontalAlign="Center"
                    EnableModelValidation="True">
                    <RowStyle ForeColor="#000066" />
                    <Columns>
                        <asp:BoundField HeaderText="序号">
                            <ItemStyle Width="40px" />
                        </asp:BoundField>
                    </Columns>
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#305E9C" Font-Bold="True" ForeColor="White" />
                </asp:GridView>
                <br />
        <asp:RadioButtonList ID="RBsort" runat="server" AutoPostBack="True" 
             onselectedindexchanged="RBsort_SelectedIndexChanged" 
            RepeatDirection="Horizontal" RepeatLayout="Flow">
            <Items>
            <asp:ListItem Value="学号" Selected="True">学号排序</asp:ListItem>
            <asp:ListItem Value="汇总">汇总排序</asp:ListItem>
            </Items>
        </asp:RadioButtonList>

                &nbsp;<asp:Button ID="ImageBtnExcel" runat="server" Text="导出 Excel"
                OnClick="ImageBtnExcel_Click" ToolTip="将汇总表导出为Excel格式" CssClass="px-4 py-2 text-white rounded shadow-md border-0"
                style="height:38px; padding:0 18px; border-radius:10px; background:#059669; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; display:inline-flex; align-items:center; gap:6px; box-shadow:0 4px 10px rgba(5,150,105,0.25);"
                onmouseover="this.style.background='#047857'" onmouseout="this.style.background='#059669'" />
&nbsp;<asp:Button ID="Btnreflash" runat="server" Text="刷新数据" OnClick="Btnreflash_Click" CssClass="px-4 py-2 text-white rounded shadow-md border-0"
                style="height:38px; padding:0 18px; border-radius:10px; background:#475569; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; display:inline-flex; align-items:center; gap:6px; box-shadow:0 4px 10px rgba(71,85,105,0.25);"
                onmouseover="this.style.background='#334155'" onmouseout="this.style.background='#475569'" />

                <br />
            </center>
            </div>
            <br />
            <asp:Button ID="Btnreturn" runat="server" Text="关闭" CssClass="text-white rounded shadow-md border-0"
                style="height:38px; padding:0 22px; border-radius:10px; background:#2563eb; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; display:inline-flex; align-items:center; gap:6px; box-shadow:0 4px 10px rgba(37,99,235,0.25);"
                onmouseover="this.style.background='#1d4ed8'" onmouseout="this.style.background='#2563eb'" />
            <br />
            <br />
            <asp:Label ID="Labelmsg" runat="server" SkinID="LabelMsgBlack"></asp:Label>
            <br />
        </div>
    </div>
    </form>
</body>
</html>
