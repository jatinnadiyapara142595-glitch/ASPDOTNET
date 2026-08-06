<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentMarksheet.aspx.cs" Inherits="prg5.StudentMarksheet" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Marksheet</title>
</head>
<body>

<form id="form1" runat="server">

<div style="width:450px;margin:auto;">

<h2>Student Marksheet</h2>

Roll No<br />
<asp:TextBox ID="txtRoll" runat="server"></asp:TextBox>

<br /><br />

Student Name<br />
<asp:TextBox ID="txtName" runat="server"></asp:TextBox>

<br /><br />

Course<br />
<asp:TextBox ID="txtCourse" runat="server"></asp:TextBox>

<br /><br />

Subject 1<br />
<asp:TextBox ID="txtSub1" runat="server"></asp:TextBox>

<br /><br />

Subject 2<br />
<asp:TextBox ID="txtSub2" runat="server"></asp:TextBox>

<br /><br />

Subject 3<br />
<asp:TextBox ID="txtSub3" runat="server"></asp:TextBox>

<br /><br />

<asp:Button ID="btnAdd"
runat="server"
Text="Add"
OnClick="btnAdd_Click"/>

<asp:Button ID="btnSearch"
runat="server"
Text="Search"
OnClick="btnSearch_Click"/>

<asp:Button ID="btnUpdate"
runat="server"
Text="Update"
OnClick="btnUpdate_Click"/>

<asp:Button ID="btnDelete"
runat="server"
Text="Delete"
OnClick="btnDelete_Click"/>

<br /><br />

<asp:Label ID="lblMessage"
runat="server"></asp:Label>

<br /><br />

<asp:GridView ID="GridView1"
runat="server"
AutoGenerateColumns="True">
</asp:GridView>

</div>

</form>

</body>
</html>