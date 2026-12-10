using DynamicFormAPI.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DynamicFormAPI.Validators
{
 
  public class FormSubmissionValidator
    {
        public Dictionary<string, List<string>> Validate(
            FormDefinition form,
            Dictionary<string, JsonElement> answers)
        {
            var errors = new Dictionary<string, List<string>>();
            var answerLookup = new Dictionary<string, JsonElement>(
    answers,
    StringComparer.OrdinalIgnoreCase);

            void AddError(string field, string message)
            {
                if (!errors.ContainsKey(field))
                    errors[field] = new List<string>();

                errors[field].Add(message);
            }

            // Check for unknown field names
            var validFieldNames = form.Fields
                .Select(f => f.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var key in answers.Keys)
            {
                if (!validFieldNames.Contains(key))
                    AddError(key, "Unknown field.");
            }

            foreach (var field in form.Fields)
            {
                //if (!answers.TryGetValue(field.Name, out var value))
                if (!answerLookup.TryGetValue(field.Name, out var value))
                {
                    if (field.Required)
                        AddError(field.Name, "This field is required.");

                    continue;
                }

                switch (field.Type.ToLowerInvariant())
                {
                    case "text":
                        {
                            if (value.ValueKind != JsonValueKind.String)
                            {
                                AddError(field.Name, "A text value is required.");
                                break;
                            }

                            string text = value.GetString() ?? string.Empty;

                            if (string.IsNullOrWhiteSpace(text))
                            {
                                if (field.Required)
                                    AddError(field.Name, "This field is required.");

                                break;
                            }

                            if (field.MinLength.HasValue &&
                                text.Length < field.MinLength.Value)
                            {
                                AddError(field.Name,
                                    $"Minimum length is {field.MinLength.Value}.");
                            }

                            if (field.MaxLength.HasValue &&
                                text.Length > field.MaxLength.Value)
                            {
                                AddError(field.Name,
                                    $"Maximum length is {field.MaxLength.Value}.");
                            }

                            if (!string.IsNullOrEmpty(field.Pattern) &&
                                !Regex.IsMatch(text, field.Pattern))
                            {
                                AddError(field.Name, "Invalid format.");
                            }

                            break;
                        }

                    case "dropdown":
                    case "radio":
                        {
                            var allowedValues = field.Options
                                .Select(o => o.Value)
                                .ToHashSet(StringComparer.OrdinalIgnoreCase);

                            if (field.Type.Equals("dropdown",
                                StringComparison.OrdinalIgnoreCase)
                                && field.Multiple)
                            {
                                if (value.ValueKind != JsonValueKind.Array)
                                {
                                    AddError(field.Name,
                                        "An array of selections is required.");
                                    break;
                                }

                                var selections = value.EnumerateArray().ToList();

                                if (field.Required && selections.Count == 0)
                                    AddError(field.Name, "Select at least one option.");

                                if (field.MaxSelections.HasValue &&
                                    selections.Count > field.MaxSelections.Value)
                                {
                                    AddError(field.Name,
                                        $"Select no more than {field.MaxSelections.Value} options.");
                                }

                                foreach (var item in selections)
                                {
                                    if (item.ValueKind != JsonValueKind.String ||
                                        !allowedValues.Contains(item.GetString() ?? ""))
                                    {
                                        AddError(field.Name, "Invalid selection.");
                                    }
                                }
                            }
                            else
                            {
                                if (value.ValueKind != JsonValueKind.String)
                                {
                                    AddError(field.Name, "A valid selection is required.");
                                    break;
                                }

                                string selected = value.GetString() ?? "";

                                if (string.IsNullOrWhiteSpace(selected))
                                {
                                    if (field.Required)
                                        AddError(field.Name, "This field is required.");
                                }
                                else if (!allowedValues.Contains(selected))
                                {
                                    AddError(field.Name, "Invalid selection.");
                                }
                            }

                            break;
                        }

                    case "checkbox":
                        {
                            if (value.ValueKind != JsonValueKind.True &&
                                value.ValueKind != JsonValueKind.False)
                            {
                                AddError(field.Name, "A boolean value is required.");
                            }
                            else if (field.Required &&
                                     value.ValueKind != JsonValueKind.True)
                            {
                                AddError(field.Name, "You must accept this checkbox.");
                            }

                            break;
                        }

                    case "file":
                    case "video":
                        // Actual file validation will be handled
                        // through IFormFile during multipart upload.
                        break;

                    default:
                        AddError(field.Name, "Unsupported field type.");
                        break;
                }
            }

            return errors;
        }
    }
}