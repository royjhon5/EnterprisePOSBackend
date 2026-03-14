namespace EnterprisePOS.API.Models.DTO.Room
{
    public class CreateRoomDTO
    {
        public string Name { get; set; }
        public string Number { set; get; }
        public string Type { set; get; }
        public string? Description { set; get; }
        public int Capacity { set; get; }
        public decimal BasePrice { set; get; }
        public int Ratings { set; get; }
    }
    public class CreateRoomResultDTO: CreateRoomDTO
    {
        public long Id { get; set; }
        public decimal EffectivePrice { set; get; }
        public string? AppliedRuleName { set; get; }
        public long? AppliedRuleId { set; get; }
        public string? PrimaryImageUrl { set; get; }
        public List<CreateRoomImagesResultDTO>? Images { set; get; }
        public List<CreateFacilityResultDTO>? Facilities { set; get; }
        public List<CreateFacilityResultDTO>? Highlights { set; get; }
        public List<CreateFacilityResultDTO>? Comments { set; get; }
    }

    public class CreateRoomImagesDTO
    {
        public string Url { set; get; }
    }

    public class CreateRoomImagesResultDTO : CreateRoomImagesDTO
    {
        public long Id { set; get; }
    }

    public class CreateFacilityDTO
    {
        public string Name { set; get; }
    }

    public class CreateFacilityResultDTO : CreateFacilityDTO
    {
        public long Id { set; get; }
    }
}
