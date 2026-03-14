using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Bookings;
using BookingPoint.API.Domain.Entities.Guests;
using BookingPoint.API.Domain.Entities.Inventories;
using BookingPoint.API.Domain.Entities.Payments;
using BookingPoint.API.Domain.Entities.Rooms;
using BookingPoint.API.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace BookingPoint.API.Domain.Entities.Tenants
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
