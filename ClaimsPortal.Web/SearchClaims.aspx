<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchClaims.aspx.cs" Inherits="ClaimsPortal.Web.SearchClaims" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Search Claims</title>
    <link rel="stylesheet" href="Styles/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="panel">
            <h2>Search Claims</h2>
            <label>Claim Number</label>
            <asp:TextBox ID="txtClaimNumber" runat="server" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField HeaderText="Claim #" DataField="ClaimNumber" />
                    <asp:BoundField HeaderText="Status" DataField="Status" />
                    <asp:BoundField HeaderText="Last Updated" DataField="LastUpdated" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
