
namespace DynamicFormAPI.Models
{
    public class AuditLog
    {
        public Guid AuditId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string EntityType { get; set; } = string.Empty;

        public string? EntityId { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
