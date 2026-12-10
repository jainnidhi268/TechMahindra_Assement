using DynamicFormAPI.Models;

namespace DynamicFormAPI.Services
{
    public interface IFormService
    {
        Task<FormDefinition?> GetFormByIdAsync(string formId);
    }
}
