<%@ Page Language="C#" AutoEventWireup="true" CodeFile="chat.aspx.cs" Inherits="student_chat" ResponseEncoding="utf-8" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>小组讨论</title>
    <meta charset="UTF-8">
    <link rel="stylesheet" type="text/css" href="../code/imgchat/chat.css" />
    <script type="text/javascript" src="../code/jquery.min.js"></script>
    <script type="text/javascript" src="../code/imgchat/fcup.min.js"></script>
    <script type="text/javascript" src="../code/imgchat/jquery.lineProgressbar.js"></script>
    <link rel="stylesheet" type="text/css" href="../code/imgchat/jquery.lineProgressbar.css" />
    
    <!-- 带版本号，避免浏览器继续使用旧的缓存副本（该文件只有本页引用） -->
    <link rel="stylesheet" type="text/css" href="../css/theme/student/chat.css?ver=20260921" />
</head>
<body>
    <div class="imgBox"></div>
    <div class="content">
        <div class="chatBox">

            <!-- ── Left: chat area ── -->
            <div class="chatLeft">
                <div class="chat01">
                    <div class="chat01_title">
                        <ul class="talkTo">
                            <li><a href="javascript:;">小组讨论 &nbsp;·&nbsp; <%=Sname %></a></li>
                        </ul>
                    </div>
                    <div class="chat01_content">
                        <div id="chatStatusBar" class="chat-status chat-status--connecting" data-mode="<%=ChatTransportMode %>">
                            <span id="chatStatusMode" class="chat-status__mode"><%= ChatTransportMode == "polling" ? "兼容模式 · HTTPS 轮询" : "实时模式 · WebSocket" %></span>
                            <span id="chatStatusText" class="chat-status__text"><%=ChatInitialStatusText %></span>
                        </div>
                        <div class="message_box mes" style="display:block;"></div>
                    </div>
                </div>

                <div class="chat02">
                    <div class="chat02_title">
                        <a class="chat02_title_btn ctb01"  href="javascript:;" title="常用表情"></a>
                        <a class="chat02_title_btn ctb011" href="javascript:;" title="表情符号"></a>
                        <a class="chat02_title_btn ctb02" id="upphoto" title="发送图片附件"></a>
                        <a class="chat02_title_t" id="chatrecord" title="聊天记录"></a>

                        <div class="wl_faces_box" title="选择表情">
                            <div class="wl_faces_content">
                                <div class="title">
                                    <ul>
                                        <li class="title_name">常用表情</li>
                                        <li class="wl_faces_close"><span>&nbsp;</span></li>
                                    </ul>
                                </div>
                                <div class="wl_faces_main">
                                    <ul>
                                        <asp:Repeater ID="Rpemo" runat="server">
                                            <ItemTemplate>
                                            <li><a href="javascript:;"><img src='<%# Eval("Emo") %>' /></a></li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ul>
                                </div>
                            </div>
                            <div class="wlf_icon"></div>
                        </div>

                        <div class="wl_emo_box">
                            <div class="wl_emo_content">
                                <div class="title">
                                    <ul><li class="title_name">表情符号</li></ul>
                                </div>
                                <div class="wl_emo_main" title="双击添加"></div>
                            </div>
                            <div class="wlf_emo"></div>
                        </div>
                    </div>

                    <div class="chat02_content">
                        <div class="textarea" name="chatword" contenteditable="true"></div>
                    </div>

                    <div class="chat02_bar">
                        <ul>
                            <li><div id="progress"></div></li>
                            <li><button>发送</button></li>
                        </ul>
                    </div>
                    <audio id="audio" hidden="true"></audio>
                </div>
            </div>

            <!-- ── Right: members + files ── -->
            <div class="chatRight">
                <div class="chat03">
                    <div class="chat03_title">
                        <label class="chat03_title_t"><%=Sgtitle %></label>
                    </div>
                    <div class="chat03_content">
                        <ul>
                            <asp:Repeater ID="Rpteam" runat="server">
                                <ItemTemplate>
                                <li id="<%# Eval("Snum") %>">
                                    <label class="offline"></label>
                                    <a href="javascript:;"><img class="offline" src='<%# Eval("Avatar") %>'></a>
                                    <a href="javascript:;" class="chat03_name"><%# Eval("Sname") %></a>
                                </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </div>

                <div class="chat03">
                    <div class="chat03_title">
                        <label class="chat03_title_f">附件管理</label>
                    </div>
                    <div class="chat03_file">
                        <ul>
                            <asp:Repeater ID="Rpfile" runat="server">
                                <ItemTemplate>
                                <li>
                                    <a href="javascript:;"><img src='<%# Eval("ftype") %>'></a>
                                    <a href='<%# Eval("furl") %>' target='_blank'><%# Eval("fname") %></a>
                                </li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>
                </div>
            </div>

        </div>
    </div>

    
    <script type="text/javascript" src="../code/imgchat/chat.js?v=20260921"></script>
    <script type="text/javascript">
        window.__chatConfig = {
            head: "<%=Head %>",
            sname: "<%=Sname %>",
            snum: "<%=Snum %>",
            sgtitle: "<%=Sgtitle %>",
            sgroup: "<%=ChatScope %>",
            history: "<%=History %>",
            serverIp: "<%=serverIp %>",
            transportMode: "<%=ChatTransportMode %>",
            pollUrl: "<%=ChatPollUrl %>",
            pollIntervalMs: <%=ChatPollIntervalMs %>,
            websocketUrl: "<%=ChatWebSocketUrl %>",
            transportHint: "<%=ChatTransportHint %>",
            initialStatus: "<%=ChatInitialStatusText %>",
            historyIndex: <%=ChatHistoryIndex %>
        };
    </script>
    <script type="text/javascript" src="../js/chat.js"></script>
</body>
</html>
