
using System.Text.Json.Serialization;

namespace IdeaCenter_ExamPrepLast.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
       
    }
}
