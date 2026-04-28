<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master"  StylesheetTheme="Teacher"  AutoEventWireup="true" CodeFile="softview.aspx.cs" Inherits="Teacher_softview" ResponseEncoding="utf-8" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
    <link href="../App_Themes/Teacher/admin-form.css" rel="stylesheet" />
    <style>
        .softview-info-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            padding: 12px 16px;
            margin: 0 auto;
            border-bottom: 1px dashed #ccc;
            background: linear-gradient(180deg, #f8fafc 0%, #f1f5f9 100%);
            border-radius: 8px;
        }
        .softview-info {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            align-items: center;
        }
        .softview-info-item {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            font-size: 13px;
            color: #334155;
        }
        .softview-label {
            color: #64748b;
            font-weight: 600;
        }
        .softview-actions {
            display: flex;
            gap: 10px;
        }
        .softview-download {
            text-align: center;
            padding: 20px;
        }
        .softview-download-btn {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 12px 24px;
            border: 1px dashed #7DBF80;
            border-radius: 8px;
            background: #E2F3E3;
            color: #166534;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            cursor: pointer;
            transition: all 0.2s ease;
        }
        .softview-download-btn:hover {
            background: #d1f0d8;
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(125, 191, 128, 0.3);
        }
        .softview-download-link {
            display: block;
            margin-top: 12px;
            padding: 12px 24px;
            background: #22c55e;
            color: #fff;
            border-radius: 8px;
            font-weight: 600;
            text-decoration: none;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <div class="left">
        <br />
        <asp:Label ID="Labeltitle" runat="server" 
        CssClass="textcenter" style="width:100% !important; display:block; Height:24px; BackColor:#E0E7FE; BorderColor:#CAD6FD; BorderStyle:Solid; BorderWidth:1px; text-align:center; line-height:24px;"></asp:Label>
        <br />
        <div class="softview-info-bar">
            <div class="softview-info">
                <span class="softview-info-item"><span class="softview-label">资源：</span><asp:Label ID="Labelclass" runat="server" SkinID="LabelFileShow"></asp:Label></span>
                <span class="softview-info-item"><span class="softview-label">格式：</span><asp:Image ID="ImageType" runat="server" /><asp:Label ID="Labelfiletype" runat="server"></asp:Label></span>
                <span class="softview-info-item"><span class="softview-label">下载：</span><asp:Label ID="Labelhit" runat="server"></asp:Label></span>
                <span class="softview-info-item"><span class="softview-label">更新：</span><asp:Label ID="Labeldate" runat="server"></asp:Label></span>
                <span class="softview-info-item"><span class="softview-label">学分：</span><asp:Label ID="Labelopen" runat="server"></asp:Label></span>
            </div>
            <div class="softview-actions">
                <asp:Button ID="BtnEdit" runat="server" Text="编辑内容" ToolTip="点击修改"
                    OnClick="BtnEdit_Click" CssClass="admin-form-btn admin-form-btn--primary" />
                <asp:Button ID="BtnReturnSmall" runat="server" Text="返回列表" ToolTip="返回"
                    OnClick="BtnReturnSmall_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
            </div>
        </div>
        <br />
        <center>
            <div >
                <br />
                <div style="padding: 2px; margin: auto; text-align: left; line-height: 18px; width: 780px;" >
                    <asp:Literal ID="Labelcontent" runat="server"></asp:Literal>
                </div>
                <br />
            </div>
        </center>
        <br />
        <div class="softview-download">
            <asp:LinkButton ID="LBtnfile" runat="server" 
                OnClick="LBtnfile_Click" Font-Underline="False" 
                CssClass="softview-download-btn">
                <asp:Image ID="ImageDown" runat="server" ImageUrl="~/images/down1.gif" />
                <span>点击下载</span>
            </asp:LinkButton>
            <asp:HyperLink ID="HLurl" runat="server" Visible="false" CssClass="softview-download-link"></asp:HyperLink>
        </div>
    </div>
</asp:Content>
