/* ═══════════════════════════════════════════════════════════════════
   教师端 · 课堂评价「学期汇总中心」  teacher/gaugeterm.aspx
   --------------------------------------------------------------------
   展开 / 收起明细行（① 学案汇总的「评价单元」、② 学生明细的「逐学案明细」）。
   纯前端切换，不产生回发。
   ═══════════════════════════════════════════════════════════════════ */
function gtToggle(btn, id) {
    var row = document.getElementById(id);
    if (!row) { return; }
    var open = row.style.display !== "table-row";
    row.style.display = open ? "table-row" : "none";
    if (btn) {
        btn.innerHTML = open ? "−" : "+";
        btn.title = open ? "收起明细" : "展开明细";
    }
}
