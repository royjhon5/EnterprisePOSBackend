using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.AuditLog
{
    public class AuditLog : BaseEntity
    {
        public long? TenantId { get; set; }
        public virtual Tenant? Tenant { get; set; }

        public string EntityName { get; set; } = default!;
        public string EntityId { get; set; } = default!;
        public string ActionType { get; set; } = default!;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? IpAddress { get; set; }
        public string? DeviceName { get; set; }
        public string? Remarks { get; set; }
    }
}
