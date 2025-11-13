using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;

namespace MyInvoisWebApp.Services
{
    public class MyInvoisApiService
    {
        private readonly string _accessToken;
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;

        public MyInvoisApiService(string accessToken)
        {
            _accessToken = accessToken;
            _baseUrl = "https://preprod-api.myinvois.hasil.gov.my/";
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            if (!string.IsNullOrEmpty(_accessToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
            }
        }

        // 1. Login as Intermediary System
        public async Task<string> LoginAsIntermediaryAsync()
        {
            // Note: This might require different credentials or parameters
            // Adjust based on the actual API requirements
            var response = await _httpClient.PostAsync("api/08-login-as-intermediary-system/", null);
            return await response.Content.ReadAsStringAsync();
        }

        // 2. Get All Document Types
        public async Task<string> GetDocumentTypesAsync(int? pageSize = null, int? pageNumber = null)
        {
            var queryParams = new List<string>();

            if (pageSize.HasValue)
                queryParams.Add($"pageSize={pageSize.Value}");

            if (pageNumber.HasValue)
                queryParams.Add($"pageNumber={pageNumber.Value}");

            var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
            var response = await _httpClient.GetAsync($"api/03-get-document-types/{queryString}");
            return await response.Content.ReadAsStringAsync();
        }

        // 3. Get Specific Document Type
        public async Task<string> GetDocumentTypeAsync(string documentTypeId)
        {
            var response = await _httpClient.GetAsync($"api/04-get-document-type/{documentTypeId}");
            return await response.Content.ReadAsStringAsync();
        }

        // 4. Get Document Type Version
        public async Task<string> GetDocumentTypeVersionAsync(string documentTypeId, string version)
        {
            var response = await _httpClient.GetAsync($"api/05-get-document-type-version/{documentTypeId}/{version}");
            return await response.Content.ReadAsStringAsync();
        }

        // 5. Get Notifications
        public async Task<string> GetNotificationsAsync()
        {
            var response = await _httpClient.GetAsync("api/06-get-notifications/");
            return await response.Content.ReadAsStringAsync();
        }

        // 6. Custom API Call
        public async Task<string> MakeCustomApiCallAsync(string endpoint, string method, string requestBody = null)
        {
            HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(method), endpoint);

            if (!string.IsNullOrEmpty(requestBody) && (method == "POST" || method == "PUT"))
            {
                request.Content = new StringContent(requestBody, System.Text.Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);
            return await response.Content.ReadAsStringAsync();
        }
        // Add these methods to your existing MyInvoisApiService.cs

        // Submit Document
        public async Task<string> SubmitDocumentAsync(string documentData)
        {
            try
            {
                var content = new StringContent(documentData, System.Text.Encoding.UTF8, "application/json");

                // Use the main API endpoint for document submission
                var response = await _httpClient.PostAsync("api/v1.0/documents", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Submission failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error submitting document: {ex.Message}", ex);
            }
        }

        // Get Document Status
        public async Task<string> GetDocumentStatusAsync(string submissionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v1.0/documents/{submissionId}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Status check failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting document status: {ex.Message}", ex);
            }
        }

        // Cancel Document
        public async Task<string> CancelDocumentAsync(string documentId)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/v1.0/documents/{documentId}/cancel", null);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Cancel failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error canceling document: {ex.Message}", ex);
            }
        }
        // Add these methods to your existing MyInvoisApiService.cs

        // Get Document by Submission ID
        public async Task<string> GetDocumentBySubmissionIdAsync(string submissionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v1.0/documents/{submissionId}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Document retrieval failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting document: {ex.Message}", ex);
            }
        }

        // Get Document by Document ID
        public async Task<string> GetDocumentByDocumentIdAsync(string documentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v1.0/documents?documentId={documentId}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Document retrieval failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting document: {ex.Message}", ex);
            }
        }

        // Get Documents by Date Range
        public async Task<string> GetDocumentsByDateRangeAsync(string fromDate, string toDate)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v1.0/documents?fromDate={fromDate}&toDate={toDate}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Documents retrieval failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting documents: {ex.Message}", ex);
            }
        }

        // Get All Documents (with pagination)
        public async Task<string> GetAllDocumentsAsync(int pageSize = 10, int pageNumber = 1)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/v1.0/documents?pageSize={pageSize}&pageNumber={pageNumber}");
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Documents retrieval failed: {response.StatusCode} - {responseContent}");
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting documents: {ex.Message}", ex);
            }
        }
    }
}