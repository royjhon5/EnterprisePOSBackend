using BookingPoint.API.Domain.Entities.Base;

namespace BookingPoint.API.Domain.Entities.Rooms
{
    public class Highlight : BaseEntity
    {
        public long RoomId { set; get; }
        public virtual Room Room { set; get; }
        public string Name { get; set; }
    }
}
