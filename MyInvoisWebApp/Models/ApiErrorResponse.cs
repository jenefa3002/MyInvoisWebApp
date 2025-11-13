using Newtonsoft.Json;

namespace MyInvoisWebApp.Models
{
    public class ApiErrorResponse
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}