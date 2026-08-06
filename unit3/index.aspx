<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSSDemo.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CSS Demo</title>

    <!-- External CSS -->
    <link href="Style.css" rel="stylesheet" type="text/css" />

    <!-- Internal CSS -->
    <style>
        h2 {
            color: blue;
            text-align: center;
        }

        .box {
            width: 300px;
            padding: 15px;
            border: 2px solid black;
            margin: auto;
            background-color: lightyellow;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <h2>ASP.NET CSS Demonstration</h2>

        <div class="box">
            <!-- Inline CSS -->
            <p style="color:red; font-size:18px;">
                This text uses Inline CSS.
            </p>

            <!-- External CSS -->
            <asp:Label ID="Label1" runat="server"
                CssClass="externalStyle"
                Text="This text uses External CSS">
            </asp:Label>
        </div>

    </form>
</body>
</html>