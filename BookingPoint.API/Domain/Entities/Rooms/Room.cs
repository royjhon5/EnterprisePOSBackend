using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Inventories;
using EnterprisePOS.API.Domain.Entities.Tenants;

namespace EnterprisePOS.API.Domain.Entities.Rooms
{
    public class Room : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public string Name { get; set; }
        public string Number { set; get; }
        public string Type { set; get; }
        public int Capacity { set; get; }
        public decimal BasePrice { set; get; }
        public string Status { set; get; }
        public string? Description { set; get; }
        public int Ratings { set; get; }
        public string? PrimaryImageUrl { set; get; }
        public ICollection<RoomImage>? Images { set; get; }
        public ICollection<Facility>? Facilities { set; get; }
        public ICollection<Highlight>? Highlights { set; get; }
        public ICollection<Comment>? Comments { set; get; }
        public ICollection<HousekeepingTask>? HousekeepingTasks { set; get; }
        public ICollection<MaintenanceRequest>? MaintenanceRequest { set; get; }
        public ICollection<RoomInventory>? RoomInventories { set; get; }
        public ICollection<InventoryUsage>? InventoryUsages { get; set; }
    }
}
