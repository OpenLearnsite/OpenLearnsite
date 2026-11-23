<%@ Page Title="讯飞 AI 设置" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="xfyun.aspx.cs" Inherits="Teacher_xfyun" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .xfyun-page { padding: 24px 28px; max-width: 860px; }
        .xfyun-head { margin-bottom: 8px; font-size: 20px; font-weight: bold; color: #1f2937; }
        .xfyun-sub { margin-bottom: 20px; font-size: 13px; line-height: 1.9; color: #6b7280; }
        .xfyun-card { margin-bottom: 18px; padding: 18px 20px; background: #f8f9fa; border-radius: 8px; }
        .xfyun-card__title { margin-bottom: 12px; font-size: 15px; font-weight: bold; color: #374151; }
        .xfyun-row { display: flex; align-items: center; margin-bottom: 10px; }
        .xfyun-row > span { width: 110px; flex: none; font-size: 13px; color: #4b5563; }
        .xfyun-row input { flex: 1; max-width: 460px; padding: 7px 10px; font-size: 13px; border: 1px solid #d1d5db; border-radius: 4px; }
        .xfyun-tip { margin-top: 6px; font-size: 12px; color: #9ca3af; }
        .xfyun-actions { margin-top: 20px; }
        .xfyun-btn { padding: 9px 22px; border: none; border-radius: 4px; font-size: 14px; cursor: pointer; }
        .xfyun-btn--save { background: #2563eb; color: #fff; }
        .xfyun-btn--save:hover { background: #1d4ed8; }
        .xfyun-btn--clear { margin-left: 10px; background: #e5e7eb; color: #374151; }
        .xfyun-msg { margin-top: 12px; font-size: 13px; color: #dc2626; }
        .xfyun-msg.ok { color: #16a34a; }
        .xfyun-warn { padding: 10px 14px; margin-bottom: 16px; font-size: 13px; line-height: 1.8; color: #92400e; background: #fef3c7; border-radius: 6px; }
    </style>

    <div class="xfyun-page">
        <div class="xfyun-head">讯飞 AI 技能设置</div>
        <div class="xfyun-sub">
            这里填写的凭据按<b>你的教师账号</b>保存。学生进入你的「硬件模拟」学案时，
            语音识别 / 语音合成 / 人脸 / 文字 / 物体识别等 AI 积木会自动使用这套凭据，
            学生端不再显示填写入口。<br>
            讯飞按「应用 × 接口能力」分配不同 APIKey，因此分三组填写；
            只用到部分能力时，其余组可以留空。
        </div>

        <asp:Panel ID="PanelWarn" runat="server" Visible="false" CssClass="xfyun-warn"></asp:Panel>

        <div class="xfyun-card">
            <div class="xfyun-card__title">应用信息</div>
            <div class="xfyun-row"><span>APPID</span><asp:TextBox ID="TxtAppId" runat="server" MaxLength="64"></asp:TextBox></div>
            <div class="xfyun-tip">在讯飞开放平台控制台「我的应用」里查看。</div>
        </div>

        <div class="xfyun-card">
            <div class="xfyun-card__title">语音与身份（语音听写、语音合成、人脸检测与比对、拍照速算）</div>
            <div class="xfyun-row"><span>APIKey</span><asp:TextBox ID="TxtSpeechKey" runat="server" MaxLength="128"></asp:TextBox></div>
            <div class="xfyun-row"><span>APISecret</span><asp:TextBox ID="TxtSpeechSecret" runat="server" MaxLength="128"></asp:TextBox></div>
        </div>

        <div class="xfyun-card">
            <div class="xfyun-card__title">文字识别（印刷文字、手写文字）</div>
            <div class="xfyun-row"><span>APIKey</span><asp:TextBox ID="TxtTextKey" runat="server" MaxLength="128"></asp:TextBox></div>
            <div class="xfyun-row"><span>APISecret</span><asp:TextBox ID="TxtTextSecret" runat="server" MaxLength="128"></asp:TextBox></div>
        </div>

        <div class="xfyun-card">
            <div class="xfyun-card__title">图像识别（物体识别、场景识别）</div>
            <div class="xfyun-row"><span>APIKey</span><asp:TextBox ID="TxtImageKey" runat="server" MaxLength="128"></asp:TextBox></div>
            <div class="xfyun-row"><span>APISecret</span><asp:TextBox ID="TxtImageSecret" runat="server" MaxLength="128"></asp:TextBox></div>
        </div>

        <div class="xfyun-actions">
            <asp:Button ID="BtnSave" runat="server" CssClass="xfyun-btn xfyun-btn--save" Text="保存" OnClick="BtnSave_Click" />
            <asp:Button ID="BtnClear" runat="server" CssClass="xfyun-btn xfyun-btn--clear" Text="清空" OnClick="BtnClear_Click" OnClientClick="return confirm('确定清空本账号的讯飞凭据吗？');" />
        </div>
        <asp:Label ID="Labelmsg" runat="server" CssClass="xfyun-msg"></asp:Label>
    </div>
</asp:Content>
