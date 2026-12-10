namespace DynamicFormAPI.Models
{
    public class FormField
    {
        public string Name { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public bool Required { get; set; }

        public string? Placeholder { get; set; }

        public int? MinLength { get; set; }

        public int? MaxLength { get; set; }

        public string? Pattern { get; set; }

        public List<FieldOption> Options { get; set; } = new();

        public bool Multiple { get; set; }

        public int? MaxSelections { get; set; }

        public List<string> AcceptedFileTypes { get; set; } = new();

        public int? MaxFileSizeMB { get; set; }
    }
}
