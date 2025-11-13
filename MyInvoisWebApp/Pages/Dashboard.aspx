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
<div class="section">
    <h3>📄 Submit New Document</h3>
    
    <!-- Document Basic Information -->
    <div class="form-section">
        <h4>Document Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 200px;"><strong>Document ID:</strong></td>
                <td>
                    <asp:TextBox ID="txtDocumentId" runat="server" CssClass="input-field" 
                        placeholder="e.g., INV-001" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Issue Date:</strong></td>
                <td>
                    <asp:TextBox ID="txtIssueDate" runat="server" CssClass="input-field" 
                        TextMode="Date" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Issue Time:</strong></td>
                <td>
                    <asp:TextBox ID="txtIssueTime" runat="server" CssClass="input-field" 
                        TextMode="Time" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Document Type:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="">-- Select Document Type --</asp:ListItem>
                        <asp:ListItem Value="388b2c70-2504-4b7c-8f04-8c5a0cb14f1e">Standard Invoice</asp:ListItem>
                        <asp:ListItem Value="credit-note">Credit Note</asp:ListItem>
                        <asp:ListItem Value="debit-note">Debit Note</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td><strong>Currency:</strong></td>
                <td>
                    <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="input-field" Width="300px">
                        <asp:ListItem Value="MYR">MYR - Malaysian Ringgit</asp:ListItem>
                        <asp:ListItem Value="USD">USD - US Dollar</asp:ListItem>
                        <asp:ListItem Value="SGD">SGD - Singapore Dollar</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
    </div>

    <!-- Seller Information -->
    <div class="form-section">
        <h4>Seller Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 200px;"><strong>Seller Name:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerName" runat="server" CssClass="input-field" 
                        placeholder="Company Name" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Seller TIN:</strong></td>
                <td>
                    <asp:TextBox ID="txtSellerTIN" runat="server" CssClass="input-field" 
                        placeholder="Tax Identification Number" Width="300px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </div>

    <!-- Buyer Information -->
    <div class="form-section">
        <h4>Buyer Information</h4>
        <table style="width: 100%;">
            <tr>
                <td style="width: 200px;"><strong>Buyer Name:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerName" runat="server" CssClass="input-field" 
                        placeholder="Company Name" Width="300px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td><strong>Buyer TIN:</strong></td>
                <td>
                    <asp:TextBox ID="txtBuyerTIN" runat="server" CssClass="input-field" 
                        placeholder="Tax Identification Number" Width="300px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </div>

    <!-- Line Items -->
    <div class="form-section">
        <h4>Line Items</h4>
        <div id="lineItemsContainer">
            <!-- Line Item 1 -->
            <div class="line-item" style="border: 1px solid #ddd; padding: 10px; margin: 5px 0;">
                <table style="width: 100%;">
                    <tr>
                        <td style="width: 150px;"><strong>Description:</strong></td>
                        <td>
                            <asp:TextBox ID="txtItemDesc1" runat="server" CssClass="input-field" 
                                placeholder="Product/Service Description" Width="300px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td><strong>Quantity:</strong></td>
                        <td>
                            <asp:TextBox ID="txtItemQty1" runat="server" CssClass="input-field" 
                                TextMode="Number" step="0.01" Width="300px" Text="1"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td><strong>Unit Price:</strong></td>
                        <td>
                            <asp:TextBox ID="txtUnitPrice1" runat="server" CssClass="input-field" 
                                TextMode="Number" step="0.01" Width="300px" Text="0.00"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <asp:Button ID="btnAddLineItem" runat="server" Text="+ Add Another Item" CssClass="button button-secondary" 
            OnClick="btnAddLineItem_Click" />
    </div>

    <!-- Action Buttons -->
    <div style="margin: 20px 0;">
        <asp:Button ID="btnPreviewJSON" runat="server" Text="Preview JSON" CssClass="button" 
            OnClick="btnPreviewJSON_Click" />
        <asp:Button ID="btnSubmitDocument" runat="server" Text="Submit Document" CssClass="button" 
            OnClick="btnSubmitDocument_Click" style="background: #28a745;" />
        <asp:Button ID="btnClearForm" runat="server" Text="Clear Form" CssClass="button button-secondary" 
            OnClick="btnClearForm_Click" />
    </div>

    <!-- JSON Preview -->
    <div class="form-section">
        <h4>JSON Preview</h4>
        <asp:TextBox ID="txtJsonPreview" runat="server" TextMode="MultiLine" 
            CssClass="response-area" ReadOnly="true" placeholder="JSON preview will appear here..."></asp:TextBox>
    </div>

    <!-- Submission Results -->
    <div class="form-section">
        <h4>Submission Results</h4>
        <asp:TextBox ID="txtSubmissionResponse" runat="server" TextMode="MultiLine" 
            CssClass="response-area" ReadOnly="true" placeholder="Submission results will appear here..."></asp:TextBox>
    </div>
</div>
        </div>
    </form>
</body>
</html>