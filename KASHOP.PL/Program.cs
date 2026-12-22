using FluentAssertions.Common;
using KASHOP.BLL;
using KASHOP.BLL.Extensions;
using KASHOP.BLL.Settings;
using KASHOP.DAL.Data;
using KASHOP.DAL.Extensions;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using KASHOP.PL.Extensions;
using KASHOP.PL.Handlers;
using KASHOP.PL.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Globalization;
using System.Text;

namespace KASHOP.PL
{
    public class Program
    {
        private static object jwtBearerDefaults;

        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            
            builder.Services.AddDataAccessLayer(builder.Configuration);
            builder.Services.AddBusinessLogicLayer();
            builder.Services.AddAuthenticationConfig(builder.Configuration);
            builder.Services.AddLocalizationConf();
            builder.Services.AddSeedingData();
            //builder.Services.AddScoped<BLL.IEmailService, EmailService>();
            builder.Services.AddTransient<BLL.IEmailService, EmailService>();
          
            MapsterConfig.RegisterMappings();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            });
            var app = builder.Build();
            app.UseSerilogRequestLogging();
            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseHttpsRedirection();
            app.UseRequestLocalization();
            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();
             
            using(var scope = app.Services.CreateScope())
            {
               var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    var seeders = scope.ServiceProvider.GetServices<ISeedData>();
                    foreach (var seeder in seeders)
                    {
                        await seeder.SeedData();
                    }

                }
                catch (Exception ex)
                {
                    logger.LogCritical(ex, "An error occurred while seeding the database.");
                }
            }
            app.Run();
        }
    }
}
