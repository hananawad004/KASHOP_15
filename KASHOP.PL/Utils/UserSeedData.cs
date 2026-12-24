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
        public async Task SeedData()
        {
           await CreateUserAsync("superadmin@kashop.com", "Super Admin", "superadmin", _configuration["SeedUsers:SuperAdminPassword"], AppRoles.SuperAdmin);
           await CreateUserAsync("admin@kashop.com", "Admin", "admin", _configuration["SeedUsers:AdminPassword"], AppRoles.Admin);
           await CreateUserAsync("user@kashop.com", "User", "user", _configuration["SeedUsers:UserPassword"], AppRoles.User);
           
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
          var createResult= await _userManager.CreateAsync(user, Password);
            if(!createResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user.{Email} : {GetErrors(createResult)}");
            }
           var RoleResult= await _userManager.AddToRoleAsync(user, Role);
            if(!RoleResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to assign role {Role} to user {Email}: {GetErrors(RoleResult)}");
            })
        }

        private static string GetErrors(IdentityResult createResult)
        {
            return string.Join(", ", createResult.Errors.Select(e => e.Description));
        }
    }
}
