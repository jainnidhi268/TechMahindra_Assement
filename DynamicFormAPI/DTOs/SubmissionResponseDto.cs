namespace DynamicFormAPI.DTOs
{
    public class SubmissionResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public Guid SubmissionId { get; set; }
    }
}
