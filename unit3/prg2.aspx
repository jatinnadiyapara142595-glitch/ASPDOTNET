<%@ Page Language="C#" AutoEventWireup="true"
    Theme="MyTheme"
    CodeBehind="Default.aspx.cs"
    Inherits="ThemeDemo.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theme and Skin Demo</title>
    <link href="App_Themes/MyTheme/Style.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <h2>ASP.NET Theme & Skin Example</h2>

        <asp:Label ID="Label1"
            runat="server"
            Text="Welcome to ASP.NET Themes"></asp:Label>

        <br /><br />

        <asp:Button ID="Button1"
            runat="server"
            Text="Click Here" />

    </form>
</body>
</html>