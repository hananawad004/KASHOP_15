using KASHOP.BLL.Settings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Extensions
{
    public static class BuisnessLogicRegistartion
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IUserManagmentService, UserManagmentService>();
            //services.AddScoped<ISeedData, RoleSeedData>();
            MapsterConfig.RegisterMappings();
            return services;
        }
    }
}
