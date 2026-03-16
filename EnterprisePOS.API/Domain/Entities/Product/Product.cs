using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.Product
{
    public class Product : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long? ProductCategoryId { get; set; }
        public virtual ProductCategory? ProductCategory { get; set; }

        public string SKU { get; set; } = default!;
        public string? Barcode { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }

        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }

        public bool TrackInventory { get; set; } = true;
        public bool IsSellable { get; set; } = true;
        public bool IsRawMaterial { get; set; }
        public bool IsService { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
