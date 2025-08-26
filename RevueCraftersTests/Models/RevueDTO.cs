using System.Text.Json.Serialization;

namespace RevueCraftersTests.Models
{
    internal class RevueDTO
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; } = null;

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("id")]
        public string? RevueId { get; set; } = null;    
    }
}
