<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/Site.master"
    CodeBehind="Default.aspx.cs"
    Inherits="MasterPageDemo.Default" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <h2>Welcome to Our Website</h2>

    <p>
        This is the Home Page using ASP.NET Master Page.
    </p>

    <asp:Button ID="Button1"
        runat="server"
        Text="Learn More" />

</asp:Content>