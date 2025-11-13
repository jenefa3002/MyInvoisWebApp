using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using MyInvoisWebApp.Models;

namespace MyInvoisWebApp.Services
{
    public class MyInvoisAuthService
    {
        private readonly string _baseUrl;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _scope;
        private readonly HttpClient _httpClient;

        public MyInvoisAuthService()
        {
            _baseUrl = ConfigurationManager.AppSettings["MyInvoisBaseUrl"] ?? "https://preprod-api.myinvois.hasil.gov.my/";
            _clientId = ConfigurationManager.AppSettings["ClientId"] ?? "2f803897-1e4c-4fc9-9853-b99988fa1bc3";
            _clientSecret = ConfigurationManager.AppSettings["ClientSecret"] ?? "3d835139-98dc-4718-a3d3-47490b30d064";
            _scope = ConfigurationManager.AppSettings["Scope"] ?? "InvoicingAPI";

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(_baseUrl);
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            // Handle TLS for .NET Framework
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        // Client Credentials Flow - No username/password needed
        public async Task<LoginResponse> GetAccessTokenAsync()
        {
            try
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("client_id", _clientId),
                    new KeyValuePair<string, string>("client_secret", _clientSecret),
                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                    new KeyValuePair<string, string>("scope", _scope)
                });

                var response = await _httpClient.PostAsync("connect/token", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseContent);
                    loginResponse.ExpiryTime = DateTime.Now.AddSeconds(loginResponse.ExpiresIn);
                    return loginResponse;
                }
                else
                {
                    var errorResponse = JsonConvert.DeserializeObject<ApiErrorResponse>(responseContent);
                    throw new Exception($"Token request failed: {errorResponse.Error} - {errorResponse.ErrorDescription}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during token request: {ex.Message}", ex);
            }
        }

        // FIXED: Now takes only 1 parameter (refreshToken) - uses internal client credentials
        public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("client_id", _clientId),
                    new KeyValuePair<string, string>("client_secret", _clientSecret),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("refresh_token", refreshToken),
                    new KeyValuePair<string, string>("scope", _scope)
                });

                var response = await _httpClient.PostAsync("connect/token", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseContent);
                    loginResponse.ExpiryTime = DateTime.Now.AddSeconds(loginResponse.ExpiresIn);
                    return loginResponse;
                }
                else
                {
                    var errorResponse = JsonConvert.DeserializeObject<ApiErrorResponse>(responseContent);
                    throw new Exception($"Token refresh failed: {errorResponse.Error} - {errorResponse.ErrorDescription}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during token refresh: {ex.Message}", ex);
            }
        }

        // Test if the client credentials are valid
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await GetAccessTokenAsync();
                return !string.IsNullOrEmpty(response.AccessToken);
            }
            catch
            {
                return false;
            }
        }
    }
}