using MyInvoisWebApp.Models;
using MyInvoisWebApp.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;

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

                // Set default dates for search
                txtIssueDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                txtIssueTime.Text = DateTime.Now.ToString("HH:mm");
                txtFromDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                // Load recent submissions
                LoadRecentSubmissions();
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
            decimal quantity = decimal.Parse(string.IsNullOrEmpty(txtItemQty1.Text) ? "1" : txtItemQty1.Text);
            decimal unitPrice = decimal.Parse(string.IsNullOrEmpty(txtUnitPrice1.Text) ? "0" : txtUnitPrice1.Text);
            decimal taxRate = decimal.Parse(string.IsNullOrEmpty(txtTaxRate1.Text) ? "0" : txtTaxRate1.Text);

            decimal lineTotal = quantity * unitPrice;
            decimal taxAmount = lineTotal * (taxRate / 100);
            decimal totalAmount = lineTotal + taxAmount;

            var document = new
            {
                documents = new[]
                {
            new
            {
                id = txtDocumentId.Text.Trim(),
                issueDateTime = $"{txtIssueDate.Text}T{txtIssueTime.Text}:00Z",
                dueDate = string.IsNullOrEmpty(txtDueDate.Text) ? null : $"{txtDueDate.Text}T00:00:00Z",
                invoiceType = ddlInvoiceType.SelectedValue,
                documentType = ddlDocumentType.SelectedValue,
                documentTypeVersion = "1.0", // Required by MyInvois
                currency = ddlCurrency.SelectedValue,
                currencyRate = string.IsNullOrEmpty(txtCurrencyRate.Text) ? null : (decimal?)decimal.Parse(txtCurrencyRate.Text),
                
                // Seller Information
                seller = new
                {
                    name = txtSellerName.Text.Trim(),
                    tin = txtSellerTIN.Text.Trim(),
                    address = new
                    {
                        street = txtSellerStreet.Text.Trim(),
                        city = txtSellerCity.Text.Trim(),
                        country = ddlSellerCountry.SelectedValue
                    }
                },
                
                // Buyer Information  
                buyer = new
                {
                    name = txtBuyerName.Text.Trim(),
                    tin = txtBuyerTIN.Text.Trim(),
                    address = new
                    {
                        street = txtBuyerStreet.Text.Trim(),
                        city = txtBuyerCity.Text.Trim(),
                        country = ddlBuyerCountry.SelectedValue
                    }
                },
                
                // Line Items
                lines = new[]
                {
                    new
                    {
                        description = txtItemDesc1.Text.Trim(),
                        quantity = quantity,
                        unitPrice = unitPrice,
                        taxCategory = ddlTaxCategory1.SelectedValue,
                        taxRate = taxRate,
                        taxAmount = taxAmount,
                        totalAmount = lineTotal
                    }
                },
                
                // Payment Information
                payment = new
                {
                    method = ddlPaymentMethod.SelectedValue,
                    terms = txtPaymentTerms.Text.Trim()
                },
                
                // Totals
                totalAmount = totalAmount,
                taxAmount = taxAmount,
                netAmount = lineTotal
            }
        }
            };

            return Newtonsoft.Json.JsonConvert.SerializeObject(document);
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
        // Page Load - Initialize status check
        

        // Quick Status Check
        protected async void btnQuickStatus_Click(object sender, EventArgs e)
        {
            try
            {
                var submissionId = txtSubmissionId.Text.Trim();
                if (string.IsNullOrEmpty(submissionId))
                {
                    ShowMessage("Please enter a Submission ID", false);
                    return;
                }

                await CheckDocumentStatus(submissionId);
            }
            catch (Exception ex)
            {
                ShowMessage($"Status check failed: {ex.Message}", false);
            }
        }

        // Use Last Submission
        protected void btnUseLastSubmission_Click(object sender, EventArgs e)
        {
            var lastSubmissionId = Session["LastSubmissionId"]?.ToString();
            if (!string.IsNullOrEmpty(lastSubmissionId))
            {
                txtSubmissionId.Text = lastSubmissionId;
                ShowMessage("Last submission ID loaded", true);
            }
            else
            {
                ShowMessage("No recent submission found", false);
            }
        }

        // Advanced Search
        protected async void btnAdvancedSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var documentId = txtSearchDocId.Text.Trim();
                var fromDate = txtFromDate.Text;
                var toDate = txtToDate.Text;

                // This would call a search endpoint if available
                // For now, we'll show a message
                ShowMessage("Advanced search functionality would be implemented here", true);

                // If we have a document ID, try to get its status
                if (!string.IsNullOrEmpty(documentId))
                {
                    // Note: This might require a different endpoint to search by document ID
                    ShowMessage($"Searching for document: {documentId}", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Search failed: {ex.Message}", false);
            }
        }

        // Check Document Status
        private async Task CheckDocumentStatus(string submissionId)
        {
            try
            {
                var statusResult = await _apiService.GetDocumentStatusAsync(submissionId);
                txtStatusResponse.Text = FormatJson(statusResult);

                // Parse and display status summary
                DisplayStatusSummary(statusResult, submissionId);

                // Add to recent submissions tracking
                UpdateRecentSubmission(submissionId, statusResult);

                ShowMessage($"Status retrieved for Submission ID: {submissionId}", true);
            }
            catch (Exception ex)
            {
                txtStatusResponse.Text = $"Error checking status: {ex.Message}";
                ShowMessage($"Status check failed: {ex.Message}", false);
            }
        }

        // Display Status Summary
        private void DisplayStatusSummary(string statusJson, string submissionId)
        {
            try
            {
                var statusObj = Newtonsoft.Json.Linq.JObject.Parse(statusJson);

                // Show summary panel
                statusSummary.Visible = true;

                lblStatusSubmissionId.Text = submissionId;
                lblStatusDocId.Text = statusObj["documentId"]?.ToString() ?? "N/A";
                lblStatusUUID.Text = statusObj["uuid"]?.ToString() ?? "N/A";

                var status = statusObj["status"]?.ToString() ?? "Unknown";
                lblStatus.Text = status;

                // Color code the status
                switch (status.ToLower())
                {
                    case "submitted":
                    case "processed":
                        lblStatus.Style["color"] = "#28a745";
                        break;
                    case "pending":
                    case "processing":
                        lblStatus.Style["color"] = "#ffc107";
                        break;
                    case "failed":
                    case "rejected":
                    case "cancelled":
                        lblStatus.Style["color"] = "#dc3545";
                        break;
                    default:
                        lblStatus.Style["color"] = "#6c757d";
                        break;
                }

                lblStatusSubmitted.Text = statusObj["submittedDateTime"]?.ToString() ?? DateTime.Now.ToString();
                lblStatusUpdated.Text = statusObj["lastUpdatedDateTime"]?.ToString() ?? DateTime.Now.ToString();

                // Create timeline (mock data - adjust based on actual API response)
                var timeline = new List<dynamic>
        {
            new { Status = "Submitted", Timestamp = DateTime.Now.AddMinutes(-30).ToString("yyyy-MM-dd HH:mm"), Description = "Document submitted to MyInvois" },
            new { Status = "Processing", Timestamp = DateTime.Now.AddMinutes(-20).ToString("yyyy-MM-dd HH:mm"), Description = "Document validation in progress" },
            new { Status = status, Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), Description = "Current status" }
        };

                rptStatusTimeline.DataSource = timeline;
                rptStatusTimeline.DataBind();
                statusTimeline.Visible = true;
            }
            catch (Exception ex)
            {
                // If parsing fails, just show the raw JSON
                statusSummary.Visible = false;
                statusTimeline.Visible = false;
            }
        }

        // Update Recent Submission
        private void UpdateRecentSubmission(string submissionId, string statusJson)
        {
            try
            {
                var statusObj = Newtonsoft.Json.Linq.JObject.Parse(statusJson);
                var documentId = statusObj["documentId"]?.ToString() ?? "Unknown";
                var status = statusObj["status"]?.ToString() ?? "Unknown";

                var submissions = Session["RecentSubmissions"] as List<SubmissionRecord> ?? new List<SubmissionRecord>();

                // Update existing or add new
                var existing = submissions.FirstOrDefault(s => s.SubmissionId == submissionId);
                if (existing != null)
                {
                    existing.Status = status;
                    existing.LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                }
                else
                {
                    submissions.Add(new SubmissionRecord
                    {
                        SubmissionId = submissionId,
                        DocumentId = documentId,
                        Status = status,
                        SubmitDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                        LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                    });
                }

                // Keep only last 20 submissions
                if (submissions.Count > 20)
                    submissions = submissions.Take(20).ToList();

                Session["RecentSubmissions"] = submissions;
                LoadRecentSubmissions();
            }
            catch
            {
                // Ignore errors in tracking
            }
        }

        // Load Recent Submissions to Grid
        private void LoadRecentSubmissions()
        {
            var submissions = Session["RecentSubmissions"] as List<SubmissionRecord> ?? new List<SubmissionRecord>();
            gvRecentSubmissions.DataSource = submissions;
            gvRecentSubmissions.DataBind();
        }

        // Grid View Row Command
        protected async void gvRecentSubmissions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CheckStatus")
            {
                var submissionId = e.CommandArgument.ToString();
                txtSubmissionId.Text = submissionId;
                await CheckDocumentStatus(submissionId);
            }
        }

        // Refresh Submissions List
        protected void btnRefreshSubmissions_Click(object sender, EventArgs e)
        {
            LoadRecentSubmissions();
            ShowMessage("Submissions list refreshed", true);
        }

        // Clear History
        protected void btnClearHistory_Click(object sender, EventArgs e)
        {
            Session["RecentSubmissions"] = new List<SubmissionRecord>();
            LoadRecentSubmissions();
            ShowMessage("History cleared", true);
        }

        // View Raw Response
        protected void btnViewRawResponse_Click(object sender, EventArgs e)
        {
            // Already displayed in txtStatusResponse
            ShowMessage("Raw response is displayed above", true);
        }

        // Download Response as JSON
        protected void btnDownloadResponse_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtStatusResponse.Text))
            {
                Response.Clear();
                Response.ContentType = "application/json";
                Response.AppendHeader("Content-Disposition", "attachment; filename=status_response.json");
                Response.Write(txtStatusResponse.Text);
                Response.End();
            }
            else
            {
                ShowMessage("No response data to download", false);
            }
        }

        // Submission Record Class
        public class SubmissionRecord
        {
            public string SubmissionId { get; set; }
            public string DocumentId { get; set; }
            public string Status { get; set; }
            public string SubmitDate { get; set; }
            public string LastUpdated { get; set; }
        }
    }
}