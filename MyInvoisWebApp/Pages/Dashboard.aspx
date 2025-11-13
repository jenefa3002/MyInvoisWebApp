<%@ Page Language="C#" Async="true" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MyInvoisWebApp.Dashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MyInvois API Dashboard</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .button { padding: 8px 16px; margin: 5px; background: #007bff; color: white; border: none; cursor: pointer; border-radius: 4px; }
        .button:hover { background: #0056b3; }
        .button-secondary { background: #6c757d; }
        .button-secondary:hover { background: #545b62; }
        .info-panel { background: #f8f9fa; padding: 15px; margin: 10px 0; border: 1px solid #dee2e6; border-radius: 4px; }
        .api-panel { background: #e7f3ff; padding: 15px; margin: 15px 0; border: 1px solid #b8daff; border-radius: 4px; }
        .success { color: #155724; background: #d4edda; padding: 10px; margin: 10px 0; border-radius: 4px; }
        .error { color: #721c24; background: #f8d7da; padding: 10px; margin: 10px 0; border-radius: 4px; }
        .response-area { width: 100%; height: 300px; font-family: Consolas, monospace; font-size: 12px; margin: 10px 0; }
        .input-field { padding: 8px; margin: 5px; width: 300px; border: 1px solid #ccc; border-radius: 4px; }
        .section { margin: 20px 0; padding: 15px; border: 1px solid #ddd; border-radius: 4px; }
        .section h3 { margin-top: 0; color: #333; }
        .gridview {
            border: 1px solid #ddd;
            margin: 10px 0;
        }
        .gridview th {
            background: #007bff;
            color: white;
            padding: 8px;
            text-align: left;
        }
        .gridview td {
            padding: 8px;
            border-bottom: 1px solid #ddd;
        }
        .gridview tr:nth-child(even) {
            background: #f9f9f9;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>MyInvois</h1>
            
            <!-- Token Information -->
            <!--div class="info-panel">
                <h3>Token Information</h3>
                <asp:Label ID="lblWelcome" runat="server" Text="" Font-Bold="true"></asp:Label><br />
                <strong>Access Token:</strong> <asp:Label ID="lblAccessToken" runat="server" Text=""></asp:Label><br />
                <strong>Token Expiry:</strong> <asp:Label ID="lblTokenExpiry" runat="server" Text=""></asp:Label>
            </!--div>

            <!-- Token Management -->
            <div><!--
                <asp:Button ID="btnRefreshToken" runat="server" Text="Refresh Token" CssClass="button" OnClick="btnRefreshToken_Click" />
                --><asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="button button-secondary" OnClick="btnLogout_Click" />
            </div>

            <asp:Label ID="lblMessage" runat="server" Text="" CssClass=""></asp:Label>

            <!-- Login as Intermediary System -->
            <!--div class="section">
                <h3>1. Login as Intermediary System</h3>
                <p>Get token for intermediary system access</p>
                <asp:Button ID="btnLoginIntermediary" runat="server" Text="Login as Intermediary" CssClass="button" OnClick="btnLoginIntermediary_Click" />
                <asp:TextBox ID="txtIntermediaryResponse" runat="server" TextMode="MultiLine" CssClass="response-area" ReadOnly="true"></asp:TextBox>
            </!--div>

            <!-- Document Types -->
            <!--div class="section">
                <h3>2. Document Types API</h3>
                
                <div style="margin: 10px 0;">
                    <asp:Button ID="btnGetDocumentTypes" runat="server" Text="Get All Document Types" CssClass="button" OnClick="btnGetDocumentTypes_Click" />
                    <asp:TextBox ID="txtPageSize" runat="server" CssClass="input-field" placeholder="Page Size (optional)"></asp:TextBox>
                    <asp:TextBox ID="txtPageNumber" runat="server" CssClass="input-field" placeholder="Page Number (optional)"></asp:TextBox>
                </div>

                <div style="margin: 10px 0;">
                    <asp:TextBox ID="txtDocumentTypeId" runat="server" CssClass="input-field" placeholder="Document Type ID"></asp:TextBox>
                    <asp:Button ID="btnGetDocumentType" runat="server" Text="Get Specific Document Type" CssClass="button" OnClick="btnGetDocumentType_Click" />
                </div>

                <div style="margin: 10px 0;">
                    <asp:TextBox ID="txtDocTypeVersionId" runat="server" CssClass="input-field" placeholder="Document Type ID"></asp:TextBox>
                    <asp:TextBox ID="txtVersion" runat="server" CssClass="input-field" placeholder="Version"></asp:TextBox>
                    <asp:Button ID="btnGetDocumentTypeVersion" runat="server" Text="Get Document Type Version" CssClass="button" OnClick="btnGetDocumentTypeVersion_Click" />
                </div>

                <asp:TextBox ID="txtDocumentTypesResponse" runat="server" TextMode="MultiLine" CssClass="response-area" ReadOnly="true"></asp:TextBox>
            </!--div>

            <!-- Notifications -->
            <!--div class="section">
                <h3>3. Notifications API</h3>
                <p>Get system notifications</p>
                <asp:Button ID="btnGetNotifications" runat="server" Text="Get Notifications" CssClass="button" OnClick="btnGetNotifications_Click" />
                <asp:TextBox ID="txtNotificationsResponse" runat="server" TextMode="MultiLine" CssClass="response-area" ReadOnly="true"></asp:TextBox>
            </div>

            <!-- Custom API Call -->
            <!--div class="section">
                <h3>4. Custom API Call(For testing the api endpoint only!!))</h3>
                <asp:TextBox ID="txtCustomEndpoint" runat="server" CssClass="input-field" Width="500px" 
                    placeholder="Enter API endpoint (e.g., /api/v1.0/documents)"></asp:TextBox>
                <asp:DropDownList ID="ddlHttpMethod" runat="server" CssClass="input-field">
                    <asp:ListItem Value="GET">GET</asp:ListItem>
                    <asp:ListItem Value="POST">POST</asp:ListItem>
                    <asp:ListItem Value="PUT">PUT</asp:ListItem>
                    <asp:ListItem Value="DELETE">DELETE</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnCustomCall" runat="server" Text="Make API Call" CssClass="button" OnClick="btnCustomCall_Click" />
                <br />
                <asp:TextBox ID="txtRequestBody" runat="server" TextMode="MultiLine" Width="100%" Height="100px" 
                    placeholder="Request Body (for POST/PUT)"></asp:TextBox>
                <asp:TextBox ID="txtCustomResponse" runat="server" TextMode="MultiLine" CssClass="response-area" ReadOnly="true"></asp:TextBox>
            </!--div>
            <!-- Add this to your existing Dashboard.aspx -->

<!-- Document Submission Form -->
<!-- Complete Document Submission Form -->
<div class="section">
    <h3>📄 Submit New Invoice Document</h3>
    
    <!-- Document Basic Information -->
    <div class="form-section">
        <h4>📋 Document Basic Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 250px;"><strong>Document ID *:</strong></td>
                <td>
                    <asp:TextBox ID="txtDocumentId" runat="server" CssClass="input-field" 
                        placeholder="INV-2024-001" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Issue Date *:</strong></td>
                <td>
                    <asp:TextBox ID="txtIssueDate" runat="server" CssClass="input-field" 
                        TextMode="Date" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Issue Time *:</strong></td>
                <td>
                    <asp:TextBox ID="txtIssueTime" runat="server" CssClass="input-field" 
                        TextMode="Time" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Due Date:</strong></td>
                <td>
                    <asp:TextBox ID="txtDueDate" runat="server" CssClass="input-field" 
                        TextMode="Date" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Invoice Type *:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlInvoiceType" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="">-- Select Invoice Type --</asp:ListItem>
                        <asp:ListItem Value="0100000">0100000 - Standard Invoice</asp:ListItem>
                        <asp:ListItem Value="0200000">0200000 - Simplified Invoice</asp:ListItem>
                        <asp:ListItem Value="0300000">0300000 - Credit Note</asp:ListItem>
                        <asp:ListItem Value="0400000">0400000 - Debit Note</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td><strong>Document Type *:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="">-- Select Document Type --</asp:ListItem>
                        <asp:ListItem Value="388b2c70-2504-4b7c-8f04-8c5a0cb14f1e">Commercial Invoice</asp:ListItem>
                        <asp:ListItem Value="b6c4c3d8-58cb-4f5c-8f5c-5c5c5c5c5c5c">Tax Invoice</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td><strong>Currency *:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="MYR">MYR - Malaysian Ringgit</asp:ListItem>
                        <asp:ListItem Value="USD">USD - US Dollar</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td><strong>Currency Rate:</strong></td>
                <td>
                    <asp:TextBox ID="txtCurrencyRate" runat="server" CssClass="input-field" 
                        Text="1.0" Width="300px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </div>

    <!-- Seller Information -->
    <div class="form-section">
        <h4>🏢 Seller Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 250px;"><strong>Seller Name *:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerName" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Seller TIN *:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerTIN" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Seller Street:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerStreet" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Seller City:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerCity" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Seller Country:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlSellerCountry" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="MY">Malaysia</asp:ListItem>
                        <asp:ListItem Value="SG">Singapore</asp:ListItem>
                        <asp:ListItem Value="US">United States</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
    </div>

    <!-- Buyer Information -->
    <div class="form-section">
        <h4>👥 Buyer Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 250px;"><strong>Buyer Name *:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerName" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Buyer TIN *:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerTIN" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Buyer Street:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerStreet" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Buyer City:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerCity" runat="server" CssClass="input-field" 
                        Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Buyer Country:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlBuyerCountry" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="MY">Malaysia</asp:ListItem>
                        <asp:ListItem Value="SG">Singapore</asp:ListItem>
                        <asp:ListItem Value="US">United States</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
    </div>

    <!-- Line Items with Tax Information -->
    <div class="form-section">
        <h4>📦 Line Items & Tax Information</h4>
        <div class="line-item" style="border: 1px solid #ddd; padding: 15px; margin: 10px 0;">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 150px;"><strong>Item Description *:</strong></td>
                    <td>
                        <asp:TextBox ID="txtItemDesc1" runat="server" CssClass="input-field" 
                            Width="400px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td><strong>Quantity *:</strong></td>
                    <td>
                        <asp:TextBox ID="txtItemQty1" runat="server" CssClass="input-field" 
                            TextMode="Number" step="0.01" Width="200px" Text="1"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td><strong>Unit Price *:</strong></td>
                    <td>
                        <asp:TextBox ID="txtUnitPrice1" runat="server" CssClass="input-field" 
                            TextMode="Number" step="0.01" Width="200px" Text="0.00"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td><strong>Tax Category *:</strong></td>
                    <td>
                        <asp:DropDownList ID="ddlTaxCategory1" runat="server" CssClass="input-field" Width="200px">
                            <asp:ListItem Value="S">S - Standard Rate</asp:ListItem>
                            <asp:ListItem Value="Z">Z - Zero Rate</asp:ListItem>
                            <asp:ListItem Value="E">E - Exempt</asp:ListItem>
                            <asp:ListItem Value="A">A - Agricultural</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td><strong>Tax Rate %:</strong></td>
                    <td>
                        <asp:TextBox ID="txtTaxRate1" runat="server" CssClass="input-field" 
                            TextMode="Number" step="0.01" Width="200px" Text="6.00"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
    </div>

    <!-- Payment Information -->
    <div class="form-section">
        <h4>💳 Payment Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 250px;"><strong>Payment Method:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="10">Cash</asp:ListItem>
                        <asp:ListItem Value="20">Credit Card</asp:ListItem>
                        <asp:ListItem Value="30">Bank Transfer</asp:ListItem>
                        <asp:ListItem Value="40">Check</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td><strong>Payment Terms:</strong></td>
                <td>
                    <asp:TextBox ID="txtPaymentTerms" runat="server" CssClass="input-field" 
                        placeholder="e.g., Net 30 days" Width="300px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </div>

    <!-- Action Buttons -->
    <div style="margin: 20px 0; text-align: center;">
        <asp:Button ID="btnPreviewJSON" runat="server" Text="Preview JSON" CssClass="button" 
            OnClick="btnPreviewJSON_Click" />
        <asp:Button ID="btnSubmitDocument" runat="server" Text="Submit to MyInvois" CssClass="button" 
            OnClick="btnSubmitDocument_Click" style="background: #28a745; font-weight: bold;" />
        <asp:Button ID="btnClearForm" runat="server" Text="Clear Form" CssClass="button button-secondary" 
            OnClick="btnClearForm_Click" />
    </div>

    <!-- JSON Preview & Results -->
    <div class="form-section">
        <h4>🔍 JSON Preview</h4>
        <asp:TextBox ID="txtJsonPreview" runat="server" TextMode="MultiLine" 
            CssClass="response-area" ReadOnly="true" placeholder="JSON preview will appear here..."></asp:TextBox>
    </div>

    <div class="form-section">
        <h4>📤 Submission Results</h4>
        <asp:TextBox ID="txtSubmissionResponse" runat="server" TextMode="MultiLine" 
            CssClass="response-area" ReadOnly="true" placeholder="Submission results will appear here..."></asp:TextBox>
    </div>
</div>
            <!-- Document Status Check Section -->
<div class="section">
    <h3>📊 Check Document Status</h3>
    
    <!-- Quick Status Check by Submission ID -->
    <div class="form-section">
        <h4>🔍 Quick Status Check</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 200px;"><strong>Submission ID:</strong></td>
                <td>
                    <asp:TextBox ID="txtSubmissionId" runat="server" CssClass="input-field" 
                        placeholder="Enter Submission ID" Width="400px"></asp:TextBox>
                    <asp:Button ID="btnQuickStatus" runat="server" Text="Check Status" CssClass="button" 
                        OnClick="btnQuickStatus_Click" />
                    <asp:Button ID="btnUseLastSubmission" runat="server" Text="Use Last Submission" CssClass="button button-secondary" 
                        OnClick="btnUseLastSubmission_Click" />
                </td>
            </tr>
        </table>
    </div>

    <!-- Advanced Search -->
    <div class="form-section">
        <h4>🔎 Advanced Search</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 150px;"><strong>Document ID:</strong></td>
                <td>
                    <asp:TextBox ID="txtSearchDocId" runat="server" CssClass="input-field" 
                        placeholder="Search by Document ID" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>From Date:</strong></td>
                <td>
                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="input-field" 
                        TextMode="Date" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>To Date:</strong></td>
                <td>
                    <asp:TextBox ID="txtToDate" runat="server" CssClass="input-field" 
                        TextMode="Date" Width="300px"></asp:TextBox>
                    <asp:Button ID="btnAdvancedSearch" runat="server" Text="Search Documents" CssClass="button" 
                        OnClick="btnAdvancedSearch_Click" />
                </td>
            </tr>
        </table>
    </div>

    <!-- Status Results -->
    <div class="form-section">
        <h4>📈 Status Results</h4>
        
        <!-- Status Summary -->
        <div id="statusSummary" runat="server" visible="false" style="background: #e7f3ff; padding: 15px; border-radius: 4px; margin: 10px 0;">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 120px;"><strong>Submission ID:</strong></td>
                    <td><asp:Label ID="lblStatusSubmissionId" runat="server" Text=""></asp:Label></td>
                    <td style="width: 100px;"><strong>Status:</strong></td>
                    <td>
                        <asp:Label ID="lblStatus" runat="server" Text="" Font-Bold="true"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td><strong>Document ID:</strong></td>
                    <td><asp:Label ID="lblStatusDocId" runat="server" Text=""></asp:Label></td>
                    <td><strong>Submitted:</strong></td>
                    <td><asp:Label ID="lblStatusSubmitted" runat="server" Text=""></asp:Label></td>
                </tr>
                <tr>
                    <td><strong>Last Updated:</strong></td>
                    <td><asp:Label ID="lblStatusUpdated" runat="server" Text=""></asp:Label></td>
                    <td><strong>UUID:</strong></td>
                    <td><asp:Label ID="lblStatusUUID" runat="server" Text=""></asp:Label></td>
                </tr>
            </table>
        </div>

        <!-- Status Timeline -->
        <div id="statusTimeline" runat="server" visible="false" style="margin: 15px 0;">
            <h5>🕒 Status Timeline</h5>
            <asp:Repeater ID="rptStatusTimeline" runat="server">
                <ItemTemplate>
                    <div style="border-left: 3px solid #007bff; padding: 10px 15px; margin: 5px 0;">
                        <strong><%# Eval("Status") %></strong> - 
                        <span style="color: #6c757d;"><%# Eval("Timestamp") %></span>
                        <div><%# Eval("Description") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- Raw API Response -->
        <div style="margin: 10px 0;">
            <asp:Button ID="btnViewRawResponse" runat="server" Text="View Raw API Response" CssClass="button button-secondary" 
                OnClick="btnViewRawResponse_Click" />
            <asp:Button ID="btnDownloadResponse" runat="server" Text="Download as JSON" CssClass="button button-secondary" 
                OnClick="btnDownloadResponse_Click" />
        </div>

        <asp:TextBox ID="txtStatusResponse" runat="server" TextMode="MultiLine" 
            CssClass="response-area" ReadOnly="true" placeholder="Status details will appear here..."></asp:TextBox>
    </div>

    <!-- Recent Submissions Grid -->
    <div class="form-section">
        <h4>📋 Recent Submissions</h4>
        <asp:GridView ID="gvRecentSubmissions" runat="server" AutoGenerateColumns="false" 
            CssClass="gridview" Width="100%" OnRowCommand="gvRecentSubmissions_RowCommand"
            EmptyDataText="No recent submissions found">
            <Columns>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnViewStatus" runat="server" Text="Check Status" CssClass="button" 
                            CommandName="CheckStatus" CommandArgument='<%# Eval("SubmissionId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SubmissionId" HeaderText="Submission ID" />
                <asp:BoundField DataField="DocumentId" HeaderText="Document ID" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="SubmitDate" HeaderText="Submitted" />
                <asp:BoundField DataField="LastUpdated" HeaderText="Last Updated" />
            </Columns>
        </asp:GridView>
        
        <div style="margin-top: 10px;">
            <asp:Button ID="btnRefreshSubmissions" runat="server" Text="Refresh List" CssClass="button button-secondary" 
                OnClick="btnRefreshSubmissions_Click" />
            <asp:Button ID="btnClearHistory" runat="server" Text="Clear History" CssClass="button button-secondary" 
                OnClick="btnClearHistory_Click" />
        </div>
    </div>
</div>
        </div>
    </form>
</body>
</html>