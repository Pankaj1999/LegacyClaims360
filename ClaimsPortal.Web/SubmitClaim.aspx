<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SubmitClaim.aspx.cs" Inherits="ClaimsPortal.Web.SubmitClaim" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Submit Claim</title>
    <link rel="stylesheet" href="Styles/site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="panel">
            <h2>Submit Claim</h2>
            <label>Policy Number</label>
            <asp:TextBox ID="txtPolicyNumber" runat="server" />
            <label>Claim Amount</label>
            <asp:TextBox ID="txtClaimAmount" runat="server" />
            <label>Description</label>
            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="4" />
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            <asp:Label ID="lblResult" runat="server" CssClass="status" />
        </div>
    </form>
</body>
</html>
