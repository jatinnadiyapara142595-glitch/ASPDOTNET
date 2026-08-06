<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="prg1.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width:350px; margin:auto; margin-top:50px;">

        <h2>User Login</h2>

        <asp:Label ID="Label1" runat="server" Text="Username"></asp:Label><br />
        <asp:TextBox ID="txtUsername" runat="server" Width="250"></asp:TextBox>

        <br /><br />

        <asp:Label ID="Label2" runat="server" Text="Password"></asp:Label><br />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="250"></asp:TextBox>

        <br /><br />

        <asp:Button ID="btnLogin" runat="server"
            Text="Login"
            OnClick="btnLogin_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

    </div>
</form>
</body>
</html>
