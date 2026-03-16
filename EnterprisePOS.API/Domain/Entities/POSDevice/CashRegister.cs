using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.POSDevice
{
    public class CashRegister : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public string Name { get; set; } = default!;
        public string RegisterCode { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
