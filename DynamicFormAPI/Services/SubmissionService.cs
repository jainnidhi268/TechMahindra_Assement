
using DynamicFormAPI.DTOs;
using DynamicFormAPI.Models;
using DynamicFormAPI.Repositories;
using DynamicFormAPI.Validators;
using System.Text.Json;

namespace DynamicFormAPI.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly IFormRepository _formRepository;
        private readonly ISubmissionRepository _submissionRepository;
        private readonly FormSubmissionValidator _validator;
        private readonly FileUploadValidator _fileValidator;
        private readonly FileStorageService _fileStorageService;
        private readonly ILogger<SubmissionService> _logger;
        private readonly IAuditService _auditService;
        public SubmissionService(
            IFormRepository formRepository,
            ISubmissionRepository submissionRepository,
            FormSubmissionValidator validator,
            FileUploadValidator fileValidator,
            FileStorageService fileStorageService,
            ILogger<SubmissionService> logger,
            
    IAuditService auditService)
        {
            _formRepository = formRepository;
            _submissionRepository = submissionRepository;
            _validator = validator;
            _fileValidator = fileValidator;
            _fileStorageService = fileStorageService;
            _logger = logger;
            _auditService = auditService;
        }

        public async Task<(bool FormNotFound,
            Dictionary<string, List<string>> Errors,
            SubmissionResponseDto? Response)>
        SubmitAsync(
            string formId,
            Dictionary<string, JsonElement> answers)
        {
            _logger.LogInformation(
                "Starting submission processing for FormId: {FormId}",
                formId);

            // 1. Get form definition
            var form = await _formRepository.GetByIdAsync(formId);

            if (form == null)
            {
                _logger.LogWarning(
                    "Form not found during submission. FormId: {FormId}",
                    formId);

                return (true,
                    new Dictionary<string, List<string>>(),
                    null);
            }

            _logger.LogInformation(
                "Form definition retrieved. FormId: {FormId}",
                formId);

            // 2. Validate submitted answers
            var errors = _validator.Validate(form, answers);

            if (errors.Count > 0)
            {
                _logger.LogInformation(
                    "Submission validation failed. FormId: {FormId}, ErrorCount: {ErrorCount}",
                    formId,
                    errors.Count);

                return (false, errors, null);
            }

            _logger.LogInformation(
                "Submission validation successful. FormId: {FormId}",
                formId);

            // 3. Convert answers into JSON
            string answersJson = JsonSerializer.Serialize(answers);

            // 4. Create submission object
            var submission = new FormSubmission
            {
                SubmissionId = Guid.NewGuid(),
                FormId = formId,
                AnswersJson = answersJson,
                SubmittedAt = DateTime.UtcNow
            };

            // 5. Save into SQL Server
            var submissionId =
                await _submissionRepository.SaveAsync(submission);

            _logger.LogInformation(
                "Submission saved successfully. SubmissionId: {SubmissionId}",
                submissionId);

            await LogAuditSafelyAsync(
      action: "FormSubmitted",
      entityType: "Submission",
      entityId: submissionId.ToString(),
      description: $"Form '{formId}' submitted successfully.");

            // 6. Return response
            var response = new SubmissionResponseDto
            {
                Success = true,
                Message = "Form submitted successfully.",
                SubmissionId = submissionId
            };

            return (false, errors, response);
        }

        public async Task<(bool FormNotFound,
            Dictionary<string, List<string>> Errors,
            SubmissionResponseDto? Response)>
        SubmitWithFilesAsync(
            string formId,
            Dictionary<string, JsonElement> answers,
            List<IFormFile> files)
        {
            _logger.LogInformation(
                "Starting file submission processing. FormId: {FormId}",
                formId);

            var form = await _formRepository.GetByIdAsync(formId);

            if (form == null)
            {
                _logger.LogWarning(
                    "Form not found during file submission. FormId: {FormId}",
                    formId);

                return (true, new Dictionary<string, List<string>>(), null);
            }

            // Validate ordinary answers first.
            var errors = _validator.Validate(form, answers);

            // Match uploaded files to their configured fields.
            var fileFields = form.Fields
                .Where(f => f.Type.Equals("file", StringComparison.OrdinalIgnoreCase)
                         || f.Type.Equals("video", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var uploadedFiles = files
                .Where(f => f != null && f.Length > 0)
                .ToList();

            _logger.LogInformation(
                "Received {FileCount} uploaded files. FormId: {FormId}",
                uploadedFiles.Count,
                formId);

            foreach (var file in uploadedFiles)
            {
                var field = fileFields.FirstOrDefault(
                    f => f.Name.Equals(file.Name, StringComparison.OrdinalIgnoreCase));

                if (field == null)
                {
                    _logger.LogWarning(
                        "Unexpected file field received. FieldName: {FieldName}, FormId: {FormId}",
                        file.Name,
                        formId);

                    errors["files"] = new List<string>
                    {
                        $"Unexpected file field: {file.Name}"
                    };

                    continue;
                }

                var fileErrors = _fileValidator.Validate(field, file);

                if (fileErrors.Count > 0)
                {
                    _logger.LogInformation(
                        "File validation failed. FieldName: {FieldName}, FormId: {FormId}",
                        field.Name,
                        formId);

                    errors[field.Name] = fileErrors;
                }
            }

            foreach (var field in fileFields)
            {
                bool fileExists = uploadedFiles.Any(
                    f => f.Name.Equals(field.Name, StringComparison.OrdinalIgnoreCase));

                if (field.Required && !fileExists)
                {
                    _logger.LogInformation(
                        "Required file is missing. FieldName: {FieldName}, FormId: {FormId}",
                        field.Name,
                        formId);

                    errors[field.Name] = new List<string>
                    {
                        "This file is required."
                    };
                }
            }

            if (errors.Count > 0)
            {
                _logger.LogInformation(
                    "File submission validation failed. FormId: {FormId}, ErrorCount: {ErrorCount}",
                    formId,
                    errors.Count);

                return (false, errors, null);
            }

            // Save valid files and add their paths to the answers.
            var savedAnswers = new Dictionary<string, object?>();

            foreach (var answer in answers)
                savedAnswers[answer.Key] = answer.Value;

            foreach (var file in uploadedFiles)
            {
                var field = fileFields.First(
                    f => f.Name.Equals(file.Name, StringComparison.OrdinalIgnoreCase));

                string savedPath = await _fileStorageService.SaveFileAsync(
                    file, field.Name);

                savedAnswers[field.Name] = savedPath;

                _logger.LogInformation(
                    "File saved successfully. FieldName: {FieldName}, FormId: {FormId}",
                    field.Name,
                    formId);
            }

            var submission = new FormSubmission
            {
                FormId = formId,
                AnswersJson = JsonSerializer.Serialize(savedAnswers),
                SubmittedAt = DateTime.UtcNow
            };

            var submissionId =
                await _submissionRepository.SaveAsync(submission);

            _logger.LogInformation(
                "File submission saved successfully. SubmissionId: {SubmissionId}",
                submissionId);

            await LogAuditSafelyAsync(
     action: "FormSubmittedWithFiles",
     entityType: "Submission",
     entityId: submissionId.ToString(),
     description: $"Form '{formId}' submitted successfully with {uploadedFiles.Count} file(s).");
            var response = new SubmissionResponseDto
            {
                Success = true,
                Message = "Form submitted successfully.",
                SubmissionId = submissionId
            };

            return (false, new Dictionary<string, List<string>>(), response);
        }

        public async Task<FormSubmission?> GetSubmissionByIdAsync(Guid submissionId)
        {
            _logger.LogInformation(
                "Retrieving submission. SubmissionId: {SubmissionId}",
                submissionId);

            var submission =
                await _submissionRepository.GetByIdAsync(submissionId);

            if (submission == null)
            {
                _logger.LogWarning(
                    "Submission not found. SubmissionId: {SubmissionId}",
                    submissionId);
            }
            else
            {
                _logger.LogInformation(
                    "Submission retrieved successfully. SubmissionId: {SubmissionId}",
                    submissionId);
            }

            return submission;
        }

        private async Task LogAuditSafelyAsync(
            string action,
            string entityType,
            string? entityId,
            string? description)
        {
            try
            {
                await _auditService.LogAsync(
                    action,
                    entityType,
                    entityId,
                    description);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Audit logging failed. Action: {Action}, EntityId: {EntityId}",
                    action,
                    entityId);
            }
        }

    }
}
