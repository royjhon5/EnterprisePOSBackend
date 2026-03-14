namespace EnterprisePOS.API.Models.DTO.User
{
    public class LoginUserDTO
    {
        public long TenantId { set; get; }
        public string UserId { get; set; }
        public string Token { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string RoleType { get; set; }
        public string? MobileNumber { set; get; }
    }

    public class LoginCredentialDTO
    {
        public string UserName { set; get; }
        public string Password { set; get; }
    }
}
