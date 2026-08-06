<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="prg3.aspx.cs"
Inherits="unit3.prg3" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>State Management Demo</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>State Management in ASP.NET</h2>

        Enter Name :
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>

        <br /><br />

        <asp:Button ID="btnSave" runat="server"
            Text="Save"
            OnClick="btnSave_Click" />

        <br /><br />

        <asp:Label ID="lblCookie" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblSession" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblApplication" runat="server"></asp:Label>

    </form>
</body>
</html>