<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TimeSlotManagement.aspx.cs" Inherits="kcb_TimeSlotManagement" MasterPageFile="~/teacher/Teach.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style type="text/css">
        .container {
            width: 95%;
            max-width: 1000px;
            margin: 0 auto;
            background: white;
            padding: 5px 20px 20px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        h2 {
            color: #333;
            text-align: center;
            margin: 0 0 10px;
            padding: 0 0 5px;
            border-bottom: 1px solid #eee;
        }
        .grid-view {
            width: auto;
            margin: 20px auto;
            font-size: 16px;
            border-collapse: separate;
            border-spacing: 0;
        }
        .grid-view th {
            background-color: #9EA9B1;
            color: #111111;
            padding: 12px 15px;
            text-align: center;
            font-weight: bold;
            white-space: nowrap;
        }
        .grid-view td {
            padding: 10px 15px;
            border: 1px solid #ddd;
            text-align: center;
            vertical-align: middle;
        }
        .grid-view tr:nth-child(even) {
            background-color: #f9f9f9;
        }
        .grid-view tr:hover {
            background-color: #f1f1f1;
        }
        .form-group {
            margin: 10px 0;
            text-align: center;
        }
        .btn {
            padding: 8px 16px;
            margin: 0 5px;
            background-color: #E6E6E6;
            color: #333333;
            border: 1px solid #D4D4D4;
            border-radius: 4px;
            cursor: pointer;
            font-family: Arial;
            font-size: 11pt;
            width: auto;
            height: 40px;
            text-align: center;
        }
        .btn:hover {
            background-color: #D4D4D4;
        }
        .message {
            padding: 10px;
            margin: 10px 0;
            border-radius: 4px;
            text-align: center;
        }
        .success {
            background-color: #dff0d8;
            color: #3c763d;
        }
        .error {
            background-color: #f2dede;
            color: #a94442;
        }
    </style>
        <div style="width: 90%; margin: 0 auto;">
            <h2 style="text-align: center">上课时间修改</h2>
            <div class="form-group">
                <span style="font-weight:bold;">作息表：</span>
                <asp:DropDownList ID="ddlProfile" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProfile_SelectedIndexChanged" style="padding:4px;font-size:11pt;"></asp:DropDownList>
                <span id="profileRange" runat="server" style="margin-left:10px;color:#555;"></span>
            </div>
            <div class="form-group">
                <asp:Button ID="btnAdd" runat="server" Text="添加节次" OnClick="btnAdd_Click" CssClass="btn" />
                <asp:Button ID="btnBack" runat="server" Text="返回" OnClick="btnBack_Click" CssClass="btn" />
            </div>
            <div class="form-group" style="color:#888;font-size:12px;">说明：学段与年级区间由管理员在「系统设置 - 作息学段」中维护；这里只修改各学段每节课的时间。</div>
            <asp:GridView ID="gvTimeSlots" runat="server" AutoGenerateColumns="false" 
                DataKeyNames="SlotID" 
                CssClass="grid-view" OnRowEditing="gvTimeSlots_RowEditing" 
                OnRowUpdating="gvTimeSlots_RowUpdating" OnRowCancelingEdit="gvTimeSlots_RowCancelingEdit"
                OnRowDeleting="gvTimeSlots_RowDeleting" 
                onselectedindexchanged="gvTimeSlots_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="SlotID" HeaderText="序号" ReadOnly="true" />
                    <asp:BoundField DataField="SlotName" HeaderText="节次" />
                    <asp:BoundField DataField="StartTime" HeaderText="开始时间" />
                    <asp:BoundField DataField="EndTime" HeaderText="结束时间" />
                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
                </Columns>
            </asp:GridView>
            <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false"></asp:Label>
        </div>
</asp:Content>