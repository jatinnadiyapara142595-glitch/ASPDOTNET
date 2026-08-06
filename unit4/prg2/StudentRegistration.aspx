<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentRegistration.aspx.cs" Inherits="prg2.StudentRegistration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Registration</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:400px;margin:auto;margin-top:50px;">

            <h2>Student Registration</h2>

            Name:<br />
            <asp:TextBox ID="txtName" runat="server" Width="250"></asp:TextBox>

            <br /><br />

            Email:<br />
            <asp:TextBox ID="txtEmail" runat="server" Width="250"></asp:TextBox>

            <br /><br />

            Mobile:<br />
            <asp:TextBox ID="txtMobile" runat="server" Width="250"></asp:TextBox>

            <br /><br />

            Course:<br />
            <asp:TextBox ID="txtCourse" runat="server" Width="250"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnSubmit"
                runat="server"
                Text="Register"
                OnClick="btnSubmit_Click" />

            <br /><br />

            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

        </div>
    </form>
</body>
</html>