<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ClaimsPortal.Web.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>LegacyClaims360 - Login</title>
    <link rel="stylesheet" href="Styles/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="panel">
            <h2>LegacyClaims360</h2>
            <p>Windows authentication is enabled. Click continue to access the claims dashboard.</p>
            <asp:Button ID="btnContinue" runat="server" Text="Continue" OnClick="btnContinue_Click" />
            <asp:Label ID="lblMessage" runat="server" CssClass="status" />
        </div>
    </form>
</body>
</html>
