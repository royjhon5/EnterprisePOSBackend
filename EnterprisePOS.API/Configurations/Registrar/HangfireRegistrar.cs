//using EnterprisePOS.API.Configurations;
//using Hangfire;
//using Hangfire.SqlServer;

//namespace JobPoint.API.Configurations.Registrar
//{
//    public class HangfireRegistrar : IRegistrar
//    {
//        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddHangfire(config => config
//               .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
//               .UseSimpleAssemblyNameTypeSerializer()
//               .UseRecommendedSerializerSettings()
//               .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
//               {
//                   CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
//                   SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
//                   QueuePollInterval = TimeSpan.Zero,
//                   UseRecommendedIsolationLevel = true,
//                   DisableGlobalLocks = true
//               }));

//            services.AddHangfireServer();
//        }
//    }
//}
