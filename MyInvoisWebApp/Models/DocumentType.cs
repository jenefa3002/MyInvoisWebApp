using MyInvoisWebApp.Models;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MyInvoisWebApp.Models
{
    public class DocumentType
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("activeFrom")]
        public string ActiveFrom { get; set; }

        [JsonProperty("activeTo")]
        public string ActiveTo { get; set; }
    }
}

public class DocumentTypesResponse
{
    [JsonProperty("data")]
    public List<DocumentType> Data { get; set; }

    [JsonProperty("totalRecords")]
    public int TotalRecords { get; set; }

    [JsonProperty("currentPage")]
    public int CurrentPage { get; set; }

    [JsonProperty("totalPages")]
    public int TotalPages { get; set; }
}