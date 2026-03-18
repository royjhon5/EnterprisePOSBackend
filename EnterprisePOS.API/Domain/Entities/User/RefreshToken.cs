namespace EnterprisePOS.API.Domain.Entities.User
{
    public class RefreshToken
    {
        public long Id { get; set; }

        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        public string Token { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? RevokedAt { get; set; }
        public bool IsUsed { get; set; }

        public string? CreatedByIp { get; set; }
        public string? RevokedByIp { get; set; }
    }
}
