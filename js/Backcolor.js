function WriteBg() {
    var a = ["#C7EDCC", "#CCCCCC", "#FAF9DE", "#A3CAEB", "#D0CFB2", "#B7D1A5", "#C2CEDA", "#9799AC"];
    for (var i = 0; i < a.length; i++) {
        document.write("<img src='" + "../images/b.gif' style='cursor:hand;width:14px;height:14px;border:0px solid #999;background:" + a[i] + "' alt='" + "打字背景：" + a[i] + "' onclick='ContentBg(\"" + (a[i]) + "\")'/> ");
    }
}
var temp = 1;
function ContentBg(color) {
    var obj = document.getElementById("Tcontent");
    obj.style.backgroundColor = color;

    var style = document.createElement('style');
    style.innerHTML = " .bg {background-color: " + color + ";}";

    var ref = document.querySelector('script');

    ref.parentNode.insertBefore(style, ref);

    document.body.classList.toggle('bg');
    if (temp > 1) {
        document.body.classList.toggle('bg');
    }
    temp = temp + 1;
}
ContentBg("#C7EDCC");