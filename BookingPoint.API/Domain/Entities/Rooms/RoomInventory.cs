using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.Inventories;

namespace BookingPoint.API.Domain.Entities.Rooms
{
    public class RoomInventory : BaseEntity
    {
        public long RoomId { get; set; }
        public virtual Room Room { get; set; }
        public long InventoryItemId { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
        public int Quantity { get; set; }
    }

}
