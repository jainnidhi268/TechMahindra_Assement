using DynamicFormAPI.Models;

namespace DynamicFormAPI.Repositories
{
    public interface IAuditRepository
    {
        Task SaveAsync(AuditLog auditLog);
    }
}
