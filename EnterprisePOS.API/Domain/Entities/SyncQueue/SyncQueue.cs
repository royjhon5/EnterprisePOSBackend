using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.Sync
{
    public class SyncQueue : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public long? POSDeviceId { get; set; }
        public virtual POSDevice.POSDevice? POSDevice { get; set; }

        public string EntityName { get; set; } = default!;
        public string EntityId { get; set; } = default!;
        public string ActionType { get; set; } = default!; // Insert, Update, Delete
        public string PayloadJson { get; set; } = default!;
        public string SyncStatus { get; set; } = default!; // Pending, Synced, Failed
        public int RetryCount { get; set; }
        public DateTimeOffset? LastAttemptDate { get; set; }
        public string? ErrorMessage { get; set; }
    }
}