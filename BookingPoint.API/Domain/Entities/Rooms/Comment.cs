using EnterprisePOS.API.Domain.Entities.Base;

namespace EnterprisePOS.API.Domain.Entities.Rooms
{
    public class Comment : BaseEntity
    {
        public long RoomId { set; get; }
        public virtual Room Room { set; get; }
        public string Name { get; set; }
    }
}
