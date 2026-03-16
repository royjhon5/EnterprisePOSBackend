using EnterprisePOS.API.Configurations;
using EnterprisePOS.API.Services;
using MediatR;

namespace JobPoint.API.Configurations.Registrar
{
    public class MediatorRegistrar : IRegistrar
    {
        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ServiceFactory>(p => p.GetService!);

            services.Scan(scan => scan
                .FromAssembliesOf(typeof(IMediator), typeof(IMediatorHandler))
                .AddClasses()
                .AsImplementedInterfaces());

            var provider = services.BuildServiceProvider();

            provider.GetRequiredService<IMediator>();
        }
    }
}
