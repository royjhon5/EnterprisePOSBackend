namespace EnterprisePOS.API.Configurations
{
    public interface IRegistrar
    {
        void RegistrarService(IServiceCollection services, IConfiguration configuration);
    }
}
