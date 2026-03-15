using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.Inventory
{
    public class InventoryStock : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public long ProductId { get; set; }
        public virtual Product.Product Product { get; set; } = default!;

        public decimal QuantityOnHand { get; set; }
        public decimal ReservedQuantity { get; set; }
        public decimal ReorderLevel { get; set; }
        public DateTimeOffset? LastCountedDate { get; set; }
    }
}
