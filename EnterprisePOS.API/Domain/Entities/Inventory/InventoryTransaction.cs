using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.Inventory
{
    public class InventoryTransaction : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public long ProductId { get; set; }
        public virtual Product.Product Product { get; set; } = default!;

        public string TransactionType { get; set; } = default!; // Purchase, Sale, Return, Damage, Adjustment, TransferIn, TransferOut
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }

        public string? ReferenceNo { get; set; }
        public string? ReferenceType { get; set; }
        public string? Remarks { get; set; }

        public DateTimeOffset TransactionDate { get; set; }
    }
}
