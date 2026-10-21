<%@ Control Language="C#" AutoEventWireup="true" CodeFile="GaugeSetup.ascx.cs" Inherits="teacher_controls_GaugeSetup" %>
<%-- 环节评价配置：学生自评（默认关闭）
     由各环节创建/编辑页引用，插入到「评价标准」之后。
     自评标准可从量规库（项目模板）选择，也可直接添加单项（不写回量规库）。--%>
<link href="../css/theme/teacher/gauge-setup.css" rel="stylesheet" />

<div class="gauge-setup">
    <%= UpgradeHintHtml %>
    <div class="gauge-setup-head">
        <span class="gauge-setup-title">学生自评</span>
        <label class="gauge-setup-switch">
            <asp:CheckBox ID="CheckSelf" runat="server" onclick="gsToggle(this);" />
            <span>开启自评</span>
        </label>
        <span id="gsState" class="gauge-setup-state<%= SelfOnNow ? " is-on" : "" %>"><%= SelfOnNow ? "已开启" : "未开启" %></span>
        <span class="gauge-setup-hint">默认关闭。开启后，学生在本环节页面的右边栏提交自评。</span>
    </div>

    <div class="gauge-setup-body<%= SelfOnNow ? "" : " is-off" %>" id="gsBody">
        <div class="gauge-setup-row">
            <span class="gauge-setup-label">自评标准（项目模板）</span>
            <p class="gauge-setup-desc">从量规库中选择；也可以选「不用模板」，只用下面的自定义单项。点「选用该条量规」会把模板里的条目<b>复制</b>到下面的自定义单项（复制之后与量规库脱钩，以后再改量规库不影响本环节）。</p>
            <asp:DropDownList ID="DDLSelfGid" runat="server" CssClass="gauge-setup-select"></asp:DropDownList>
            <asp:LinkButton ID="LnkPickGauge" runat="server" CssClass="gauge-pick" Text="选用该条量规"
                CausesValidation="false" OnClick="PickGauge_Click"
                ToolTip="把这个量规里的全部条目复制到下面的自定义单项，并把「自评标准」重置为「不用模板」" />
            <asp:Literal ID="LitPickMsg" runat="server" />
        </div>

        <div class="gauge-setup-row">
            <span class="gauge-setup-label">自定义单项</span>
            <p class="gauge-setup-desc">直接添加评价项，不写入量规库。每条按「完全做到／大部分做到／需要加油」三档评；左边可以选这一条属于哪个素养维度（不选就是「未归类」—— <b>不影响学生填写与计分</b>，只是不进雷达图）。</p>
            <div class="gauge-items">
                <asp:PlaceHolder ID="PhItems" runat="server"></asp:PlaceHolder>
            </div>
            <div class="gauge-setup-actions">
                <asp:Button ID="BtnAddItem" runat="server" Text="+ 添加一项" CssClass="gauge-add-item"
                    OnClick="BtnAddItem_Click" CausesValidation="false" />
                <span class="gauge-setup-note">建议 3～6 条，写具体可观察的行为，避免「态度好」这类笼统表述。</span>
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">
    function gsToggle(cb) {
        var body = document.getElementById('gsBody');
        var st = document.getElementById('gsState');
        if (!body) { return; }
        if (cb.checked) {
            body.className = 'gauge-setup-body';
            if (st) { st.className = 'gauge-setup-state is-on'; st.innerHTML = '已开启'; }
        } else {
            body.className = 'gauge-setup-body is-off';
            if (st) { st.className = 'gauge-setup-state'; st.innerHTML = '未开启'; }
        }
    }
</script>
