<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="zuowei.aspx.cs" Inherits="Teacher_zuowei" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style>
    .zw-page { max-width: 1440px; margin: 0 auto; padding: 16px 18px; }
    .zw-head { display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; margin-bottom: 12px; }
    .zw-head h1 { margin: 0 0 6px; font-size: 22px; color: #0f172a; }
    .zw-sub { margin: 0; color: #64748b; font-size: 13px; line-height: 1.7; }
    .zw-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; overflow: hidden; }
    .zw-bar { display: flex; flex-wrap: wrap; align-items: center; gap: 10px; padding: 12px 14px; border-bottom: 1px solid #f1f5f9; background: #f8fafc; }
    .zw-bar-label { font-size: 13px; font-weight: 600; color: #475569; }
    .zw-bar select { padding: 6px 9px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 13px; background: #fff; color: #0f172a; }
    .zw-btn { display: inline-block; padding: 6px 13px; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer; border: 1px solid #dbe3ef; background: #fff; color: #334155; text-decoration: none; line-height: 1.5; }
    .zw-btn:hover { background: #f1f5f9; }
    .zw-primary { background: #2563eb; border-color: #2563eb; color: #fff; }
    .zw-primary:hover { background: #1d4ed8; }
    .zw-danger { color: #b91c1c; border-color: #fca5a5; }
    .zw-danger:hover { background: #fef2f2; }
    .zw-tip { font-size: 12px; color: #94a3b8; }
    .zw-msg { padding: 0 14px 10px; }
    .zw-msg-ok { color: #15803d; font-size: 13px; font-weight: 600; }
    .zw-msg-err { color: #dc2626; font-size: 13px; font-weight: 600; }
    .zw-body { display: flex; gap: 16px; align-items: flex-start; padding: 16px; }
    .zw-pool { flex: 0 0 220px; width: 220px; border: 1px solid #e2e8f0; border-radius: 10px; background: #f8fafc; padding: 10px; box-sizing: border-box; }
    .zw-pool-h { font-size: 13px; font-weight: 700; color: #334155; margin-bottom: 8px; }
    .zw-pool-h span { font-weight: 400; color: #94a3b8; }
    .zw-pool-list { display: flex; flex-direction: column; gap: 6px; min-height: 160px; max-height: 72vh; overflow: auto; padding: 2px; }
    .zw-chip { cursor: grab; background: #fff; border: 1px solid #dbe3ef; border-radius: 8px; padding: 6px 9px; font-size: 13px; color: #0f172a; display: flex; justify-content: space-between; align-items: center; gap: 6px; }
    .zw-chip:hover { border-color: #cbd5e1; box-shadow: 0 2px 4px rgba(0,0,0,.06); }
    .zw-chip b { font-weight: 600; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
    .zw-chip span { color: #94a3b8; font-size: 11px; flex: 0 0 auto; }
    .zw-pool-empty { color: #94a3b8; font-size: 12px; padding: 6px 2px; }
    .zw-grid-wrap { flex: 1; overflow: auto; padding-bottom: 4px; }
    .zw-area { display: inline-block; }
    .zw-grid { display: grid; gap: 6px; justify-content: start; }
    .zw-cell { width: 76px; height: 38px; border: 1px dashed #cbd5e1; border-radius: 8px; background: #fff; display: flex; flex-direction: column; justify-content: center; align-items: center; color: #cbd5e1; font-size: 11px; line-height: 1.15; box-sizing: border-box; }
    .zw-cell.over { border-color: #3b82f6; background: #eff6ff; }
    .zw-cell.has { cursor: grab; border: 1px solid #dbe3ef; background: #f8fafc; color: #0f172a; }
    .zw-cell.has:hover { border-color: #cbd5e1; box-shadow: 0 4px 6px -1px rgba(0,0,0,.1); }
    .zw-seat-name { font-size: 13px; font-weight: 700; color: #0f172a; max-width: 64px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
    .zw-seat-num { font-size: 10px; color: #64748b; margin-top: 2px; }
    .zw-podium { width: 168px; max-width: 100%; height: 46px; margin: 10px auto 0; border: 1px solid #94a3b8; border-radius: 8px; background: #e2e8f0; color: #334155; font-size: 13px; font-weight: 700; display: flex; justify-content: center; align-items: center; box-sizing: border-box; }
</style>

<div class="zw-page">
    <div class="zw-head">
        <div>
            <h1>学生座位排版</h1>
            <p class="zw-sub">自定义本班座位的行数与列数，把左侧学生拖拽到右侧对应格子即可固定位置；双击已入座卡片可回到姓名池，拖到已占格会互换位置。保存后在上课页选择「环境视图」即可按此排布显示。</p>
        </div>
        <a class="zw-btn" href="start.aspx">返回上课页</a>
    </div>

    <div class="zw-card">
        <div class="zw-bar">
            <span class="zw-bar-label">班级：<asp:Label ID="LblClass" runat="server" Text=""></asp:Label></span>
            <span class="zw-bar-label">行数：</span>
            <asp:DropDownList ID="DDLRows" runat="server" Width="70px"></asp:DropDownList>
            <span class="zw-bar-label">列数：</span>
            <asp:DropDownList ID="DDLCols" runat="server" Width="70px"></asp:DropDownList>
            <button type="button" class="zw-btn" onclick="zwApplySize();return false;">生成 / 重排</button>
            <asp:Button ID="BtnSave" runat="server" CssClass="zw-btn zw-primary" Text="保存布局"
                OnClientClick="zwApplySize();" OnClick="BtnSave_Click" />
            <button type="button" class="zw-btn zw-danger" onclick="zwClear();return false;">清空</button>
            <span class="zw-tip">行数 1–15，列数 1–8</span>
        </div>
        <div class="zw-msg">
            <asp:Label ID="LblMsg" runat="server" Text=""></asp:Label>
        </div>
        <div class="zw-body">
            <div class="zw-pool">
                <div class="zw-pool-h">本班学生 <span id="zwPoolCount"></span></div>
                <div id="zwPool" class="zw-pool-list"></div>
            </div>
            <div class="zw-grid-wrap">
                <div class="zw-area">
                    <div id="zwGrid" class="zw-grid"></div>
                    <div class="zw-podium">教师讲台</div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="HFseatData" runat="server" />
</div>

<script type="text/javascript">
    var zwState = null;
    var zwDrag = null;

    function zwById(id) { return document.getElementById(id); }

    function zwEsc(v) {
        return String(v == null ? '' : v)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;')
            .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }

    function zwInit() {
        var data = <%= ZwJson %>;
        zwState = {
            rows: parseInt(data.rows, 10) || 6,
            cols: parseInt(data.cols, 10) || 8,
            students: data.students || [],
            items: data.items || []
        };
        if (zwState.rows < 1) zwState.rows = 1;
        if (zwState.rows > 15) zwState.rows = 15;
        if (zwState.cols < 1) zwState.cols = 1;
        if (zwState.cols > 8) zwState.cols = 8;

        // 只保留在网格范围内、学生名单中确实存在且不重复的座位项
        var stMap = {};
        for (var i = 0; i < zwState.students.length; i++) {
            stMap[zwState.students[i].snum] = zwState.students[i];
        }
        var items = [], seenCell = {}, seenNum = {};
        for (var j = 0; j < zwState.items.length; j++) {
            var it = zwState.items[j];
            var px = parseInt(it.px, 10), py = parseInt(it.py, 10);
            var st = stMap[it.snum];
            var key = py + '_' + px;
            if (!st || px < 1 || px > zwState.cols || py < 1 || py > zwState.rows) continue;
            if (seenCell[key] || seenNum[it.snum]) continue;
            seenCell[key] = true;
            seenNum[it.snum] = true;
            items.push({ snum: st.snum, name: st.name, sid: st.sid, px: px, py: py });
        }
        zwState.items = items;

        var dr = zwById('<%= DDLRows.ClientID %>');
        var dc = zwById('<%= DDLCols.ClientID %>');
        if (dr) dr.value = String(zwState.rows);
        if (dc) dc.value = String(zwState.cols);
        zwRender();
    }

    function zwFind(px, py) {
        for (var i = 0; i < zwState.items.length; i++) {
            if (zwState.items[i].px === px && zwState.items[i].py === py) return zwState.items[i];
        }
        return null;
    }

    function zwStudent(snum) {
        for (var i = 0; i < zwState.students.length; i++) {
            if (zwState.students[i].snum === snum) return zwState.students[i];
        }
        return null;
    }

    function zwRender() {
        var cellMap = {}, placed = {};
        for (var i = 0; i < zwState.items.length; i++) {
            var it = zwState.items[i];
            cellMap[it.py + '_' + it.px] = it;
            placed[it.snum] = true;
        }

        // 姓名池：未入座学生
        var poolHtml = '', left = 0;
        for (var s = 0; s < zwState.students.length; s++) {
            var st = zwState.students[s];
            if (placed[st.snum]) continue;
            left++;
            poolHtml += '<div class="zw-chip" draggable="true" data-snum="' + zwEsc(st.snum) + '">'
                + '<b>' + zwEsc(st.name) + '</b><span>' + zwEsc(st.snum) + '</span></div>';
        }
        if (!poolHtml) poolHtml = '<div class="zw-pool-empty">全部学生已入座</div>';
        zwById('zwPool').innerHTML = poolHtml;
        zwById('zwPoolCount').innerHTML = '（未入座 ' + left + ' 人）';

        // 座位网格
        var grid = zwById('zwGrid');
        grid.style.gridTemplateColumns = 'repeat(' + zwState.cols + ', 76px)';
        var html = '';
        for (var py = 1; py <= zwState.rows; py++) {
            for (var px = 1; px <= zwState.cols; px++) {
                var cell = cellMap[py + '_' + px];
                if (cell) {
                    html += '<div class="zw-cell has" draggable="true" data-px="' + px + '" data-py="' + py + '">'
                        + '<div class="zw-seat-name">' + zwEsc(cell.name) + '</div>'
                        + '<div class="zw-seat-num">' + zwEsc(cell.snum) + '</div></div>';
                } else {
                    // 空位编号从最下方一行开始计起：最下行从左到右为 1-1、1-2……
                    html += '<div class="zw-cell" data-px="' + px + '" data-py="' + py + '">'
                        + '<span>' + (zwState.rows - py + 1) + '-' + px + '</span></div>';
                }
            }
        }
        grid.innerHTML = html;
        zwBind();
        zwSync();
    }

    function zwBind() {
        var pool = zwById('zwPool');
        var chips = pool.getElementsByClassName('zw-chip');
        for (var i = 0; i < chips.length; i++) {
            chips[i].ondragstart = function (e) {
                zwDrag = { type: 'pool', snum: this.getAttribute('data-snum') };
                if (e.dataTransfer) { e.dataTransfer.effectAllowed = 'move'; e.dataTransfer.setData('text/plain', this.getAttribute('data-snum')); }
            };
            chips[i].ondragend = function () { zwDrag = null; };
        }

        pool.ondragover = function (e) { if (e.preventDefault) e.preventDefault(); };
        pool.ondrop = function (e) {
            if (e.preventDefault) e.preventDefault();
            if (zwDrag && zwDrag.type === 'cell') zwRemoveAt(zwDrag.px, zwDrag.py);
            zwDrag = null;
        };

        var cells = zwById('zwGrid').getElementsByClassName('zw-cell');
        for (var c = 0; c < cells.length; c++) {
            var cell = cells[c];
            cell.ondragover = function (e) {
                if (e.preventDefault) e.preventDefault();
                if (e.dataTransfer) e.dataTransfer.dropEffect = 'move';
                this.className = this.className.replace(/\s*over\b/g, '') + ' over';
            };
            cell.ondragleave = function () { this.className = this.className.replace(/\s*over\b/g, ''); };
            cell.ondrop = function (e) {
                if (e.preventDefault) e.preventDefault();
                this.className = this.className.replace(/\s*over\b/g, '');
                zwDropCell(this);
            };
            if (cell.className.indexOf('has') >= 0) {
                cell.ondragstart = function (e) {
                    zwDrag = { type: 'cell', px: parseInt(this.getAttribute('data-px'), 10), py: parseInt(this.getAttribute('data-py'), 10) };
                    if (e.dataTransfer) { e.dataTransfer.effectAllowed = 'move'; e.dataTransfer.setData('text/plain', 'cell'); }
                };
                cell.ondragend = function () { zwDrag = null; };
                cell.ondblclick = function () {
                    zwRemoveAt(parseInt(this.getAttribute('data-px'), 10), parseInt(this.getAttribute('data-py'), 10));
                };
            }
        }
    }

    function zwDropCell(cell) {
        if (!zwDrag) return;
        var px = parseInt(cell.getAttribute('data-px'), 10);
        var py = parseInt(cell.getAttribute('data-py'), 10);
        if (zwDrag.type === 'pool') {
            zwPlace(zwDrag.snum, px, py);
        } else {
            var sx = zwDrag.px, sy = zwDrag.py;
            if (sx === px && sy === py) { zwDrag = null; return; }
            var src = zwFind(sx, sy);
            var tgt = zwFind(px, py);
            if (src) {
                if (tgt) { tgt.px = sx; tgt.py = sy; }
                src.px = px;
                src.py = py;
            }
        }
        zwDrag = null;
        zwRender();
    }

    function zwPlace(snum, px, py) {
        var st = zwStudent(snum);
        if (!st) return;
        // 目标格原有学生回到姓名池；该生原位置也一并移除
        zwState.items = zwState.items.filter(function (it) {
            return it.snum !== snum && !(it.px === px && it.py === py);
        });
        zwState.items.push({ snum: st.snum, name: st.name, sid: st.sid, px: px, py: py });
    }

    function zwRemoveAt(px, py) {
        zwState.items = zwState.items.filter(function (it) { return !(it.px === px && it.py === py); });
        zwRender();
    }

    function zwApplySize() {
        var r = parseInt(zwById('<%= DDLRows.ClientID %>').value, 10);
        var c = parseInt(zwById('<%= DDLCols.ClientID %>').value, 10);
        if (!(r >= 1 && r <= 15)) r = 6;
        if (!(c >= 1 && c <= 8)) c = 8;
        zwState.rows = r;
        zwState.cols = c;
        // 缩小网格时，超出范围的座位项放回姓名池
        zwState.items = zwState.items.filter(function (it) { return it.px <= c && it.py <= r; });
        zwRender();
    }

    function zwClear() {
        zwState.items = [];
        zwRender();
    }

    function zwSync() {
        var hf = zwById('<%= HFseatData.ClientID %>');
        if (!hf) return;
        hf.value = JSON.stringify({
            rows: zwState.rows,
            cols: zwState.cols,
            students: zwState.students,
            items: zwState.items
        });
    }

    zwInit();
</script>
</asp:Content>
