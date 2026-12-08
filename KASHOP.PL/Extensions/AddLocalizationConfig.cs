using KASHOP.BLL.Settings;
using Microsoft.AspNetCore.Localization;

namespace KASHOP.PL.Extensions
{
    public static class AddLocalizationConfig
    {
        public static IServiceCollection AddLocalizationConf(this IServiceCollection services)
        {
            services.Configure<RequestLocalizationOptions>(options => {
                options.SetDefaultCulture(SupportedLanguges.Default);
                options.AddSupportedCultures(SupportedLanguges.Languages);
                options.AddSupportedUICultures(SupportedLanguges.Languages);
                options.RequestCultureProviders = new List<IRequestCultureProvider>
                {

                    new AcceptLanguageHeaderRequestCultureProvider()
                };
            });
            return services;
        }
    }
}
