using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.POSDevice
{
    public class POSDevice : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public string Name { get; set; } = default!;
        public string DeviceCode { get; set; } = default!;
        public string? DeviceType { get; set; } // Desktop, Tablet, Mobile
        public bool IsActive { get; set; } = true;
        public DateTimeOffset? LastSyncDate { get; set; }
    }
}
