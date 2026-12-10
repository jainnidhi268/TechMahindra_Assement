using DynamicFormAPI.DTOs;
using DynamicFormAPI.Models;
using System.Text.Json;

namespace DynamicFormAPI.Services
{
    public interface ISubmissionService
    {
        Task<(bool FormNotFound,
              Dictionary<string, List<string>> Errors,
              SubmissionResponseDto? Response)>
        SubmitAsync(
            string formId,
            Dictionary<string, JsonElement> answers);


        Task<(bool FormNotFound,
    Dictionary<string, List<string>> Errors,
    SubmissionResponseDto? Response)>
SubmitWithFilesAsync(
    string formId,
    Dictionary<string, JsonElement> answers,
     List<IFormFile> files
    );
        Task<FormSubmission?> GetSubmissionByIdAsync(Guid submissionId);
    }
}
