using System.Text.Json.Serialization;

namespace _11klassiekers_2027_back.Models
{
    public class TurnstileResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("hostname")]
        public string? Hostname { get; set; }
    }
}
