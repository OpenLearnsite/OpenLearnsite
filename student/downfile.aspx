<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master"
    AutoEventWireup="true" CodeFile="downfile.aspx.cs" Inherits="Student_downfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" runat="Server">
<style>
    #student { display: flex; gap: 1.5rem; align-items: flex-start; }
    #student .left { flex: 1; min-width: 0; }
    #student .right { flex-shrink: 0; width: 200px; }

    /* 标题 */
    .txts24center {
        display: block; font-size: 1.25rem; font-weight: 700;
        color: #1e293b; text-align: center; padding: 0.5rem 0 1rem;
    }

    /* 元信息栏 */
    .df-meta {
        display: flex; flex-wrap: wrap; gap: 0.4rem 1rem;
        padding: 0.6rem 0.75rem; margin-bottom: 1rem;
        background: #f8fafc; border-radius: 0.5rem;
        border: 1px solid #e2e8f0; font-size: 0.8rem; color: #64748b;
    }
    .df-meta img { vertical-align: middle; margin: 0 2px; }

    /* 内容区 */
    .downcontent {
        line-height: 1.8; font-size: 0.95rem; color: #334155;
        word-wrap: break-word;
    }
    .downcontent img { max-width: 100% !important; height: auto !important; border-radius: 0.5rem; }

    /* 消息 */
    .txtszcenter { font-size: 0.9rem; color: #2563eb; }

    /* 右栏 */
    #student .right { text-align: center; }

    /* 下载按钮 */
    .df-download-btn {
        display: inline-block; margin: 0.5rem 0;
        padding: 0.5rem 1.2rem; border-radius: 0.5rem;
        background: #2563eb; color: #fff; font-size: 0.85rem; font-weight: 600;
        border: none; cursor: pointer; text-decoration: none;
        transition: background 0.15s;
    }
    .df-download-btn:hover { background: #1d4ed8; }

    /* 资源列表 GridView */
    #GVSoft { width: 100%; border-collapse: collapse; font-size: 0.8rem; }
    #GVSoft th { background: #eff6ff; color: #1d4ed8; padding: 0.4rem 0.5rem; text-align: center; }
    #GVSoft td { padding: 0.35rem 0.5rem; border-bottom: 1px solid #f1f5f9; }
    #GVSoft tr:hover td { background: #f8fafc; }
    #GVSoft a { color: #2563eb; text-decoration: none; }
    #GVSoft a:hover { text-decoration: underline; }

    /* 上传按钮 - 覆盖 KindEditor 样式 */
    #swfu_container { margin: 0.5rem 0 !important; }
    #uploadButton,
    #uploadButton.ke-upload-button {
        width: 100% !important; padding: 0.6rem 0.5rem !important; margin-top: 0.25rem !important;
        border: none !important; border-radius: 0.6rem !important;
        background: linear-gradient(135deg, #6366f1 0%, #8b5cf6 100%) !important;
        color: #fff !important; font-size: 0.875rem !important; font-weight: 700 !important;
        cursor: pointer !important; letter-spacing: 0.03em !important;
        box-shadow: 0 4px 12px rgba(99,102,241,0.35) !important;
        transition: all 0.15s !important;
        position: relative !important;
        text-align: center !important;
        line-height: normal !important;
    }
    #uploadButton::before {
        content: '📁 ';
    }
    #uploadButton:hover,
    #uploadButton.ke-upload-button:hover {
        background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%) !important;
        box-shadow: 0 6px 16px rgba(99,102,241,0.45) !important;
        transform: translateY(-1px) !important;
    }
    #uploadButton:active { transform: translateY(0) !important; box-shadow: none !important; }

    @media (max-width: 640px) {
        #student { flex-direction: column; }
        #student .right { width: 100%; }
    }

    /* ===== Alert Modal ===== */
    .alert-modal-overlay {
        position: fixed; inset: 0; z-index: 99999;
        background: rgba(15, 23, 42, 0.5); backdrop-filter: blur(4px);
        display: flex; align-items: center; justify-content: center;
        opacity: 0; visibility: hidden;
        transition: opacity 0.2s, visibility 0.2s;
    }
    .alert-modal-overlay.show { opacity: 1; visibility: visible; }
    .alert-modal {
        background: #fff; border-radius: 16px; padding: 24px 28px 20px;
        max-width: 400px; width: 90%; box-shadow: 0 20px 60px rgba(0,0,0,0.2);
        text-align: center; transform: translateY(12px);
        transition: transform 0.25s cubic-bezier(0.34, 1.56, 0.64, 1);
    }
    .alert-modal-overlay.show .alert-modal { transform: translateY(0); }
    .alert-modal__icon { width: 48px; height: 48px; border-radius: 50%; display: inline-flex; align-items: center; justify-content: center; margin-bottom: 12px; font-size: 22px; }
    .alert-modal__icon--info  { background: #eff6ff; color: #3b82f6; }
    .alert-modal__icon--warn  { background: #fffbeb; color: #f59e0b; }
    .alert-modal__icon--error { background: #fef2f2; color: #ef4444; }
    .alert-modal__msg { font-size: 14px; color: #334155; line-height: 1.7; margin-bottom: 18px; word-break: break-word; }
    .alert-modal__btn {
        display: inline-flex; align-items: center; justify-content: center;
        min-width: 100px; min-height: 36px; padding: 0 24px;
        border-radius: 8px; border: none; background: #4f46e5; color: #fff;
        font-size: 13px; font-weight: 700; cursor: pointer;
        box-shadow: 0 4px 12px rgba(79,70,229,0.25);
        transition: all 0.15s;
    }
    .alert-modal__btn:hover { background: #4338ca; transform: translateY(-1px); }
    .alert-modal__btn--cancel { background: #f1f5f9; color: #475569; border: 1px solid #d1d5db; box-shadow: none; margin-right: 10px; }
    .alert-modal__btn--cancel:hover { background: #e2e8f0; }
</style>
    <!-- Alert/Confirm Modal -->
    <div id="alertModalOverlay" class="alert-modal-overlay">
        <div class="alert-modal">
            <div id="alertModalIcon" class="alert-modal__icon alert-modal__icon--info">i</div>
            <div id="alertModalMsg" class="alert-modal__msg"></div>
            <div id="alertModalBtns">
                <button id="alertModalCancel" class="alert-modal__btn alert-modal__btn--cancel" style="display:none;">取消</button>
                <button id="alertModalOk" class="alert-modal__btn">确定</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var _alertModalCallback = null;

        function showAlert(msg, type) {
            type = type || 'info';
            var overlay = document.getElementById('alertModalOverlay');
            var icon = document.getElementById('alertModalIcon');
            var msgEl = document.getElementById('alertModalMsg');
            var cancelBtn = document.getElementById('alertModalCancel');
            icon.className = 'alert-modal__icon alert-modal__icon--' + type;
            icon.textContent = type === 'error' ? '✕' : type === 'warn' ? '!' : 'i';
            msgEl.textContent = msg;
            cancelBtn.style.display = 'none';
            _alertModalCallback = null;
            overlay.classList.add('show');
        }

        function showConfirm(msg, type, onConfirm) {
            type = type || 'warn';
            var overlay = document.getElementById('alertModalOverlay');
            var icon = document.getElementById('alertModalIcon');
            var msgEl = document.getElementById('alertModalMsg');
            var cancelBtn = document.getElementById('alertModalCancel');
            icon.className = 'alert-modal__icon alert-modal__icon--' + type;
            icon.textContent = '?';
            msgEl.textContent = msg;
            cancelBtn.style.display = 'inline-flex';
            _alertModalCallback = onConfirm;
            overlay.classList.add('show');
        }

        function closeAlertModal(confirmed) {
            document.getElementById('alertModalOverlay').classList.remove('show');
            if (confirmed && typeof _alertModalCallback === 'function') {
                _alertModalCallback();
            }
            _alertModalCallback = null;
        }

        document.getElementById('alertModalOk').addEventListener('click', function() {
            closeAlertModal(true);
        });
        document.getElementById('alertModalCancel').addEventListener('click', function() {
            closeAlertModal(false);
        });
        document.getElementById('alertModalOverlay').addEventListener('click', function(e) {
            if (e.target === this) closeAlertModal(false);
        });

        // 页面加载后检查是否有游戏链接需要跳转
        window.onload = function() {
            var gameUrl = localStorage.getItem('gameUrl');
            if (gameUrl) {
                // 清除 localStorage 中的游戏链接
                localStorage.removeItem('gameUrl');
                // 跳转到游戏链接
                window.location.href = gameUrl;
            }
        };

        function accessResource(fid) {
            // 先获取资源信息，了解需要扣除的学分
            var infoXhr = new XMLHttpRequest();
            infoXhr.open('POST', '../api/ScoreProxy.ashx?action=getinfo', true);
            infoXhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
            infoXhr.onreadystatechange = function() {
                if (infoXhr.readyState === 4) {
                    if (infoXhr.status === 200) {
                        try {
                            var infoResult = JSON.parse(infoXhr.responseText);
                            if (infoResult.code === 1) {
                                // 检查是否已经扣除过该资源的学分
                                if (infoResult.hasDeducted) {
                                    showAlert('已经扣除过该资源的学分，无法重复扣除', 'warn');
                                    return;
                                }

                                // 如果是"资料"类型或免学分资源（score为0），直接访问资源
                                if (infoResult.score === 0) {
                                    // 直接获取资源链接并跳转
                                    var resourceXhr = new XMLHttpRequest();
                                    resourceXhr.open('POST', '../api/ResourceProxy.ashx?action=geturl&fid=' + fid, true);
                                    resourceXhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                                    resourceXhr.onreadystatechange = function() {
                                        if (resourceXhr.readyState === 4) {
                                            if (resourceXhr.status === 200) {
                                                try {
                                                    var result = JSON.parse(resourceXhr.responseText);
                                                    if (result.code === 1) {
                                                        // 保存链接到 localStorage
                                                        localStorage.setItem('gameUrl', result.url);
                                                        // 刷新页面
                                                        location.reload();
                                                    } else {
                                                        showAlert(result.msg || '无法访问该资源', 'error');
                                                    }
                                                } catch (e) {
                                                    showAlert('访问失败，请重试', 'error');
                                                }
                                            } else {
                                                showAlert('网络错误，请重试', 'error');
                                            }
                                        }
                                    };
                                    resourceXhr.send();
                                    return;
                                }

                                // 显示扣除确认
                                showConfirm('访问此资源需要扣除 ' + infoResult.score + ' 学分，你当前的学分为 ' + infoResult.currentScore + ' 分，是否继续？', 'warn', function() {
                                    // 扣除学分
                                    var deductXhr = new XMLHttpRequest();
                                    deductXhr.open('POST', '../api/ScoreProxy.ashx?action=deduct', true);
                                    deductXhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                                    deductXhr.onreadystatechange = function() {
                                        if (deductXhr.readyState === 4) {
                                            if (deductXhr.status === 200) {
                                                try {
                                                    var deductResult = JSON.parse(deductXhr.responseText);
                                                    if (deductResult.code === 1) {
                                                        // 学分扣除成功，继续访问资源
                                                        var resourceXhr = new XMLHttpRequest();
                                                        resourceXhr.open('POST', '../api/ResourceProxy.ashx?action=geturl&fid=' + fid, true);
                                                        resourceXhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                                                        resourceXhr.onreadystatechange = function() {
                                                            if (resourceXhr.readyState === 4) {
                                                                if (resourceXhr.status === 200) {
                                                                    try {
                                                                        var result = JSON.parse(resourceXhr.responseText);
                                                                        if (result.code === 1) {
                                                                            // 保存游戏链接到 localStorage
                                                                            localStorage.setItem('gameUrl', result.url);
                                                                            // 刷新页面，更新学分显示
                                                                            location.reload();
                                                                        } else {
                                                                            showAlert(result.msg || '无法访问该资源', 'error');
                                                                        }
                                                                    } catch (e) {
                                                                        showAlert('访问失败，请重试', 'error');
                                                                    }
                                                                } else {
                                                                    showAlert('网络错误，请重试', 'error');
                                                                }
                                                            }
                                                        };
                                                        resourceXhr.send();
                                                    } else {
                                                        showAlert(deductResult.msg || '扣除学分失败', 'error');
                                                    }
                                                } catch (e) {
                                                    showAlert('扣除学分失败，请重试', 'error');
                                                }
                                            } else {
                                                showAlert('网络错误，无法扣除学分', 'error');
                                            }
                                        }
                                    };
                                    deductXhr.send('fid=' + fid);
                                });
                            } else {
                                showAlert(infoResult.msg || '获取资源信息失败', 'error');
                            }
                        } catch (e) {
                            showAlert('获取资源信息失败，请重试', 'info');
                        }
                    } else {
                        showAlert('网络错误，无法获取资源信息', 'error');
                    }
                }
            };
            infoXhr.send('fid=' + fid);
        }

        function openSecureLink(element) {
            var linkUrl = element.getAttribute('data-link');
            var fid = element.getAttribute('data-fid');

            if (!linkUrl) {
                showAlert('链接无效', 'error');
                return;
            }

            var xhr = new XMLHttpRequest();
            xhr.open('POST', '../api/LinkProxy.ashx?action=getlink', true);
            xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
            xhr.onreadystatechange = function() {
                if (xhr.readyState === 4) {
                    if (xhr.status === 200) {
                        try {
                            var result = JSON.parse(xhr.responseText);
                            if (result.code === 1) {
                                window.location.href = result.url;
                            } else {
                                showAlert(result.msg || '无法访问该链接', 'error');
                            }
                        } catch (e) {
                            window.location.href = linkUrl;
                        }
                    } else {
                        showAlert('网络错误，请重试', 'error');
                    }
                }
            };
            xhr.send('url=' + encodeURIComponent(linkUrl) + '&fid=' + (fid || ''));
        }

        (function() {
            document.addEventListener('contextmenu', function(e) {
                var target = e.target;
                while (target) {
                    if (target.tagName === 'A' && target.hasAttribute('data-link')) {
                        e.preventDefault();
                        showAlert('此链接受保护，无法右键复制！', 'warn');
                        return false;
                    }
                    target = target.parentElement;
                }
            });

            document.addEventListener('keydown', function(e) {
                if (e.ctrlKey && e.key === 'u') {
                    e.preventDefault();
                    showAlert('此页面禁止查看源代码！', 'warn');
                    return false;
                }
                if (e.key === 'F12') {
                    e.preventDefault();
                    showAlert('此页面禁止使用开发者工具！', 'warn');
                    return false;
                }
            });

            document.addEventListener('copy', function(e) {
                var selection = window.getSelection();
                var container = selection.anchorNode;
                while (container && container !== document) {
                    if (container.nodeType === 1) {
                        var links = container.getElementsByTagName('a');
                        for (var i = 0; i < links.length; i++) {
                            if (links[i].hasAttribute('data-link')) {
                                e.preventDefault();
                                showAlert('此内容受保护，无法复制！', 'warn');
                                return false;
                            }
                        }
                    }
                    container = container.parentNode;
                }
            });
        })();
    </script>
    <div id="student">
        <div class="left">
            <br />
            <asp:Label ID="Labeltitle" runat="server" SkinID="LabelLightBlue" Width="98%" CssClass="txts24center"
                Height="24px"></asp:Label>
            <br />
            <div class="df-meta">
                属性：<asp:Label ID="Labelclass" runat="server" SkinID="LabelFileShow"></asp:Label>
                格式：<asp:Image ID="ImageType" runat="server" />
                <asp:Label ID="Labelfiletype" runat="server" SkinID="LabelFileShow"></asp:Label>
                点击率：<asp:Label ID="Labelhit" runat="server" SkinID="LabelFileShow"></asp:Label>
                更新日期：<asp:Label ID="Labeldate" runat="server" SkinID="LabelFileShow"></asp:Label>
                评分方式：<asp:Label ID="Labelopen" runat="server" SkinID="LabelFileShow"></asp:Label>
                <asp:Label ID="LabelFyid" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelFid" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelSid" runat="server" Visible="False"></asp:Label>
            </div>
            <center>
                <div>
                    <br />
                    <div class="downcontent">
                        <asp:Literal ID="Labelcontent" runat="server"></asp:Literal>
                    </div>
                    <br />
                    <br />
                </div>
            </center>
            <br />
            <center>
                <asp:Label ID="Labelmsg" runat="server" CssClass="txts24center" ForeColor="#0066CC"></asp:Label>
            </center>
            <br />
        </div>
        <div class="right">
            <div style="width: 170px">
                <br />
                <asp:Image ID="ImageDown" runat="server" ImageUrl="~/images/down1.gif" />
                <br />
                <asp:LinkButton ID="LBtnfile" runat="server" OnClick="LBtnfile_Click" Visible="False"
                    Font-Underline="False" BorderColor="#7DBF80" BorderStyle="Dashed" BorderWidth="1px"
                    CssClass="txtszcenter" Height="18px" BackColor="#E2F3E3" Width="80px">点击下载</asp:LinkButton>
                <br />
                <asp:HyperLink ID="HLurl" runat="server"></asp:HyperLink>
                <br />
                <br />
                <br />
                <asp:GridView ID="GVSoft" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    OnPageIndexChanging="GVSoft_PageIndexChanging" OnRowDataBound="GVSoft_RowDataBound"
                    Width="98%" SkinID="GridViewInfo" EnableModelValidation="True" CellPadding="4">
                    <AlternatingRowStyle BackColor="#E9EFF5" />
                    <Columns>
                        <asp:TemplateField HeaderText="标题">
                            <ItemTemplate>
                                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("fid", "downfile.aspx?Fid={0}") %>'
                                    Text='<%# strcut( Eval("Ftitle").ToString()) %>' ToolTip='<%# Eval("Ftitle")%>'>
                                </asp:HyperLink>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Left" Width="280px" />
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle HorizontalAlign="Center" />
                    <HeaderStyle Height="24px" BackColor="#DEE7F1" BorderColor="LightSteelBlue" BorderStyle="Solid"
                        BorderWidth="1px" />
                    <PagerStyle HorizontalAlign="Center" Font-Size="9pt" />
                    <PagerTemplate>
                        <div>
                            <asp:LinkButton ID="btnFirst" runat="server" CausesValidation="False" CommandArgument="First"
                                CommandName="Page" Font-Underline="False" ForeColor="Black" Text="首页" />&nbsp;
                            <asp:LinkButton ID="btnPrev" runat="server" CausesValidation="False" CommandArgument="Prev"
                                CommandName="Page" Font-Underline="False" ForeColor="Black" Text="上页" />&nbsp;
                            <asp:LinkButton ID="btnNext" runat="server" CausesValidation="False" CommandArgument="Next"
                                CommandName="Page" Font-Underline="False" ForeColor="Black" Text="下页" />&nbsp;
                            <asp:LinkButton ID="btnLast" runat="server" CausesValidation="False" CommandArgument="Last"
                                CommandName="Page" Font-Underline="False" ForeColor="Black" Text="尾页" />
                        </div>
                    </PagerTemplate>
                    <RowStyle Height="30px" />
                </asp:GridView>
                <br />
                <asp:Image runat="server" ID="upFileType" Visible="False" />
                <asp:HyperLink ID="upFileUrl" runat="server" Height="16px" Visible="False" Target="_blank">[upFileUrl]</asp:HyperLink>
                <br />
                <br />
                <asp:Panel ID="Panelswfupload" runat="server">
                    <script type="text/javascript" charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
                    <script type="text/javascript" charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
                    <div id="swfu_container">
                        <div style="text-align: center; margin: auto">
                            <script type="text/javascript">
                                KindEditor.ready(function (K) {
                                    var uploadbutton = K.uploadbutton({
                                        button: K('#uploadButton')[0],
                                        fieldName: 'imgFile',
                                        url: 'autoupload.aspx?yid=<%=LabelFyid.Text %>&fid=<%=LabelFid.Text %>&sid=<%=LabelSid.Text %>',
                                        afterUpload: function (data) {
                                            if (data.error == 0) {
                                                showAlert(data.message, data.error == 0 ? "info" : "error");
                                                location.reload();
                                            } else {
                                                showAlert(data.message, data.error == 0 ? "info" : "error");
                                            }
                                        },
                                        afterError: function (str) {
                                            showAlert('出错信息: ' + str, 'error');
                                        }
                                    });
                                    uploadbutton.fileBox.change(function (e) {
                                        uploadbutton.submit();
                                    });
                                    // KindEditor 初始化后美化生成的按钮和容器
                                    var wrap = document.querySelector('#swfu_container .ke-inline-block');
                                    if (wrap) wrap.style.cssText = 'display:block;width:100%;';
                                    var area = document.querySelector('#swfu_container .ke-upload-area, #swfu_container .ke-form');
                                    if (area) area.style.cssText = 'display:block;width:100%;padding:0;border:none;';
                                    // .ke-button 是实际可见的"选择并上传"按钮
                                    var keBtns = document.querySelectorAll('#swfu_container .ke-button');
                                    var btnStyles = [
                                        { bg: 'linear-gradient(135deg,#6366f1,#8b5cf6)', label: '📁 选择文件' },
                                        { bg: 'linear-gradient(135deg,#10b981,#059669)', label: '✅ 作品保存' }
                                    ];
                                    keBtns.forEach(function(b, i) {
                                        var style = btnStyles[i] || btnStyles[0];
                                        b.style.cssText = 'display:block;width:100%;padding:0.55rem 0.5rem;margin-bottom:0.4rem;border:none;border-radius:0.6rem;background:' + style.bg + ';color:#fff;font-size:0.875rem;font-weight:700;cursor:pointer;box-shadow:0 4px 12px rgba(0,0,0,0.15);transition:all 0.15s;box-sizing:border-box;';
                                        b.value = style.label;
                                        b.onmouseover = function() { this.style.opacity='0.88'; this.style.transform='translateY(-1px)'; };
                                        b.onmouseout  = function() { this.style.opacity='1';    this.style.transform=''; };
                                    });                                });
                            </script>                            
                                <input type="button" id="uploadButton" value="作品保存" />                   
                        </div>
                    </div>
                </asp:Panel>
                <br />
                <br />                
                <br />
                <br />
                <br />
            </div>
            <div>
                <script type="text/javascript">
                    function showShare() {
                        var urlat = "../student/groupshare.aspx";
                        // 自适应视口：最大 1200×800，小屏按视口留 20px 边距
                        var vw = window.innerWidth || document.documentElement.clientWidth;
                        var vh = window.innerHeight || document.documentElement.clientHeight;
                        var bw = Math.max(320, Math.min(1200, vw - 40));
                        var bh = Math.max(300, Math.min(800, vh - 40));
                        TINY.box.show({ iframe: urlat, boxid: 'frameless', width: bw, height: bh, fixed: false, maskopacity: 60, close: true })
                    }   
                </script>
            </div>
        </div>
    </div>
</asp:Content>
