using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Bookings;
using BookingPoint.API.Domain.Entities.Tenants;

namespace BookingPoint.API.Domain.Entities.Payments
{
    public class Payment : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public virtual Booking Booking { set; get; }
        public int BookingId  { set; get; }
        public string PaymentMethod { set; get; }
        public decimal Amount { set; get; }
        public DateTimeOffset TransactionDate { set; get; }
        public string ReferenceNumber { set; get; }
        public string Status { set; get; }
    }
}
