<%@ Page Title="Web.config Demo" Language="C#" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="WebConfigDemo.Default" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Web.config Demo</title>
    <style type="text/css">
        body { font-family: Segoe UI, Arial, sans-serif; margin: 30px; }
        table { border-collapse: collapse; width: 100%; max-width: 750px; }
        th, td { border: 1px solid #ccc; padding: 8px 12px; text-align: left; }
        th { background: #2c3e50; color: #fff; }
        tr:nth-child(even) { background: #f7f9f9; }
        code { background: #eee; padding: 1px 4px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Reading Web.config Tags at Runtime</h2>
        <p>This page reads several &lt;system.web&gt; and custom sections directly from
           <code>Web.config</code> using <code>System.Configuration.ConfigurationManager</code>
           and <code>WebConfigurationManager</code>.</p>

        <h3>&lt;appSettings&gt;</h3>
        <asp:GridView ID="gvAppSettings" runat="server" AutoGenerateColumns="false" CellPadding="4">
            <Columns>
                <asp:BoundField DataField="Key" HeaderText="Key" />
                <asp:BoundField DataField="Value" HeaderText="Value" />
            </Columns>
        </asp:GridView>

        <h3>&lt;connectionStrings&gt;</h3>
        <asp:Label ID="lblConnStr" runat="server" />

        <h3>&lt;compilation&gt;</h3>
        <asp:Label ID="lblCompilation" runat="server" />

        <h3>&lt;customErrors&gt;</h3>
        <asp:Label ID="lblCustomErrors" runat="server" />

        <h3>&lt;sessionState&gt;</h3>
        <asp:Label ID="lblSessionState" runat="server" />
    </form>
</body>
</html>
