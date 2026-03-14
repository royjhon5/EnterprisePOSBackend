using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.User;

namespace EnterprisePOS.API.Domain.Entities.Rooms
{
    public class MaintenanceRequest: BaseEntity
    {
        public long RoomId { get; set; }
        public virtual Room Room { get; set; }
        public string IssueDescription { get; set; }
        public string Priority { get; set; } 
        public string Status { get; set; }
        public string ApplicationUserId { set; get; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        public DateTimeOffset? ResolvedDate { get; set; }
    }
}
