using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;
using MyInvoisWebApp.Services;
using MyInvoisWebApp.Models;

namespace MyInvoisWebApp
{
    public partial class Dashboard : Page
    {
        private MyInvoisApiService _apiService;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["AccessToken"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                _apiService = new MyInvoisApiService(Session["AccessToken"]?.ToString());
                DisplayUserInfo();
            }
            else
            {
                _apiService = new MyInvoisApiService(Session["AccessToken"]?.ToString());
            }
        }

        private void DisplayUserInfo()
        {
            lblWelcome.Text = $"Welcome! Token is active.";
            var token = Session["AccessToken"]?.ToString();
            if (!string.IsNullOrEmpty(token))
            {
                lblAccessToken.Text = token.Substring(0, Math.Min(30, token.Length)) + "...";
            }
            lblTokenExpiry.Text = Session["TokenExpiry"]?.ToString() ?? "Unknown";
        }

        protected async void btnRefreshToken_Click(object sender, EventArgs e)
        {
            try
            {
                var refreshToken = Session["RefreshToken"]?.ToString();
                if (string.IsNullOrEmpty(refreshToken))
                {
                    ShowMessage("No refresh token available. Please login again.", false);
                    return;
                }

                var authService = new MyInvoisAuthService();
                var newTokens = await authService.RefreshTokenAsync(refreshToken);

                Session["AccessToken"] = newTokens.AccessToken;
                Session["RefreshToken"] = newTokens.RefreshToken;
                Session["TokenExpiry"] = newTokens.ExpiryTime;

                _apiService = new MyInvoisApiService(newTokens.AccessToken);
                DisplayUserInfo();
                ShowMessage("Token refreshed successfully!", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Token refresh failed: {ex.Message}. Please login again.", false);
                Session.Clear();
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }

        // 1. Login as Intermediary System
        protected async void btnLoginIntermediary_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await _apiService.LoginAsIntermediaryAsync();
                txtIntermediaryResponse.Text = FormatJson(response);
                ShowMessage("Intermediary login successful!", true);
            }
            catch (Exception ex)
            {
                txtIntermediaryResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Intermediary login failed: {ex.Message}", false);
            }
        }

        // 2. Get All Document Types
        protected async void btnGetDocumentTypes_Click(object sender, EventArgs e)
        {
            try
            {
                int? pageSize = null;
                int? pageNumber = null;

                if (!string.IsNullOrEmpty(txtPageSize.Text) && int.TryParse(txtPageSize.Text, out int size))
                    pageSize = size;

                if (!string.IsNullOrEmpty(txtPageNumber.Text) && int.TryParse(txtPageNumber.Text, out int number))
                    pageNumber = number;

                var response = await _apiService.GetDocumentTypesAsync(pageSize, pageNumber);
                txtDocumentTypesResponse.Text = FormatJson(response);
                ShowMessage("Document types retrieved successfully!", true);
            }
            catch (Exception ex)
            {
                txtDocumentTypesResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Failed to get document types: {ex.Message}", false);
            }
        }

