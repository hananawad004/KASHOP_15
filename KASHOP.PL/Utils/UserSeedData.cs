using KASHOP.BLL.common;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace KASHOP.PL.Utils
{
    public class UserSeedData : ISeedData
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public UserSeedData(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            this._userManager = userManager;
            this._configuration = configuration;
        }
        public Task SeedData()
        {
           CreateUserAsync("superadmin@kashop.com", "Super Admin", "superadmin", _configuration["SeedUsers:SuperAdminPassword"], AppRoles.SuperAdmin);
           CreateUserAsync("admin@kashop.com", "Admin", "admin", _configuration["SeedUsers:AdminPassword"], AppRoles.Admin);
           CreateUserAsync("user@kashop.com", "User", "user", _configuration["SeedUsers:UserPassword"], AppRoles.User);
            return Task.CompletedTask;
        }
        private async Task CreateUserAsync(string Email,String FullName,string UserName,string Password,string Role)
        {
            if (await _userManager.FindByEmailAsync(Email) != null) return;
            var user = new ApplicationUser
            {
                Email = Email,
                FullName = FullName,
                UserName = UserName,
                EmailConfirmed = true,
            };
            await _userManager.CreateAsync(user, Password);
            await _userManager.AddToRoleAsync(user, Role);
        }
    }
}
