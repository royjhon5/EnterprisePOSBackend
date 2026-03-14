namespace EnterprisePOS.API.Services.AuthServices
{
    public interface IAuthService
    {
        public string GenerateJwtToken(string userId, string roleType, long tenantId);
    }
}
