<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student"  AutoEventWireup="true" CodeFile="mychinese.aspx.cs" Inherits="Student_mychinese" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
 <link href="../images/fingering/finger.css" rel="stylesheet" type="text/css" />
 <script src="../js/jquery.cookie.js" type="text/javascript"></script>
<div class="grid grid-cols-1 lg:grid-cols-4 gap-6 w-full max-w-full">
    <!-- Main Keyboard & Typing Area (Left) -->
    <div class="lg:col-span-3 space-y-6 min-w-0">
        <div class="bg-indigo-900/5 border border-indigo-200/50 rounded-2xl shadow-inner p-6 flex flex-col items-center">
            <div id="inputdiv" class="w-full max-w-3xl flex flex-col items-center">
        <div>
            <asp:DataList ID="DataList1" runat="server" CellPadding="3" 
                HorizontalAlign="Center" onitemdatabound="DataList1_ItemDataBound" 
                RepeatDirection="Horizontal" RepeatLayout="Flow" CellSpacing="3">
                <ItemTemplate>                    
                    <asp:Label ID="Lbtitle" runat="server" Text='<%# Eval("Ntitle") %>' CssClass="hand" ></asp:Label>
                    <asp:Label ID="Lbid" runat="server" Text='<%# Eval("nid") %>' Visible="false"></asp:Label>
                </ItemTemplate>
            </asp:DataList>

        </div>
        <br />
        <asp:Label ID="Lbnid" runat="server" Text="0"  CssClass="unsee"></asp:Label>
        <br />
        
        <!-- 拼音打字使用说明 -->
        <div style="background: linear-gradient(135deg, #fef3c7, #fde68a); border-left: 4px solid #f59e0b; padding: 12px 16px; border-radius: 8px; margin-bottom: 12px; width: 100%;">
            <div style="font-weight: bold; color: #92400e; margin-bottom: 8px;">📝 拼音打字说明：</div>
            <div style="color: #78350f; line-height: 1.8;">
                1、调整输入法为中文输入法，仔细看<span style="color: #dc2626; font-weight: bold;">拼音提示</span>，<span style="color: #dc2626; font-weight: bold;">在心里拼读一次</span>。<br/>
                2、请通过按键盘上对应<span style="color: #dc2626; font-weight: bold;">序号选字</span>，<span style="color: #dc2626; font-weight: bold;">禁止使用鼠标选字</span>。<br/>
                3、如果是词语，采用<span style="color: #2563eb; font-weight: bold;">简拼</span>：输入每个字的声母，词语极有可能就出现在了备选区。
            </div>
        </div>
        
            <div id="Typepingyin" class="typepy" style="font-size: 20px; color: #2563eb; font-weight: bold; text-align: center; min-height: 35px;">
            </div>
            <div id="Typechinese" class="typecn" style="font-size: 36px; text-align: center; font-weight: bold; color: #1e293b; min-height: 50px;">
            </div>
        <br />
        <br />
            <input id="InputWord" class="typewd px-3 py-2 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent transition duration-300" type="text" onpaste="return   false; " ondragenter="return   false;" ondrop= "return   false;" tabindex="0" autocomplete="off" />
            <br />
        <br />
    </div>     
    <div id="keyboard" style="width:510px;overflow:hidden;">
