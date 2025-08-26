using System.Text.Json.Serialization;

namespace RevueCraftersTests.Models
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("id")]
        public string? RevueId { get; set; }
    }
}
