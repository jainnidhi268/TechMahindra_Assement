
using DynamicFormAPI.Models;
using Microsoft.Data.SqlClient;

namespace DynamicFormAPI.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuditRepository> _logger;

        public AuditRepository(
            IConfiguration configuration,
            ILogger<AuditRepository> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SaveAsync(AuditLog auditLog)
        {
            var connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogError(
                    "Database connection string is missing.");

                throw new InvalidOperationException(
                    "Database connection string is not configured.");
            }

            const string query = @"
                INSERT INTO AuditLogs
                (
                    AuditId,
                    Action,
                    EntityType,
                    EntityId,
                    Description,
                    CreatedAt
                )
                VALUES
                (
                    @AuditId,
                    @Action,
                    @EntityType,
                    @EntityId,
                    @Description,
                    @CreatedAt
                );";

            try
            {
                await using var connection =
                    new SqlConnection(connectionString);

                await using var command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@AuditId", auditLog.AuditId);

                command.Parameters.AddWithValue(
                    "@Action", auditLog.Action);

                command.Parameters.AddWithValue(
                    "@EntityType", auditLog.EntityType);

                command.Parameters.AddWithValue(
                    "@EntityId",
                    (object?)auditLog.EntityId ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@Description",
                    (object?)auditLog.Description ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@CreatedAt", auditLog.CreatedAt);

                await connection.OpenAsync();

                await command.ExecuteNonQueryAsync();

                _logger.LogInformation(
                    "Audit record saved. AuditId: {AuditId}, Action: {Action}",
                    auditLog.AuditId,
                    auditLog.Action);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to save audit record. AuditId: {AuditId}",
                    auditLog.AuditId);

                throw;
            }
        }
    }
}
