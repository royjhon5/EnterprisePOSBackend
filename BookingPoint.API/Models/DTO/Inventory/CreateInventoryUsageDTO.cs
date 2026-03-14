using EnterprisePOS.API.Domain.Entities.Inventories;
using EnterprisePOS.API.Domain.Entities.Rooms;

namespace EnterprisePOS.API.Models.DTO.Inventory
{
    public class CreateInventoryUsageDTO
    {
        public long InventoryItemId { get; set; }
        public long? RoomId { get; set; }
        public long? HousekeepingTaskId { get; set; }
        public int QuantityUsed { get; set; }
        public DateTimeOffset UsedDate { get; set; }
        public string? Notes { get; set; }
    }

    public class CreateInventoryUsageResultDTO : CreateInventoryUsageDTO
    {
        public long Id { set; get; }
        public string RoomName { set; get; }
        public string InventoryName { set; get; }
    }
}
