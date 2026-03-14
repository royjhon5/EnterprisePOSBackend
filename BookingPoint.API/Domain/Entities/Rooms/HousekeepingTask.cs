using BookingPoint.API.Domain.Entities.Base;
using BookingPoint.API.Domain.Entities.User;

namespace BookingPoint.API.Domain.Entities.Rooms
{
    public class HousekeepingTask: BaseEntity
    {
        public long RoomId { get; set; }
        public virtual Room Room { get; set; }
        public string ApplicationUserId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        public string TaskType { get; set; } 
        public string Status { get; set; } 
        public string? Notes { get; set; }
        public DateTimeOffset? CompletedDate { get; set; }
    }
}
