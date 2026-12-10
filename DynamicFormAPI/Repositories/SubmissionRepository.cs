
using DynamicFormAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DynamicFormAPI.Repositories
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SubmissionRepository> _logger;

        public SubmissionRepository(
            IConfiguration configuration,
            ILogger<SubmissionRepository> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<Guid> SaveAsync(FormSubmission submission)
        {
            _logger.LogInformation(
                "Starting database insert. SubmissionId: {SubmissionId}",
                submission.SubmissionId);

            string? connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogError(
                    "Database connection string is missing.");

                throw new InvalidOperationException(
                    "Database connection string is missing.");
            }

            const string query = @"
                INSERT INTO FormSubmissions
                (SubmissionId, FormId, AnswersJson, SubmittedAt)
                VALUES
                (@SubmissionId, @FormId, @AnswersJson, @SubmittedAt);";

            await using var connection = new SqlConnection(connectionString);
            await using var command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@SubmissionId", SqlDbType.UniqueIdentifier)
                .Value = submission.SubmissionId;

            command.Parameters.Add(
                "@FormId", SqlDbType.NVarChar, 100)
                .Value = submission.FormId;

            command.Parameters.Add(
                "@AnswersJson", SqlDbType.NVarChar, -1)
                .Value = submission.AnswersJson;

            command.Parameters.Add(
                "@SubmittedAt", SqlDbType.DateTime2)
                .Value = submission.SubmittedAt;

            await connection.OpenAsync();

            _logger.LogInformation(
                "Database connection opened for insert. SubmissionId: {SubmissionId}",
                submission.SubmissionId);

            await command.ExecuteNonQueryAsync();

            _logger.LogInformation(
                "Database insert completed successfully. SubmissionId: {SubmissionId}",
                submission.SubmissionId);

            return submission.SubmissionId;
        }

        public async Task<FormSubmission?> GetByIdAsync(Guid submissionId)
        {
            _logger.LogInformation(
                "Starting database retrieval. SubmissionId: {SubmissionId}",
                submissionId);

            string? connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogError(
                    "Database connection string is missing.");

                throw new InvalidOperationException(
                    "Database connection string is missing.");
            }

            const string query = @"
                SELECT SubmissionId, FormId, AnswersJson, SubmittedAt
                FROM FormSubmissions
                WHERE SubmissionId = @SubmissionId;";

            await using var connection = new SqlConnection(connectionString);
            await using var command = new SqlCommand(query, connection);

            command.Parameters.Add(
                "@SubmissionId", SqlDbType.UniqueIdentifier)
                .Value = submissionId;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                _logger.LogInformation(
                    "Database record found. SubmissionId: {SubmissionId}",
                    submissionId);

                return new FormSubmission
                {
                    SubmissionId = reader.GetGuid(0),
                    FormId = reader.GetString(1),
                    AnswersJson = reader.GetString(2),
                    SubmittedAt = reader.GetDateTime(3)
                };
            }

            _logger.LogWarning(
                "No database record found. SubmissionId: {SubmissionId}",
                submissionId);

            return null;
        }
    }
}
