using DynamicFormAPI.Models;

namespace DynamicFormAPI.Repositories
{
    public interface ISubmissionRepository
    {
        Task<Guid> SaveAsync(FormSubmission submission);
        Task<FormSubmission?> GetByIdAsync(Guid submissionId);
    }
}
