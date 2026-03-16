using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Sale
{
    public class SalePayment : BaseEntity
    {
        public long SaleId { get; set; }
        public virtual Sale Sale { get; set; } = default!;

        public string PaymentMethod { get; set; } = default!;
        public decimal Amount { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Remarks { get; set; }
    }
}
