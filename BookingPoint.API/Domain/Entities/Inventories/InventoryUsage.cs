using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Rooms;

namespace EnterprisePOS.API.Domain.Entities.Inventories
{
    public class InventoryUsage: BaseEntity
    {
        public long InventoryItemId { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
        public long? RoomId { get; set; }
        public virtual Room? Room { get; set; }
        public long? HousekeepingTaskId { get; set; }
        public virtual HousekeepingTask? HousekeepingTask { get; set; }
        public int QuantityUsed { get; set; }
        public DateTimeOffset UsedDate { get; set; }
        public string? Notes { get; set; }
    }
}
