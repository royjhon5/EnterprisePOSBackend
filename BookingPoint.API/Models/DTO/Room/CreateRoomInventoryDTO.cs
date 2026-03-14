using EnterprisePOS.API.Domain.Entities.Inventories;

namespace EnterprisePOS.API.Models.DTO.Room
{
    public class CreateRoomInventoryDTO
    {
        public long RoomId { get; set; }
        public long InventoryItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateRoomInventoryResultDTO : CreateRoomInventoryDTO
    {
        public long Id { set; get; }
        public string Name { set; get; }
    }
}
