namespace DynamicFormAPI.Models
{
    public class FormSubmission
    {
        public Guid SubmissionId { get; set; } = Guid.NewGuid();

        public string FormId { get; set; } = string.Empty;

        public string AnswersJson { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    }
}
