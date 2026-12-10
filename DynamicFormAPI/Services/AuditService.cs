
using DynamicFormAPI.Models;
using DynamicFormAPI.Repositories;

namespace DynamicFormAPI.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;
        private readonly ILogger<AuditService> _logger;

        public AuditService(
            IAuditRepository auditRepository,
            ILogger<AuditService> logger)
        {
            _auditRepository = auditRepository;
            _logger = logger;
        }

        public async Task LogAsync(
            string action,
            string entityType,
            string? entityId,
            string? description)
        {
            var auditLog = new AuditLog
            {
                AuditId = Guid.NewGuid(),
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _logger.LogInformation(
                "Creating audit event. Action: {Action}, EntityType: {EntityType}",
                action,
                entityType);

            await _auditRepository.SaveAsync(auditLog);
        }
    }
}
