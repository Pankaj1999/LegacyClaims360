<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ClaimsPortal.Web.Dashboard" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Claims Dashboard</title>
    <link rel="stylesheet" href="Styles/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="panel">
            <h2>Claims Dashboard</h2>
            <asp:Label ID="lblWelcome" runat="server" />
            <ul>
                <li><a href="SubmitClaim.aspx">Submit New Claim</a></li>
                <li><a href="SearchClaims.aspx">Search Existing Claims</a></li>
            </ul>
            <asp:Label ID="lblNode" runat="server" CssClass="status" />
        </div>
    </form>
</body>
</html>
