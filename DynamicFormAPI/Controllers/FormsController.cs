
using DynamicFormAPI.DTOs;
using DynamicFormAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DynamicFormAPI.Controllers
{
    [ApiController]
    [Route("api/forms")]
    public class FormsController : ControllerBase
    {
        private readonly IFormService _formService;
        private readonly ISubmissionService _submissionService;
        private readonly ILogger<FormsController> _logger;

        public FormsController(
            IFormService formService,
            ISubmissionService submissionService,
            ILogger<FormsController> logger)
        {
            _formService = formService;
            _submissionService = submissionService;
            _logger = logger;
        }

        // GET FORM
        [HttpGet("{formId}")]
        public async Task<IActionResult> GetForm(string formId)
        {
            _logger.LogInformation(
                "GetForm started for FormId: {FormId}", formId);

            var form = await _formService.GetFormByIdAsync(formId);

            if (form == null)
            {
                _logger.LogWarning(
                    "Form not found. FormId: {FormId}", formId);

                return NotFound(new
                {
                    message = "Form not found."
                });
            }

            _logger.LogInformation(
                "Form retrieved successfully. FormId: {FormId}", formId);

            return Ok(form);
        }

        // SUBMIT FORM
        [HttpPost("{formId}/submissions")]
        public async Task<IActionResult> SubmitForm(
            string formId,
            [FromBody] CreateSubmissionRequest request)
        {
            _logger.LogInformation(
                "Form submission started. FormId: {FormId}", formId);

            var result = await _submissionService.SubmitAsync(
                formId, request.Answers);

            if (result.FormNotFound)
            {
                _logger.LogWarning(
                    "Submission failed because form was not found. FormId: {FormId}",
                    formId);

                return NotFound(new
                {
                    message = "Form not found."
                });
            }

            if (result.Errors.Count > 0)
            {
                _logger.LogInformation(
                    "Form submission validation failed. FormId: {FormId}, ErrorCount: {ErrorCount}",
                    formId, result.Errors.Count);

                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

            _logger.LogInformation(
                "Form submitted successfully. FormId: {FormId}, SubmissionId: {SubmissionId}",
                formId, result.Response?.SubmissionId);

            return StatusCode(201, result.Response);
        }

        // SUBMIT FORM WITH FILES
        [HttpPost("{formId}/submissions/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubmitFormWithFiles(
            string formId,
            [FromForm] SubmissionFormData request)
        {
            _logger.LogInformation(
                "File submission started. FormId: {FormId}", formId);

            Dictionary<string, JsonElement> answers;

            try
            {
                answers = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                    request.Answers) ?? new Dictionary<string, JsonElement>();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid JSON received during file submission. FormId: {FormId}",
                    formId);

                return BadRequest(new
                {
                    success = false,
                    message = "Answers must contain valid JSON."
                });
            }

            var files = new List<IFormFile>();

            if (request.ProfilePhoto != null)
            {
                files.Add(request.ProfilePhoto);
            }

            if (request.IntroVideo != null)
            {
                files.Add(request.IntroVideo);
            }

            _logger.LogInformation(
                "Files received for submission. FormId: {FormId}, FileCount: {FileCount}",
                formId, files.Count);

            var result = await _submissionService.SubmitWithFilesAsync(
                formId,
                answers,
                files);

            if (result.FormNotFound)
            {
                _logger.LogWarning(
                    "File submission failed because form was not found. FormId: {FormId}",
                    formId);

                return NotFound(new
                {
                    message = "Form not found."
                });
            }

            if (result.Errors.Count > 0)
            {
                _logger.LogInformation(
                    "File submission validation failed. FormId: {FormId}, ErrorCount: {ErrorCount}",
                    formId, result.Errors.Count);

                return BadRequest(new
                {
                    success = false,
                    errors = result.Errors
                });
            }

            _logger.LogInformation(
                "File submission completed successfully. FormId: {FormId}, SubmissionId: {SubmissionId}",
                formId, result.Response?.SubmissionId);

            return StatusCode(
                StatusCodes.Status201Created,
                result.Response);
        }

        // GET SUBMISSION BY ID
        [HttpGet("submissions/{submissionId:guid}")]
        public async Task<IActionResult> GetSubmissionById(
            Guid submissionId)
        {
            _logger.LogInformation(
                "GetSubmissionById started. SubmissionId: {SubmissionId}",
                submissionId);

            var submission =
                await _submissionService.GetSubmissionByIdAsync(submissionId);

            if (submission == null)
            {
                _logger.LogWarning(
                    "Submission not found. SubmissionId: {SubmissionId}",
                    submissionId);

                return NotFound(new
                {
                    success = false,
                    message = "Submission not found."
                });
            }

            _logger.LogInformation(
                "Submission retrieved successfully. SubmissionId: {SubmissionId}",
                submissionId);

            return Ok(new
            {
                submission.SubmissionId,
                submission.FormId,
                Answers = JsonSerializer.Deserialize<JsonElement>(
                    submission.AnswersJson),
                submission.SubmittedAt
            });
        }
    }
}
