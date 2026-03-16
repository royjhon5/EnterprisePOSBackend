namespace EnterprisePOS.API.Models.DTO.Tenant
{
    public class CreateTenantDTO
    {
        public string Name { set; get; }
        public string Description { set; get; }
        public string Address { set; get; }
        public string ContactNumber { set; get; }
        public string Domain { set; get; }
        public string City { set; get; }
        public string Region { set; get; }
        public string Code { set; get; }
        public string Email { set; get; }
    }

    public class CreateTenantResultDTO : CreateTenantDTO
    {
        public long Id { set; get; }
        public List<CreateTenantSettingsResultDTO>? Settings { set; get; }
    }

    public class CreateTenantSettingsDTO
    {
        public string Key { get; set; }
        public string Value { set; get; }
        public string? Misc { set; get; }
    }
    public class CreateTenantSettingsResultDTO : CreateTenantSettingsDTO
    {
        public long Id { set; get; }
    }
}
