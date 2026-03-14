using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Rooms
{
    public class RoomImage : BaseEntity
    {
        public virtual Room Room { set; get; }
        public long RoomId { set; get; }
        public string ImageUrl { set; get; }
    }
}
