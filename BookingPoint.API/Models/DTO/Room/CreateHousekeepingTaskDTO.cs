namespace EnterprisePOS.API.Models.DTO.Room
{
    public class CreateHousekeepingTaskDTO
    {
        public long RoomId { set; get; }
        public string ApplicationUserId { set; get; }
        public string TaskType { set; get; }
        public string Status { set; get; }
        public string? Notes { get; set; }
        public DateTimeOffset? CompletedDate { get; set; }
    }
    
    public class CreateHousekeepingTasksResultDTO: CreateHousekeepingTaskDTO
    {
        public long Id { set; get; }
    }
}
