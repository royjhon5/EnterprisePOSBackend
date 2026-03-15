using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;
using EnterprisePOS.API.Domain.Entities.User;

namespace EnterprisePOS.API.Domain.Entities.POSDevice
{
    public class CashierShift : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public long CashRegisterId { get; set; }
        public virtual CashRegister CashRegister { get; set; } = default!;

        public string UserId { get; set; } = default!;
        public virtual ApplicationUser User { get; set; } = default!;

        public decimal OpeningCash { get; set; }
        public decimal? ClosingCash { get; set; }
        public DateTimeOffset OpenedAt { get; set; }
        public DateTimeOffset? ClosedAt { get; set; }
        public string Status { get; set; } = default!; // Open, Closed
    }
}
