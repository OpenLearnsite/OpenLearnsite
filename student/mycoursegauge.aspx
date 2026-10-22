<%@ Page Title="我的评价" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mycoursegauge.aspx.cs" Inherits="Student_mycoursegauge" ResponseEncoding="utf-8" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" Runat="Server">
    <link href="../css/theme/student/gauge-mine.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <div class="gm-wrap">
        <asp:Literal ID="LitBody" runat="server" />
    </div>
</asp:Content>
