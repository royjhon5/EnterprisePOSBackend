using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Bookings;
using EnterprisePOS.API.Domain.Entities.Guests;
using EnterprisePOS.API.Domain.Entities.Inventories;
using EnterprisePOS.API.Domain.Entities.Payments;
using EnterprisePOS.API.Domain.Entities.Rooms;
using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Domain.Entities.Tenants
{
    public class Tenant : BaseEntity
    {
        public string Name { set; get; }
        public string Description { set; get; }
        public string Address { set; get; }
        public string ContactNumber { set; get; }
        public string Domain { set; get; }
        public string City { set; get; }
        public string Region { set; get; }
        public string Code { set; get; }
        public string Email { set; get; }
        public ICollection<TenantSetting>? TenantSettings { set; get; }
        public ICollection<ApplicationUser>? ApplicationUsers { set; get; }
        public ICollection<Guest>? Guests { set; get; }
        public ICollection<Booking>? Bookings { set; get; }
        public ICollection<Room>? Rooms { set; get; }
        public ICollection<Payment>? Payments { set; get; }
        public ICollection<InventoryItem>? InventoryItems { set; get; }
    }
}
