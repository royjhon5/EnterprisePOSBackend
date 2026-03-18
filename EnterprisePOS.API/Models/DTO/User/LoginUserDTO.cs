namespace EnterprisePOS.API.Models.DTO.User
{
    public class LoginUserDTO
    {
        public long TenantId { get; set; }
        public string UserId { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string MobileNumber { get; set; } = default!;
        public string RoleType { get; set; } = default!;
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime AccessTokenExpiresAt { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }
    }

    public class LoginCredentialDTO
    {
        public string UserName { set; get; }
        public string Password { set; get; }
    }

    public class RefreshTokenRequestDTO
    {
        public string RefreshToken { get; set; } = default!;
    }

    public class RefreshTokenResponseDTO
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime AccessTokenExpiresAt { get; set; }
        public DateTime RefreshTokenExpiresAt { get; set; }
    }
}
