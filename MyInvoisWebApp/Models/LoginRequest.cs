using System;
using Newtonsoft.Json;

namespace MyInvoisWebApp.Models
{
    public class LoginRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("grant_type")]
        public string GrantType { get; set; } = "password";

        [JsonProperty("scope")]
        public string Scope { get; set; } = "InvoicingAPI";
    }
}