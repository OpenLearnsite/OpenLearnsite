<%@ Page Language="C#" AutoEventWireup="true" CodeFile="htmledit.aspx.cs" Inherits="student_htmledit" ResponseEncoding="utf-8" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head >  
  <meta charset="UTF-8">
  
<link href="../code/css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<script src="../code/jquery.min.js" type="text/javascript"></script>
<script src="../code/build/src/ace.js" type="text/javascript"></script>
<script src="../code/build/src/ext-language_tools.js" type="text/javascript"></script>
	<link rel="stylesheet" href="../deepseek/all.min.css">
	

    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
    <link rel="stylesheet" type="text/css" href="../css/theme/student/htmledit.css" />
</head>
<body>
    <div>
    <div class="html_banner">
	    <span class="icon">网页
        </span>	 
        <span class="spl"></span>
		<input type="text" id="html_page" name="pagename" readonly title="网页文件名称" class="px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition duration-300">
    </div>
<div id="tooltip">
	<span class="keyword" title="样式">style</span>
	<span class="keyword" title="居中">center</span>
	<span class="keyword" title="一级标题">h1</span>
	<span class="keyword" title="超链接">a</span>
	<span class="keyword" title="段落">p</span>
	<span class="keyword" title="层">div</span>
	<span class="keyword" title="图片">img</span>
	<span class="keyword" title="视频">video</span>
	<span class="keyword" title="音频">audio</span>
	<span class="keyword" title="表单">form</span>
	<span class="keyword" title="换行">br</span>
	<span class="keyword" title="文本框">input</span>
	<span class="keyword" title="用户名 文本框">username</span>
	<span class="keyword" title="内容 文本框">content</span>
	<span class="keyword" title="提交按钮">submit</span>
</div>	
<div id="tool">
	<i class="fa fa-plus" aria-hidden="true"  onclick="fontbig()" title="放大代码"></i>
	<i class="fa fa-minus" aria-hidden="true" onclick="fontsmall()" title="缩小代码"></i>
	<i class="fa fa-undo" aria-hidden="true"  onclick="backward()" title="撤销"></i>
	<i class="fa fa-rotate-right" aria-hidden="true" onclick="forward()" title="重做"></i>
</div>
	
        <div id="main">
        <div id="left"></div>
        <div id="resize" title="左右拖动"></div>
        <div id="right">
			<iframe id="preview-frame" ></iframe>
		</div>
        </div>
<div  id="sidebyleft">
</div>

<div id="sideby" class="html-toolbar">
<button onclick="showMission()" class="html-toolbar__btn" title="查看学案" type="button">
<i class="fa fa-book" aria-hidden="true"></i><span>查看学案</span></button>
<button type="button" onclick="savehtml()" class="html-toolbar__btn html-toolbar__btn--secondary buttonsave" title="保存作品到服务器" >
<i class="fa fa-save" aria-hidden="true"></i><span>保存作品</span></button>
<button onclick="closePage()" class="html-toolbar__btn html-toolbar__btn--neutral" title="返回学案页面" type="button">
<i class="fa fa-reply" aria-hidden="true"></i><span>返回学案</span></button>
</div>


    <!-- 学案浮动窗口 -->
    <div id="missionOverlay" style="display:none; position:fixed; top:0; left:0; width:100%; height:100%; background:rgba(0,0,0,0.35); z-index:2000;" onclick="if(event.target===this)closeMission()"></div>
    <div id="missionFloat" style="display:none; position:fixed; top:50%; left:50%; transform:translate(-50%,-50%); width:680px; max-width:90vw; max-height:80vh; background:#fff; border-radius:14px; box-shadow:0 20px 60px rgba(0,0,0,0.3); z-index:2001; overflow:hidden;">
        <div style="display:flex; align-items:center; justify-content:space-between; padding:14px 20px; background:linear-gradient(135deg,#1e3a5f 0%,#1d4ed8 100%); color:#fff;">
            <span style="font-size:15px; font-weight:700;">345255246346241210345206205345256271</span>
            <button onclick="closeMission()" style="width:32px; height:32px; border:none !important; border-radius:8px; background:rgba(255,255,255,0.15); color:#fff; font-size:18px; font-weight:700; cursor:pointer; display:flex; align-items:center; justify-content:center; transition:background 0.2s;" onmouseover="this.style.background='rgba(255,255,255,0.28)'" onmouseout="this.style.background='rgba(255,255,255,0.15)'">&times;</button>
        </div>
        <div id="missionFloatBody" style="padding:20px; overflow-y:auto; max-height:calc(80vh - 60px); line-height:1.8; color:#1e293b;">
            <%=Mcontents %><br />
        </div>
    </div>

	

    
    
	
    </div>
    <script type="text/javascript">
        window.__htmleditConfig = {
            snum: "<%=Snum %>",
            lid: "<%=Lid %>"
        };
    </script>
    <script type="text/javascript" src="../js/htmledit.js"></script>
</body>
</html>