<!--第一行-->
	<div class="keyCom" id="keyDHSY">~<br />`</div><div class="keyCom" id="key1">!<br />1</div>
	<div class="keyCom" id="key2">@<br />2</div><div class="keyCom" id="key3">#<br />3</div>
	<div class="keyCom" id="key4">$<br />4</div><div class="keyCom" id="key5">%<br />5</div>
	<div class="keyCom" id="key6">^<br />6</div><div class="keyCom" id="key7">&amp;<br />7</div>
	<div class="keyCom" id="key8">*<br />8</div><div class="keyCom" id="key9">(<br />9</div>
	<div class="keyCom" id="key0">)<br />0</div><div class="keyCom" id="keyJHSX">_<br />-</div>
	<div class="keyCom" id="keyDHJH">+<br />=</div><div class="keyCom" id="keyXXSX">|<br />\</div>
	<div class="key2 keyText">←</div>
<!--第二行-->
	<div class="tab keyText">Tab</div><div class="keyCom" id="keyQ">q</div>
	<div class="keyCom" id="keyW">w</div><div class="keyCom" id="keyE">e</div>
	<div class="keyCom" id="keyR">r</div><div class="keyCom" id="keyT">t</div>
	<div class="keyCom" id="keyY">y</div><div class="keyCom" id="keyU">u</div>
	<div class="keyCom" id="keyI">i</div><div class="keyCom" id="keyO">o</div>
	<div class="keyCom" id="keyP">p</div><div class="keyCom" id="keyZKH">{<br />[</div>
	<div class="keyCom" id="keyYKH">}<br />]</div><div class="enterup1 keyText"></div>
<!--第三行-->
	<div class="cap keyText">Caps</div><div class="keyCom" id="keyA">a</div>
	<div class="keyCom" id="keyS">s</div><div class="keyCom" id="keyD">d</div>
	<div class="keyCom" id="keyF">f</div><div class="keyCom" id="keyG">g</div>
	<div class="keyCom" id="keyH">h</div><div class="keyCom" id="keyJ">j</div>
	<div class="keyCom" id="keyK">k</div><div class="keyCom" id="keyL">l</div>
	<div class="keyCom" id="keyFHMH">:<br />;</div><div class="keyCom" id="keyDYSY">"<br />'</div>
	<div class="enterup2 keyText">Enter</div>
<!--第四行-->
	<div class="shift keyText" id="shiftl">Shift</div><div class="keyCom" id="keyZ">z</div>
	<div class="keyCom" id="keyX">x</div><div class="keyCom" id="keyC">c</div>
	<div class="keyCom" id="keyV">v</div><div class="keyCom" id="keyB">b</div>
	<div class="keyCom" id="keyN">n</div><div class="keyCom" id="keyM">m</div>
	<div class="keyCom" id="keyDHXY"><<br/>,</div><div class="keyCom" id="keyJHDY">><br />.</div>
	<div class="keyCom" id="keyXXWH">?<br />/</div><div class="shift keyText" id="shiftr">Shift</div>
<!--第五行-->
	<div class="ctrl keyText">Ctrl</div><div class="keymic keyText"></div>
	<div class="alt keyText">Alt</div><div class="space keyText" id="keyKG"></div>
	<div class="alt keyText">Alt</div><div class="keymic keyText"></div><div class="ctrl keyText">Ctrl</div>
</div>
        </div>
    </div>
    
    <!-- Right Sidebar -->
    <div class="lg:col-span-1 space-y-6 self-start top-24 sticky text-center flex flex-col items-center">
        <div class="bg-indigo-50/50 border border-indigo-100 rounded-2xl p-5 shadow-sm overflow-hidden w-full flex flex-col items-center">
    <div>
        <div class="flex justify-center gap-3 mb-4 w-full pb-2 border-b border-indigo-200/60">
            <asp:HyperLink ID="HChinese" runat="server" ImageUrl="~/images/py.png" NavigateUrl="~/student/mychinese.aspx" CssClass="transform hover:scale-110 transition duration-300 drop-shadow-md rounded-full border-2 border-indigo-400"></asp:HyperLink> 
            <asp:HyperLink ID="HkFinger" runat="server" ImageUrl="~/images/en.png" NavigateUrl="~/student/myfinger.aspx" CssClass="transform hover:scale-110 transition duration-300 drop-shadow-md rounded-full"></asp:HyperLink>        
            <asp:HyperLink ID="HTyper" runat="server" ImageUrl="~/images/cn.png" NavigateUrl="~/student/mytype.aspx" CssClass="transform hover:scale-110 transition duration-300 drop-shadow-md rounded-full"></asp:HyperLink>       
        </div>
        
        <div id="oldspd" class="letter"></div> 
        
        <div id="oldspd_apple" class="letter text-yellow-400" style="margin-top: 10px;"></div>
        
        <div id="apples" class="applecss bg-white border border-slate-200 rounded-xl p-3 w-full min-h-[80px] shadow-sm flex flex-wrap gap-2 justify-center items-center mt-3"></div>
        
        <div id="totalapples" class="text-sm font-bold text-green-600 h-5 mt-2"></div>
        
        <div id="msg" class="text-sm font-bold text-red-500 h-5 mt-3"></div>
        
        <!-- 注意事项提示框 -->
        <div style="background: linear-gradient(135deg, #dbeafe, #bfdbfe); border: 2px solid #3b82f6; border-radius: 10px; padding: 14px; margin-top: 16px; width: 100%;">
            <div style="display: flex; align-items: center; gap: 6px; margin-bottom: 8px;">
                <span style="font-size: 18px;">⚠️</span>
                <strong style="color: #1e40af; font-size: 15px;">注意</strong>
            </div>
            <div style="color: #1e40af; font-size: 13px; line-height: 1.7; text-align: left;">
                • 此处打字，后台记录打字数量作为成绩。<br/>
                • 切换到其他页面，自动记录成绩。<br/>
                • 每20秒自动保存一次成绩。
            </div>
        </div>
        
        <div class="w-full flex flex-col gap-3 mt-4">
            <asp:HyperLink ID="HLfinger" runat="server" NavigateUrl="~/student/allchinese.aspx" Target="_blank"
                CssClass="inline-flex items-center justify-center gap-2 rounded-md text-sm font-medium transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2 bg-yellow-500 text-white hover:bg-yellow-600 shadow-sm w-full py-2.5">
                👑 拼音输入英雄榜
            </asp:HyperLink>
        </div>     
        
        <div id="debug" class="text-xs text-slate-400 mt-4 break-all"></div>
        </div>
    </div>
    
    <script src="../js/pydic.js" type="text/javascript"></script>
    <script src="../js/Chinese.js" type="text/javascript"></script>
</asp:Content>