        // 3. Get Specific Document Type
        protected async void btnGetDocumentType_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDocumentTypeId.Text))
                {
                    ShowMessage("Please enter a Document Type ID", false);
                    return;
                }

                var response = await _apiService.GetDocumentTypeAsync(txtDocumentTypeId.Text.Trim());
                txtDocumentTypesResponse.Text = FormatJson(response);
                ShowMessage("Document type retrieved successfully!", true);
            }
            catch (Exception ex)
            {
                txtDocumentTypesResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Failed to get document type: {ex.Message}", false);
            }
        }

        // 4. Get Document Type Version
        protected async void btnGetDocumentTypeVersion_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtDocTypeVersionId.Text) || string.IsNullOrEmpty(txtVersion.Text))
                {
                    ShowMessage("Please enter both Document Type ID and Version", false);
                    return;
                }

                var response = await _apiService.GetDocumentTypeVersionAsync(txtDocTypeVersionId.Text.Trim(), txtVersion.Text.Trim());
                txtDocumentTypesResponse.Text = FormatJson(response);
                ShowMessage("Document type version retrieved successfully!", true);
            }
            catch (Exception ex)
            {
                txtDocumentTypesResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Failed to get document type version: {ex.Message}", false);
            }
        }

        // 5. Get Notifications
        protected async void btnGetNotifications_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await _apiService.GetNotificationsAsync();
                txtNotificationsResponse.Text = FormatJson(response);
                ShowMessage("Notifications retrieved successfully!", true);
            }
            catch (Exception ex)
            {
                txtNotificationsResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Failed to get notifications: {ex.Message}", false);
            }
        }

        // 6. Custom API Call
        protected async void btnCustomCall_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtCustomEndpoint.Text))
                {
                    ShowMessage("Please enter an API endpoint", false);
                    return;
                }

                var method = ddlHttpMethod.SelectedValue;
                var endpoint = txtCustomEndpoint.Text.Trim();
                var requestBody = txtRequestBody.Text.Trim();

                var response = await _apiService.MakeCustomApiCallAsync(endpoint, method, requestBody);
                txtCustomResponse.Text = FormatJson(response);
                ShowMessage("Custom API call completed successfully!", true);
            }
            catch (Exception ex)
            {
                txtCustomResponse.Text = $"Error: {ex.Message}";
                ShowMessage($"Custom API call failed: {ex.Message}", false);
            }
        }
        // Page Load - Set default date
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (!IsPostBack)
        //    {
        //        if (Session["AccessToken"] == null)
        //        {
        //            Response.Redirect("Login.aspx");
        //            return;
        //        }

        //        _apiService = new MyInvoisApiService(Session["AccessToken"]?.ToString());
        //        DisplayUserInfo();

        //        // Set default date to today
        //        txtIssueDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        //        txtIssueTime.Text = DateTime.Now.ToString("HH:mm");
        //    }
        //    else
        //    {
        //        _apiService = new MyInvoisApiService(Session["AccessToken"]?.ToString());
        //    }
        //}

        // Add Line Item
        protected void btnAddLineItem_Click(object sender, EventArgs e)
        {
            // This would require dynamic controls - for simplicity, we'll use static items
            // In a real application, you'd use UpdatePanel or JavaScript to add dynamic rows
            ShowMessage("For multiple items, please modify the unit price and quantity accordingly.", true);
        }

        // Preview JSON
        protected void btnPreviewJSON_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm())
                {
                    ShowMessage("Please fill in all required fields", false);
                    return;
                }

                var jsonData = GenerateDocumentJson();
                txtJsonPreview.Text = FormatJson(jsonData);
                ShowMessage("JSON preview generated successfully!", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error generating JSON: {ex.Message}", false);
            }
        }

        // Submit Document
        protected async void btnSubmitDocument_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm())
                {
                    ShowMessage("Please fill in all required fields", false);
                    return;
                }

                var jsonData = GenerateDocumentJson();

                // Show the JSON being sent
                txtJsonPreview.Text = FormatJson(jsonData);

                // Submit to MyInvois API
                var submissionResult = await _apiService.SubmitDocumentAsync(jsonData);
                txtSubmissionResponse.Text = FormatJson(submissionResult);

                // Store submission ID
                var responseObj = Newtonsoft.Json.Linq.JObject.Parse(submissionResult);
                var submissionId = responseObj["submissionId"]?.ToString();

                if (!string.IsNullOrEmpty(submissionId))
                {
                    Session["LastSubmissionId"] = submissionId;
                    ShowMessage($"✅ Document submitted successfully! Submission ID: {submissionId}", true);
                }
                else
                {
                    ShowMessage("Document submitted but no submission ID returned", true);
                }
            }
            catch (Exception ex)
            {
                txtSubmissionResponse.Text = $"Error during submission: {ex.Message}";
                ShowMessage($"❌ Submission failed: {ex.Message}", false);
            }
        }

        // Clear Form
        protected void btnClearForm_Click(object sender, EventArgs e)
        {
            txtDocumentId.Text = "";
            txtSellerName.Text = "";
            txtSellerTIN.Text = "";
            txtBuyerName.Text = "";
            txtBuyerTIN.Text = "";
            txtItemDesc1.Text = "";
            txtItemQty1.Text = "1";
            txtUnitPrice1.Text = "0.00";
            txtJsonPreview.Text = "";
            txtSubmissionResponse.Text = "";
            ShowMessage("Form cleared", true);
        }

        // Generate JSON from form data
        private string GenerateDocumentJson()
        {
            var document = new
            {
                documents = new[]
                {
            new
            {
                id = txtDocumentId.Text.Trim(),
                issueDateTime = $"{txtIssueDate.Text}T{txtIssueTime.Text}:00Z",
                documentType = ddlDocumentType.SelectedValue,
                currency = ddlCurrency.SelectedValue,
                seller = new
                {
                    name = txtSellerName.Text.Trim(),
                    tin = txtSellerTIN.Text.Trim()
                },
                buyer = new
                {
                    name = txtBuyerName.Text.Trim(),
                    tin = txtBuyerTIN.Text.Trim()
                },
                lines = new[]
                {
                    new
                    {
                        description = txtItemDesc1.Text.Trim(),
                        quantity = decimal.Parse(txtItemQty1.Text),
                        unitPrice = decimal.Parse(txtUnitPrice1.Text),
                        totalAmount = decimal.Parse(txtItemQty1.Text) * decimal.Parse(txtUnitPrice1.Text)
                    }
                },
                totalAmount = decimal.Parse(txtItemQty1.Text) * decimal.Parse(txtUnitPrice1.Text)
            }
        }
            };

            return Newtonsoft.Json.JsonConvert.SerializeObject(document, Newtonsoft.Json.Formatting.Indented);
        }

        // Validate form data
        private bool ValidateForm()
        {
            if (string.IsNullOrEmpty(txtDocumentId.Text)) return false;
            if (string.IsNullOrEmpty(txtIssueDate.Text)) return false;
            if (string.IsNullOrEmpty(txtIssueTime.Text)) return false;
            if (string.IsNullOrEmpty(ddlDocumentType.SelectedValue)) return false;
            if (string.IsNullOrEmpty(txtSellerName.Text)) return false;
            if (string.IsNullOrEmpty(txtSellerTIN.Text)) return false;
            if (string.IsNullOrEmpty(txtBuyerName.Text)) return false;
            if (string.IsNullOrEmpty(txtBuyerTIN.Text)) return false;
            if (string.IsNullOrEmpty(txtItemDesc1.Text)) return false;
            if (string.IsNullOrEmpty(txtItemQty1.Text) || !decimal.TryParse(txtItemQty1.Text, out _)) return false;
            if (string.IsNullOrEmpty(txtUnitPrice1.Text) || !decimal.TryParse(txtUnitPrice1.Text, out _)) return false;

            return true;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "success" : "error";
        }

        private string FormatJson(string json)
        {
            try
            {
                if (string.IsNullOrEmpty(json)) return json;

                var parsedJson = JsonConvert.DeserializeObject(json);
                return JsonConvert.SerializeObject(parsedJson, Formatting.Indented);
            }
            catch
            {
                return json; // Return as-is if not valid JSON
            }
        }
    }
}