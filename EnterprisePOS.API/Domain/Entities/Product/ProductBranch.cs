using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Product
{
    public class ProductBranch : BaseEntity
    {
        public long ProductId { get; set; }
        public virtual Product Product { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal ReorderLevel { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
