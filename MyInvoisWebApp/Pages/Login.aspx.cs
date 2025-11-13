using MyInvoisWebApp.Models;
using MyInvoisWebApp.Services;
using System;
using System.Threading.Tasks;
using System.Web.UI;

namespace MyInvoisWebApp
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Display environment and credential info
                lblEnvironment.Text = "Pre-Production Environment";
                lblClientId.Text = "2f803897-1e4c-4fc9-9853-b99988fa1bc3";
                lblClientSecret.Text = "3d835139-98dc-4718-a3d3-47490b30d064";
                lblScope.Text = "InvoicingAPI";
            }
        }

        protected async void btnGetToken_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear previous messages
                pnlMessage.Visible = false;
                pnlTokenInfo.Visible = false;

                // Call MyInvois service to get access token using client credentials
                var authService = new MyInvoisAuthService();
                var tokenResponse = await authService.GetAccessTokenAsync();

                // Store tokens in session
                Session["AccessToken"] = tokenResponse.AccessToken;
                Session["RefreshToken"] = tokenResponse.RefreshToken;
                Session["TokenExpiry"] = tokenResponse.ExpiryTime;
                Session["TokenType"] = tokenResponse.TokenType;

                // Display token information
                DisplayTokenInfo(tokenResponse);
                ShowMessage("Access token generated successfully! You can now use the API.", true);

                // Enable navigation to dashboard
                btnGoToDashboard.Visible = true;
            }
            catch (Exception ex)
            {
                ShowMessage($"Failed to get access token: {ex.Message}", false);

                // Show specific guidance for common errors
                if (ex.Message.Contains("invalid_client"))
                {
                    ShowMessage("Invalid client credentials. Please check your Client ID and Client Secret.", false);
                }
                else if (ex.Message.Contains("unauthorized_client"))
                {
                    ShowMessage("Client not authorized for this grant type. Please check your application configuration.", false);
                }
            }
        }

        protected async void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                pnlMessage.Visible = false;

                var authService = new MyInvoisAuthService();
                var isConnected = await authService.TestConnectionAsync();

                if (isConnected)
                {
                    ShowMessage("Connection test successful! Your client credentials are valid.", true);
                }
                else
                {
                    ShowMessage("Connection test failed. Please check your credentials and network connection.", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Connection test failed: {ex.Message}", false);
            }
        }

        protected void btnGoToDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("Dashboard.aspx");
        }

        private void DisplayTokenInfo(LoginResponse response)
        {
            if (!string.IsNullOrEmpty(response.AccessToken))
            {
                lblAccessToken.Text = response.AccessToken.Substring(0, Math.Min(50, response.AccessToken.Length)) + "...";
            }
            lblTokenType.Text = response.TokenType;
            lblExpiresIn.Text = $"{response.ExpiresIn} seconds (≈{response.ExpiresIn / 3600} hours)";
            lblScopeInfo.Text = response.Scope;
            if (!string.IsNullOrEmpty(response.RefreshToken))
            {
                lblRefreshToken.Text = response.RefreshToken.Substring(0, Math.Min(50, response.RefreshToken.Length)) + "...";
            }
            else
            {
                lblRefreshToken.Text = "No refresh token provided (common in client_credentials flow)";
            }
            pnlTokenInfo.Visible = true;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = isSuccess ? "message success" : "message error";
            pnlMessage.Visible = true;
        }
    }
}