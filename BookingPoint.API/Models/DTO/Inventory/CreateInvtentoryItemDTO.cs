using BookingPoint.API.Domain.Entities.Inventories;
using BookingPoint.API.Domain.Entities.Rooms;

namespace BookingPoint.API.Models.DTO.Inventory
{
    public class CreateInvtentoryItemDTO
    {
        public long TenantId { set; get; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public int ReorderLevel { get; set; }
    }

    public class UpdateInventoryItemDTO
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public int ReorderLevel { get; set; }
    }

    public class CreateInvtentoryItemResultDTO : CreateInvtentoryItemDTO
    {
        public long Id { set; get; }
    }
}
