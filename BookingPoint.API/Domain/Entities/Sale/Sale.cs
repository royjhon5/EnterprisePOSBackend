using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.POSDevice;
using EnterprisePOS.API.Domain.Entities.Tenants;
using EnterprisePOS.API.Domain.Entities.User;

namespace EnterprisePOS.API.Domain.Entities.Sale
{
    public class Sale : BaseEntity
    {
        public long TenantId { get; set; }
        public virtual Tenant Tenant { get; set; } = default!;

        public long BranchId { get; set; }
        public virtual Branch.Branch Branch { get; set; } = default!;

        public long? CustomerId { get; set; }
        public virtual Customer.Customer? Customer { get; set; }

        public string SaleNumber { get; set; } = default!;

        public string CashierId { get; set; } = default!;
        public virtual ApplicationUser Cashier { get; set; } = default!;

        public long? CashRegisterId { get; set; }
        public virtual CashRegister? CashRegister { get; set; }

        public DateTimeOffset SaleDate { get; set; }

        public decimal GrossAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal ChangeAmount { get; set; }

        public string Status { get; set; } = default!; // Draft, Completed, Cancelled, Refunded, Voided
        public string PaymentStatus { get; set; } = default!; // Pending, Partial, Paid
        public string SyncStatus { get; set; } = default!; // Pending, Synced, Failed
        public string? OfflineTransactionId { get; set; }

        public virtual ICollection<SaleItem>? SaleItems { get; set; }
        public virtual ICollection<SalePayment>? SalePayments { get; set; }
    }
}
