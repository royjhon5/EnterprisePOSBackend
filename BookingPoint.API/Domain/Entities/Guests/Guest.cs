using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Tenants;

namespace BookingPoint.API.Domain.Entities.Guests
{
    public class Guest : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string Email { set; get; }
        public string PhoneNumber { set; get; }
        public string Address { set; get; }
    }
}
