namespace EnterprisePOS.API.Services.TenantServices
{
    public interface ITenantService
    {
        long CurrentTenantId { get; }
        Task SetTenantAsync(string host);
    }
}
