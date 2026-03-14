using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Rooms;
using BookingPoint.API.Domain.Entities.Tenants;

namespace BookingPoint.API.Domain.Entities.Inventories
{
    public class InventoryItem : BaseEntity
    {
        public long TenantId { set; get; }
        public virtual Tenant Tenant { set; get; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public int ReorderLevel { get; set; }
        public ICollection<RoomInventory>? RoomInventories { get; set; }
        public ICollection<InventoryUsage>? InventoryUsages { get; set; }
    }
}
