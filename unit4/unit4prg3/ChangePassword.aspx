<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="prg3.ChangePassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="width:400px; margin:auto; margin-top:50px;">

        <h2>Change Password</h2>

        User ID (Email):<br />
        <asp:TextBox ID="txtUserId" runat="server"></asp:TextBox>

        <br /><br />

        Current Password:<br />
        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password"></asp:TextBox>

        <br /><br />

        New Password:<br />
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox>

        <br /><br />

        <asp:Button ID="btnChange" runat="server"
            Text="Change Password"
            OnClick="btnChange_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

    </div>
</form>
</body>
</html>
