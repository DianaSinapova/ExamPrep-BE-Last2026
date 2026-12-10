
using System.Text.Json.Serialization;

namespace IdeaCenter_ExamPrepLast.DTO
{
    internal class IdeaDTO
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
