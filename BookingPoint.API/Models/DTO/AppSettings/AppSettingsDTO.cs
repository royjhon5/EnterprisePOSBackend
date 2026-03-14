namespace EnterprisePOS.API.Models.DTO.AppSettings
{
    public class AppSettingsDTO
    {
        public long TenantId { set; get; }
        public string? HEADERCOLOR { set; get; }
        public string? HEADERERLOGO { set; get; }
        public string? PRIMARYCOLOR { set; get; }
        public string? SECONDARYCOLOR { set; get; }
        public string? TERTIARYCOLOR { set; get; }
        public string? FOOTERCOLOR { set; get; }
        public string? FOOTERLOGO { set; get; }
        public string? FAVICON { set; get; }
        public string? WEBSITETITLE { set; get; }
        public string? TERMSANDCONDITION { set; get; }
        public string? PRIVACYPOLICY { set; get; }
        public string? CONTACTNUMBER { set; get; }
        public string? EMAILADDRESS { set; get; }
    }

    public class UpdateAppSettingsDTO
    {
        public long Id { set; get; }
        public long TenantId { set; get; }
        public string? HEADERCOLOR { set; get; }
        public string? HEADERERLOGO { set; get; }
        public string? PRIMARYCOLOR { set; get; }
        public string? SECONDARYCOLOR { set; get; }
        public string? TERTIARYCOLOR { set; get; }
        public string? FOOTERCOLOR { set; get; }
        public string? FOOTERLOGO { set; get; }
        public string? FAVICON { set; get; }
        public string? WEBSITETITLE { set; get; }
        public string? TERMSANDCONDITION { set; get; }
        public string? PRIVACYPOLICY { set; get; }
        public string? CONTACTNUMBER { set; get; }
        public string? EMAILADDRESS { set; get; }
    }
}
