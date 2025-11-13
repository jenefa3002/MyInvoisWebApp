<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MyInvoisWebApp.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MyInvois API Authentication</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; }
        .button { padding: 10px 20px; background: #007bff; color: white; border: none; cursor: pointer; }
        .button:hover { background: #0056b3; }
        .message { margin-top: 15px; padding: 10px; border-radius: 4px; }
        .success { background: #d4edda; color: #155724; border: 1px solid #c3e6cb; }
        .error { background: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }
        .info-panel { background: #e7f3ff; padding: 15px; margin-bottom: 20px; border-left: 4px solid #007bff; }
        .token-panel { background: #f8f9fa; padding: 15px; margin-top: 20px; border: 1px solid #dee2e6; }
        .credentials-panel { background: #fff3cd; padding: 15px; margin: 10px 0; border: 1px solid #ffeaa7; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>MyInvois API Authentication</h2>
            
            <div class="credentials-panel">
                <h4>Your Credentials:</h4>
                <p><strong>Client ID:</strong> <asp:Label ID="lblClientId" runat="server" Text=""></asp:Label></p>
                <p><strong>Client Secret:</strong> <asp:Label ID="lblClientSecret" runat="server" Text=""></asp:Label></p>
                <p><strong>Scope:</strong> <asp:Label ID="lblScope" runat="server" Text=""></asp:Label></p>
                <p><strong>Environment:</strong> <asp:Label ID="lblEnvironment" runat="server" Text=""></asp:Label></p>
            </div>

            <asp:Button ID="btnGetToken" runat="server" Text="Get Access Token" CssClass="button" OnClick="btnGetToken_Click" />
            <asp:Button ID="btnTestConnection" runat="server" Text="Test Connection" CssClass="button" OnClick="btnTestConnection_Click" />
            <asp:Button ID="btnGoToDashboard" runat="server" Text="Go to Dashboard" CssClass="button" 
                Visible="false" OnClick="btnGoToDashboard_Click" style="margin-left: 10px;" />
            
            <asp:Panel ID="pnlMessage" runat="server" CssClass="message" Visible="false">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </asp:Panel>

            <asp:Panel ID="pnlTokenInfo" runat="server" CssClass="token-panel" Visible="false">
                <h3>Access Token Generated Successfully</h3>
                <p><strong>Access Token:</strong> <asp:Label ID="lblAccessToken" runat="server" Text=""></asp:Label></p>
                <p><strong>Token Type:</strong> <asp:Label ID="lblTokenType" runat="server" Text=""></asp:Label></p>
                <p><strong>Expires In:</strong> <asp:Label ID="lblExpiresIn" runat="server" Text=""></asp:Label></p>
                <p><strong>Scope:</strong> <asp:Label ID="lblScopeInfo" runat="server" Text=""></asp:Label></p>
                <p><strong>Refresh Token:</strong> <asp:Label ID="lblRefreshToken" runat="server" Text=""></asp:Label></p>
            </asp:Panel>
        </div>
    </form>
</body>
</html>