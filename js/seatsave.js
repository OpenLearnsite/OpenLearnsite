var docurl = document.URL;
var ipurl = docurl.substring(0, docurl.lastIndexOf("/"));

function SaveSeats(hid, collects) {
    var saveurl = ipurl + "/saveseat.ashx";
    $.ajax({
        type: "Post",
        url: saveurl,
        data: { Hid: hid, Collects: collects },
        dataType: "html",
        success: function (data) {
            if (data.toString() == "1") {
                // 更新内存中的布置数据，使页面状态与数据库一致
                window.__computerConfig.this_firstshow = collects;
                $('#msg').html("当前布置提交成功!").css("color", "green");
            }
            else {
                $('#msg').html("当前布置提交失败!").css("color", "red");
            }
        }
    });
}