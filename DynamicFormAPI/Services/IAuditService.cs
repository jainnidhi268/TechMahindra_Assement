
using DynamicFormAPI.Models;

namespace DynamicFormAPI.Services
{
    public interface IAuditService
    {
        Task LogAsync(
            string action,
            string entityType,
            string? entityId,
            string? description);
    }
}
