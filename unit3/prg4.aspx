<%@ Page Language="C#" AutoEventWireup="true"
CodeBehind="prg4.aspx.cs"
Inherits="unit3.prg4" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ViewState and QueryString Demo</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>State Management using ViewState & QueryString</h2>

        Enter Name :
        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>

        <br /><br />

        <asp:Button ID="btnViewState"
            runat="server"
            Text="Store in ViewState"
            OnClick="btnViewState_Click" />

        <asp:Button ID="btnQueryString"
            runat="server"
            Text="Go to Next Page"
            OnClick="btnQueryString_Click" />

        <br /><br />

        <asp:Label ID="lblResult" runat="server"></asp:Label>

    </form>
</body>
</html>