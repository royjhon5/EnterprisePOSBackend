using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Sale
{
    public class SaleItem : BaseEntity
    {
        public long SaleId { get; set; }
        public virtual Sale Sale { get; set; } = default!;

        public long ProductId { get; set; }
        public virtual Product.Product Product { get; set; } = default!;

        public string ProductNameSnapshot { get; set; } = default!;
        public string? SKU { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
