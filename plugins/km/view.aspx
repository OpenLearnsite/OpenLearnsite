<%@ Page Language="C#" AutoEventWireup="false" %><%
string kmFile = Request.QueryString["file"] ?? "";
if (string.IsNullOrEmpty(kmFile)) { Response.Write("参数错误"); Response.End(); }
string fpath = Server.MapPath("index.htm");
string shtm = "";
if (System.IO.File.Exists(fpath))
{
    using (System.IO.StreamReader fr = new System.IO.StreamReader(fpath, System.Text.Encoding.UTF8))
    {
        shtm = fr.ReadToEnd();
    }
}
if (shtm != "")
{
    Response.Write(shtm.Replace("demo.km", kmFile));
}
else
{
    Response.Write("找不到预览模板");
}
%>