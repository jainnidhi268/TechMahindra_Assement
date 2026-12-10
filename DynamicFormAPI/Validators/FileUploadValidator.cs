
using DynamicFormAPI.Models;

namespace DynamicFormAPI.Validators
{
    public class FileUploadValidator
    {
        public List<string> Validate(
            FormField field,
            IFormFile file)
        {
            var errors = new List<string>();

            if (file == null || file.Length == 0)
            {
                errors.Add("Please upload a valid file.");
                return errors;
            }

            // 1. Validate file extension
            var extension = Path.GetExtension(file.FileName);

            if (!field.AcceptedFileTypes.Contains(
                extension,
                StringComparer.OrdinalIgnoreCase))
            {
                errors.Add("File type is not allowed.");
            }

            // 2. Validate maximum file size
            if (field.MaxFileSizeMB.HasValue)
            {
                long maxSizeBytes =
                    (long)field.MaxFileSizeMB.Value * 1024 * 1024;

                if (file.Length > maxSizeBytes)
                {
                    errors.Add(
                        $"Maximum file size is {field.MaxFileSizeMB.Value} MB.");
                }
            }

            return errors;
        }
    }
}
