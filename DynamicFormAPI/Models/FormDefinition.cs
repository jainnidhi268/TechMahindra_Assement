namespace DynamicFormAPI.Models
{
    public class FormDefinition
    {
        public string FormId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int Version { get; set; } = 1;

        public List<FormField> Fields { get; set; } = new();
    }
}
