using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Guests;
using BookingPoint.API.Domain.Entities.Rooms;
using BookingPoint.API.Domain.Entities.Tenants;

namespace BookingPoint.API.Domain.Entities.Bookings
{
    public class Booking : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public virtual Guest Guest { set; get; }
        public long GuestId { set; get; } 
        public virtual Room Room { set; get; }
        public long RoomId { set; get; }
        public string BookingCode { set; get; }
        public DateTimeOffset CheckIndDate { set; get; }
        public DateTimeOffset CheckOutDate { set; get; }
        public int TotalAmount { set; get; }
        public string PaymentStatus { set; get; }
        public string BookingStatus { set; get; }
    }
}
