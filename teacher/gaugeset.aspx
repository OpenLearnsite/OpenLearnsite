<%@ Page Title="课堂评价设置" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="gaugeset.aspx.cs" Inherits="Teacher_gaugeset" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/gauge-set.css" />

    <div class="gs2-wrap">
        <div class="gs2-hero">
            <div>
                <div class="gs2-eye">Evaluation Settings</div>
                <h2>课堂评价设置</h2>
                <div class="gs2-sub">
                    这里定两件事：<b>素养维度轴</b>（雷达图画哪几个边）和<b>默认评价条目</b>
                    （新建学案的整课评价预填什么）。改动只影响<b>以后新建</b>的评价配置，已配好的学案不受影响。
                </div>
            </div>
            <div class="gs2-acts">
                <asp:Button ID="BtnSaveTop" runat="server" Text="保存设置" CssClass="gs2-hbtn" OnClick="BtnSave_Click" />
            </div>
        </div>

        <asp:Literal ID="LitMsg" runat="server" />

        <div class="gs2-card">
            <h3>① 素养维度轴</h3>
            <p class="gs2-desc">
                勾选要参与雷达图的维度，<b>勾几个就画几边形</b>。顺序 = 雷达图从正上方开始顺时针。
                维度是解析条目文本里行首的方括号得来的，所以<b>轴清单要和条目文本对得上</b> ——
                勾了某个轴却没有任何条目标到它，那条轴就会显示「数据不足」。
            </p>
            <div class="gs2-axes">
                <asp:Repeater ID="RepAxes" runat="server" OnItemDataBound="RepAxes_ItemDataBound">
                    <ItemTemplate>
                        <div class="gs2-ax">
                            <asp:CheckBox ID="CbAxis" runat="server" CssClass="gs2-cb" />
                            <asp:Literal ID="LitTag" runat="server"></asp:Literal>
                            <asp:Literal ID="LitDesc" runat="server"></asp:Literal>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="gs2-block">
                <label class="gs2-label">再添加自定义维度（每行一个，最多 10 个字；会追加在勾选项后面）</label>
                <asp:TextBox ID="TxtCustomAxes" runat="server" TextMode="MultiLine" Rows="2" CssClass="gs2-ta"></asp:TextBox>
            </div>
            <div class="gs2-tips">
                内置那 6 条自评条目是按<b>「学习态度 / 小组参与程度 / 知识掌握 / 技能熟练 / 认知发展 / 信息社会责任」</b>
                写的，所以默认勾的就是这六个。想换成<b>四大核心素养</b>，就把勾选换成
                「信息意识 / 计算思维 / 数字化学习与创新 / 信息社会责任」，
                并把下面的条目文本改成对应的措辞 —— 两件事要一起改。
            </div>
        </div>

        <div class="gs2-card">
            <h3>② 默认自评条目</h3>
            <p class="gs2-desc">
                新建整课评价时预填这些条目。<b>左边选维度、右边写内容</b>；保存后写进学案的是
                <code>【维度】内容</code> 这种形式（学生端看不到方括号）。留空的行会被丢掉。
            </p>
            <div class="gs2-list">
                <asp:Repeater ID="RepSelf" runat="server" OnItemDataBound="RepItem_ItemDataBound">
                    <ItemTemplate>
                        <div class="gs2-item">
                            <asp:Label ID="LblNo" runat="server" CssClass="gs2-no"></asp:Label>
                            <asp:DropDownList ID="DDLDim" runat="server" CssClass="gs2-sel"></asp:DropDownList>
                            <asp:TextBox ID="TxtItem" runat="server" CssClass="gs2-in"></asp:TextBox>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="gs2-card">
            <h3>③ 默认组内互评条目</h3>
            <p class="gs2-desc">
                组内互评的条目通常只有 3 条左右。这里留空的话，学生端互评会沿用自评条目。
            </p>
            <div class="gs2-list">
                <asp:Repeater ID="RepPeer" runat="server" OnItemDataBound="RepItem_ItemDataBound">
                    <ItemTemplate>
                        <div class="gs2-item">
                            <asp:Label ID="LblNo" runat="server" CssClass="gs2-no"></asp:Label>
                            <asp:DropDownList ID="DDLDim" runat="server" CssClass="gs2-sel"></asp:DropDownList>
                            <asp:TextBox ID="TxtItem" runat="server" CssClass="gs2-in"></asp:TextBox>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="gs2-foot">
            <asp:Button ID="BtnSave" runat="server" Text="保存设置" CssClass="gs2-btn" OnClick="BtnSave_Click" />
            <asp:Button ID="BtnReset" runat="server" Text="恢复内置默认" CssClass="gs2-btn ghost" OnClick="BtnReset_Click" />
            <span class="gs2-foot-note">保存后立即生效；新建学案时按这里的值预填。计分规则在「学期汇总中心 → 计分设置」里改。</span>
        </div>
    </div>
</asp:Content>
