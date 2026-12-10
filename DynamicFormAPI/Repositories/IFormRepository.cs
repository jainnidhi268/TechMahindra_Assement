using DynamicFormAPI.Models;

namespace DynamicFormAPI.Repositories
{
    public interface IFormRepository
    {
        Task<FormDefinition?> GetByIdAsync(string formId);
    }
}
