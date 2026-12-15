<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master"
StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="pingjia.aspx.cs"
Inherits="pingjia_pingjia" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
  <div class="placehold">
    <div>
      年级<asp:DropDownList
        ID="DDLgrade"
        runat="server"
        CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
        onselectedindexchanged="DDLgrade_SelectedIndexChanged"
        AutoPostBack="True"
      >
      </asp:DropDownList>
      班级<asp:DropDownList
        ID="DDLclass"
        runat="server"
        CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
        AutoPostBack="True"
        onselectedindexchanged="DDLclass_SelectedIndexChanged"
      >
      </asp:DropDownList
      >&nbsp;第<asp:Label ID="Lbterm" runat="server"></asp:Label>
      学期&nbsp;
      <asp:Button
        ID="BtnScoresNo"
        runat="server"
        OnClick="BtnScoresNo_Click"
        Text="末评设置"
        SkinID="BtnNormal"
        ToolTip="所教班级未评作品全部设置为C，即分值6"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="BtnScores"
        runat="server"
        OnClick="BtnScore_Click"
        Text="总分折算"
        SkinID="BtnNormal"
        ToolTip="先统计总分，再得出折算总分"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="Btnape"
        runat="server"
        onclick="Btnape_Click"
        Text="期末总评"
        SkinID="BtnNormal"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="BtnExcel"
        runat="server"
        OnClick="BtnExcel_Click"
        Text="导出Excel"
        SkinID="BtnNormal"
        ToolTip="将学生评价数据以Excel表格导出"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="Btntermview"
        runat="server"
        Text="学期查询"
        OnClick="Btntermview_Click"
        SkinID="BtnNormal"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="BtnGaugeTerm"
        runat="server"
        Text="学期汇总"
        OnClick="BtnGaugeTerm_Click"
        SkinID="BtnNormal"
        ToolTip="打开课堂评价的学期汇总"
      />
      &nbsp;&nbsp;
      <asp:Button
        ID="Btnback"
        runat="server"
        Text="返回"
        OnClick="Btnback_Click"
        SkinID="BtnNormal"
      />
      <br />
      <br />
      <span style="color: red">总分计算：按「总分折算」按钮，评定计算：按「期末总评」按钮</span><br />
      <span style="font-size: 14px; font-weight: bold">总分折算设置</span
      >(各项权重,总和应为100%)<asp:Label
        ID="LabelWeightSum"
        runat="server"
        ForeColor="Blue"
        Font-Bold="true"
      ></asp:Label
      ><br />
      <span style="color: #475569; font-size: 12px"
        >说明：鼠标移到具体学生的「学分」或「总分」的单元格上，会显示该生的计算明细（鼠标变问号样式）。</span
      ><br />
      <table border="0" cellpadding="2" cellspacing="0" style="font-size: 9pt">
        <tr>
          <td align="left" style="width: 120px"><b>【作品权重组】</b></td>
          <td>
            权重：<asp:DropDownList
              ID="DDLwork"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLwork_SelectedIndexChanged"
            >
              <asp:ListItem>0</asp:ListItem>
              <asp:ListItem>10</asp:ListItem>
              <asp:ListItem>20</asp:ListItem>
              <asp:ListItem>30</asp:ListItem>
              <asp:ListItem>40</asp:ListItem>
              <asp:ListItem Selected="True">50</asp:ListItem>
              <asp:ListItem>60</asp:ListItem>
              <asp:ListItem>70</asp:ListItem>
              <asp:ListItem>80</asp:ListItem>
              <asp:ListItem>90</asp:ListItem>
              <asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% (共享此权重)
          </td>
          <td>
            <asp:CheckBox
              ID="ChkWork"
              runat="server"
              Text="作品"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkGroup"
              runat="server"
              Text="小组"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkDiscuss"
              runat="server"
              Text="讨论"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkForm"
              runat="server"
              Text="表单"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkSurvey"
              runat="server"
              Text="H5"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkWeb"
              runat="server"
              Text="网页"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkPeer"
              runat="server"
              Text="互评"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkAutonomic"
              runat="server"
              Text="自主"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkSolve"
              runat="server"
              Text="解答"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />&nbsp;
            <asp:CheckBox
              ID="ChkLearn"
              runat="server"
              Text="阅读"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />
          </td>
        </tr>
        <tr>
          <td colspan="3" style="height: 8px"></td>
        </tr>
        <tr>
          <td><b>【独立权重项】</b></td>
          <td colspan="2">
            <asp:DropDownList
              ID="DDLquiz"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLquiz_SelectedIndexChanged"
            >
              <asp:ListItem>0</asp:ListItem><asp:ListItem>5</asp:ListItem
              ><asp:ListItem>10</asp:ListItem><asp:ListItem>15</asp:ListItem
              ><asp:ListItem>20</asp:ListItem
              ><asp:ListItem Selected="True">30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 测验
            <asp:CheckBox
              ID="ChkQuiz"
              runat="server"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            /><span style="display: inline-block; width: 36px"></span>
            <asp:DropDownList
              ID="DDLidle"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLidle_SelectedIndexChanged"
            >
              <asp:ListItem Selected="True">0</asp:ListItem
              ><asp:ListItem>5</asp:ListItem><asp:ListItem>10</asp:ListItem
              ><asp:ListItem>15</asp:ListItem><asp:ListItem>20</asp:ListItem
              ><asp:ListItem>25</asp:ListItem><asp:ListItem>30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 检测
            <asp:CheckBox
              ID="ChkIdle"
              runat="server"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            /><span style="display: inline-block; width: 36px"></span>
            <asp:DropDownList
              ID="DDLattitude"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLattitude_SelectedIndexChanged"
            >
              <asp:ListItem>0</asp:ListItem><asp:ListItem>5</asp:ListItem
              ><asp:ListItem Selected="True">10</asp:ListItem
              ><asp:ListItem>15</asp:ListItem><asp:ListItem>20</asp:ListItem
              ><asp:ListItem>25</asp:ListItem><asp:ListItem>30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 表现
            <asp:CheckBox
              ID="ChkAttitude"
              runat="server"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            /><span style="display: inline-block; width: 36px"></span>
            <asp:DropDownList
              ID="DDLsignin"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLsignin_SelectedIndexChanged"
            >
              <asp:ListItem>0</asp:ListItem><asp:ListItem>5</asp:ListItem
              ><asp:ListItem Selected="True">10</asp:ListItem
              ><asp:ListItem>15</asp:ListItem><asp:ListItem>20</asp:ListItem
              ><asp:ListItem>25</asp:ListItem><asp:ListItem>30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 签到
            <asp:CheckBox
              ID="ChkSignin"
              runat="server"
              Checked="true"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            /><span style="display: inline-block; width: 36px"></span>
            <asp:DropDownList
              ID="DDLtyper"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLtyper_SelectedIndexChanged"
            >
              <asp:ListItem Selected="True">0</asp:ListItem
              ><asp:ListItem>5</asp:ListItem><asp:ListItem>10</asp:ListItem
              ><asp:ListItem>15</asp:ListItem><asp:ListItem>20</asp:ListItem
              ><asp:ListItem>25</asp:ListItem><asp:ListItem>30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 打字
            <asp:CheckBox
              ID="ChkTyping"
              runat="server"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            /><span style="display: inline-block; width: 36px"></span>
            <asp:DropDownList
              ID="DDLgame"
              runat="server"
              CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 p-2 cursor-pointer outline-none transition"
              AutoPostBack="True"
              OnSelectedIndexChanged="DDLgame_SelectedIndexChanged"
            >
              <asp:ListItem Selected="True">0</asp:ListItem
              ><asp:ListItem>5</asp:ListItem><asp:ListItem>10</asp:ListItem
              ><asp:ListItem>15</asp:ListItem><asp:ListItem>20</asp:ListItem
              ><asp:ListItem>25</asp:ListItem><asp:ListItem>30</asp:ListItem
              ><asp:ListItem>35</asp:ListItem><asp:ListItem>40</asp:ListItem
              ><asp:ListItem>45</asp:ListItem><asp:ListItem>50</asp:ListItem
              ><asp:ListItem>55</asp:ListItem><asp:ListItem>60</asp:ListItem
              ><asp:ListItem>65</asp:ListItem><asp:ListItem>70</asp:ListItem
              ><asp:ListItem>75</asp:ListItem><asp:ListItem>80</asp:ListItem
              ><asp:ListItem>85</asp:ListItem><asp:ListItem>90</asp:ListItem
              ><asp:ListItem>95</asp:ListItem
              ><asp:ListItem>100</asp:ListItem> </asp:DropDownList
            >% 游戏
            <asp:CheckBox
              ID="ChkGame2"
              runat="server"
              Checked="false"
              AutoPostBack="True"
              OnCheckedChanged="Chk_CheckedChanged"
            />
          </td>
        </tr>
      </table>
      <br />
      <br />
      期末总评每个班级的分数比重：优秀&gt;80%、良好&gt;60%、及格&gt;30%、不及格=0%<br />
      <asp:Label ID="Labelmsg" runat="server" SkinID="LabelMsgRed"></asp:Label>
    </div>
    <asp:GridView
      ID="GVStudents"
      runat="server"
      AutoGenerateColumns="False"
      DataKeyNames="Sid"
      SkinID="GVmission"
      OnRowDataBound="GVStudents_RowDataBound"
      PageSize="25"
      Width="98%"
      EnableModelValidation="True"
    >
      <Columns>
        <asp:BoundField HeaderText="编号" />
        <asp:BoundField DataField="Snum" HeaderText="学号" />
        <asp:BoundField DataField="Sgradeclass" HeaderText="班级" />
        <asp:HyperLinkField
          DataNavigateUrlFields="Snum"
          DataNavigateUrlFormatString="../teacher/studentwork.aspx?snum={0}"
          DataTextField="Sname"
          HeaderText="姓名"
          Target="_blank"
        />
        <asp:BoundField DataField="Sscore" HeaderText="作品" />
        <asp:BoundField DataField="Spscore" HeaderText="讨论" />
        <asp:BoundField DataField="Sgscore" HeaderText="小组" />
        <asp:BoundField DataField="Svscore" HeaderText="H5" />
        <asp:BoundField DataField="Squiz" HeaderText="测验" />
        <asp:BoundField DataField="Sdetect" HeaderText="检测" />
        <asp:BoundField DataField="Stxtform" HeaderText="表单" />
        <asp:BoundField DataField="Slearnscore" HeaderText="阅读" />
        <asp:BoundField DataField="Speerevalscore" HeaderText="互评" />
        <asp:BoundField DataField="Swebstudy" HeaderText="网页" />
        <asp:BoundField DataField="Sautonomic" HeaderText="自主" />
        <asp:BoundField DataField="Sidle" HeaderText="解答" />
        <asp:BoundField DataField="Stscore" HeaderText="中文" />
        <asp:BoundField DataField="Sfscore" HeaderText="英文" />
        <asp:BoundField DataField="Schinese" HeaderText="拼音" />
        <asp:BoundField DataField="Sgame" HeaderText="游戏" />
        <asp:BoundField DataField="Sattitude" HeaderText="表现" />
        <asp:BoundField DataField="Ssignin" HeaderText="签到" />
        <asp:BoundField
          DataField="SignInCount"
          HeaderText="签到天数"
          Visible="false"
        />
        <asp:BoundField
          DataField="Stenscore"
          HeaderText="打字测试"
          Visible="false"
        />
        <asp:BoundField
          DataField="Stypingskill"
          HeaderText="打字合计"
          Visible="false"
        />
        <asp:BoundField DataField="Ssumscore" HeaderText="学分" />
        <asp:BoundField DataField="Sallscore" HeaderText="总分" />
        <asp:BoundField DataField="Sape" HeaderText="评定" />
      </Columns>
    </asp:GridView>
    <br />
    <br />
  </div>
</asp:Content>
