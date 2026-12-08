using KASHOP.PL.Utils;

namespace KASHOP.PL.Extensions
{
    public static class SeedingRegistration
    {
        public static IServiceCollection AddSeedingData(this IServiceCollection services)
        {
            services.AddScoped<ISeedData, RoleSeedData>();
            return services;
        }
    }
}
