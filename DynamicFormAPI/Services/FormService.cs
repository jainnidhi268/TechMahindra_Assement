
using DynamicFormAPI.Models;
using DynamicFormAPI.Repositories;

namespace DynamicFormAPI.Services
{
    public class FormService : IFormService
    {
        private readonly IFormRepository _formRepository;

        public FormService(IFormRepository formRepository)
        {
            _formRepository = formRepository;
        }

        public async Task<FormDefinition?> GetFormByIdAsync(string formId)
        {
            if (string.IsNullOrWhiteSpace(formId))
            {
                return null;
            }

            return await _formRepository.GetByIdAsync(formId);
        }
    }
}
