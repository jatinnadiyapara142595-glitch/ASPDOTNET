<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="prg5.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Login</title>
</head>
<body>
    <form id="form1" runat="server">

    <div style="width:350px;margin:auto;margin-top:80px;">

        <h2>Admin Login</h2>

        Username<br />

        <asp:TextBox ID="txtUser" runat="server"></asp:TextBox>

        <br /><br />

        Password<br />

        <asp:TextBox ID="txtPassword"
            runat="server"
            TextMode="Password"></asp:TextBox>

        <br /><br />

        <asp:Button ID="btnLogin"
            runat="server"
            Text="Login"
            OnClick="btnLogin_Click" />

        <br /><br />

        <asp:Label ID="lblMessage"
            runat="server"></asp:Label>

    </div>

    </form>
</body>
</html>