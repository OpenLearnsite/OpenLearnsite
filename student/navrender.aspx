<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master"
EnableTheming="false" Validaterequest="false" AutoEventWireup="true"
CodeFile="navrender.aspx.cs" Inherits="Student_navrender" ResponseEncoding="utf-8" %>
<%-- 学案导航同步辅助页：仅用于让 Scm.master 按当前 Lshow 重新渲染导航条。
     code-behind 的 Render 会把响应裁剪为 <nav id="scm-lessonav">…</nav> 片段，
     供学生页面轮询取回最新导航（不刷新整页）。页面本身无内容。 --%>