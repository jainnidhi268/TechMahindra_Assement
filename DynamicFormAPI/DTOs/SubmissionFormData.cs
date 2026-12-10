namespace DynamicFormAPI.DTOs
{
    public class SubmissionFormData
    {
        public string Answers { get; set; } = string.Empty;

        //public List<IFormFile> Files { get; set; } = new();
        public IFormFile? ProfilePhoto { get; set; }

        public IFormFile? IntroVideo { get; set; }
    }
}
