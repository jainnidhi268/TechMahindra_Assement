using DynamicFormAPI.Models;

namespace DynamicFormAPI.Repositories
{
    public class InMemoryFormRepository : IFormRepository
    {
        private readonly List<FormDefinition> _forms = new()
        {
            new FormDefinition
            {
                FormId = "employee-onboarding",
                Title = "Employee Onboarding Form",
                Description = "Please complete your onboarding details.",
                Version = 1,

                Fields = new List<FormField>
                {
                    new FormField
                    {
                        Name = "fullName",
                        Label = "Full Name",
                        Type = "text",
                        Required = true,
                        Placeholder = "Enter your full name",
                        MinLength = 3,
                        MaxLength = 60,
                        Pattern = "^[A-Za-z ]+$"
                    },

                    new FormField
                    {
                        Name = "department",
                        Label = "Department",
                        Type = "dropdown",
                        Required = true,
                        Multiple = true,
    MaxSelections = 2,

                        Options = new List<FieldOption>
                        {
                            new FieldOption { Label = "Engineering", Value = "Engineering" },
                            new FieldOption { Label = "Finance", Value = "Finance" },
                            new FieldOption { Label = "HR", Value = "HR" }
                        }
                    },

                    new FormField
                    {
                        Name = "employmentType",
                        Label = "Employment Type",
                        Type = "radio",
                        Required = true,
                        Options = new List<FieldOption>
                        {
                            new FieldOption { Label = "Permanent", Value = "Permanent" },
                            new FieldOption { Label = "Contract", Value = "Contract" }
                        }
                    },

                    new FormField
                    {
                        Name = "acceptPolicy",
                        Label = "I accept the company policy",
                        Type = "checkbox",
                        Required = true
                    },

                    new FormField
                    {
                        Name = "profilePhoto",
                        Label = "Profile Photo",
                        Type = "file",
                        Required = false,
                        AcceptedFileTypes = new List<string>
                        {
                            ".png", ".jpg", ".jpeg"
                        },
                        MaxFileSizeMB = 5
                    },

                    new FormField
                    {
                        Name = "introVideo",
                        Label = "Introduction Video",
                        Type = "video",
                        Required = false,
                        AcceptedFileTypes = new List<string>
                        {
                            ".mp4"
                        },
                        MaxFileSizeMB = 25
                    }
                }
            }
        };

        public Task<FormDefinition?> GetByIdAsync(string formId)
        {
            var form = _forms.FirstOrDefault(
                f => f.FormId.Equals(
                    formId,
                    StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(form);
        }
    }
}
