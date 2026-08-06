<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee.aspx.cs" Inherits="prg4.Employee" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Employee Recruitment</title>
</head>
<body>

<form id="form1" runat="server">

<div style="width:450px;margin:auto;">

<h2>Employee Recruitment Form</h2>

Employee ID<br />
<asp:TextBox ID="txtId" runat="server"></asp:TextBox>

<br /><br />

Employee Name<br />
<asp:TextBox ID="txtName" runat="server"></asp:TextBox>

<br /><br />

Department<br />
<asp:TextBox ID="txtDepartment" runat="server"></asp:TextBox>

<br /><br />

Designation<br />
<asp:TextBox ID="txtDesignation" runat="server"></asp:TextBox>

<br /><br />

Salary<br />
<asp:TextBox ID="txtSalary" runat="server"></asp:TextBox>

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

<asp:Label ID="lblMessage" runat="server"></asp:Label>
    <br /><br />

<asp:GridView ID="GridView1"
    runat="server"
    AutoGenerateColumns="True"
    Width="700px"
    BorderStyle="Solid"
    BorderWidth="1"
    GridLines="Both"
    CellPadding="5">
</asp:GridView>

</div>

</form>

</body>
</html>