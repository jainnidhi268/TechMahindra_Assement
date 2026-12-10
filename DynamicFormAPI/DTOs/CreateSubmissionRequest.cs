using System.Text.Json;

namespace DynamicFormAPI.DTOs
{
    public class CreateSubmissionRequest
    {
        public Dictionary<string, JsonElement> Answers { get; set; } = new();
    }
}
