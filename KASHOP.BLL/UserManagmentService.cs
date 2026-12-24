using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public class UserManagmentService : IUserManagmentService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserManagmentService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<List<UserResponse>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
           var users= await _userManager.Users.AsNoTracking().ToListAsync(cancellationToken);
           
            var Response = new List<UserResponse>();
            foreach(var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userResponse=user.Adapt<UserResponse>(); 
                userResponse.Role = roles.FirstOrDefault();
                userResponse.IsBlocked =IsBlocked(user);
                Response.Add(userResponse);
            }
            return Response;
        }
        private bool IsBlocked(ApplicationUser user)
        {
            return user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.Now.AddYears(100);
        }
    }
}
