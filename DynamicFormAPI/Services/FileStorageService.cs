
namespace DynamicFormAPI.Services
{
    public class FileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveFileAsync(
            IFormFile file,
            string fieldName)
        {
            string uploadFolder = Path.Combine(
                _environment.ContentRootPath,
                "Uploads",
                fieldName);

            Directory.CreateDirectory(uploadFolder);

            // Generate a unique filename rather than trusting the original.
            string extension = Path.GetExtension(file.FileName);
            string fileName = $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine("Uploads", fieldName, fileName)
                .Replace("\\", "/");
        }
    }
}
