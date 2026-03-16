
using EnterprisePOS.API.Configurations;
using EnterprisePOS.API.Models;
using EnterprisePOS.API.Models.DTO.BlobStorage;

namespace JobPoint.API.Configurations.Registrar
{
    public class AppSettingsRegistrar : IRegistrar
    {
        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JWTConfig>(configuration.GetSection("JWTConfig"));
            services.Configure<BlobContainerDTO>(configuration.GetSection("BlobContainers"));
        }
    }
}
