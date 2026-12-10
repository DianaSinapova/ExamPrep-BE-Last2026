
using System.Text.Json.Serialization;

namespace IdeaCenter_ExamPrepLast.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("ideaId")]
        public string? IdeaID { get; set; }
    }
}
