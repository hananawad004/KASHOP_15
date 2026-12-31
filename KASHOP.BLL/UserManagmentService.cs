using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public class UserManagmentService : IUserManagmentService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly  IUnitofWork _unitOfWork;
        private readonly ILogger<AuthService> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UserManagmentService(UserManager<ApplicationUser> userManager, IUnitofWork unitOfWork, ILogger<AuthService> logger, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _roleManager = roleManager;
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
     

        public async Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request, string CurrentUserId)
        {
            if (userId == CurrentUserId)
            {
                return Result<bool>.Forbidden(["You cannot block yourself."]);
            }
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result<bool>.NotFound(["User not found."]);
            }
            var targetRole = await _userManager.GetRolesAsync(user);
            if (targetRole.Contains(AppRoles.SuperAdmin))
            {
                return Result<bool>.Forbidden(["You cannot block a Super Admin."]);
            }
            if (targetRole.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(CurrentUserId);
                var isCurrentUserSuperAdmin = CurrentUserId is not null && await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);
                if (!isCurrentUserSuperAdmin)
                {
                    return Result<bool>.Forbidden(["Only Super Admin can block an Admin."]);
                }
            }

            var BlockedUntil = request.DurationInDays is null ? DateTimeOffset.MaxValue
                   : DateTimeOffset.Now.AddDays(request.DurationInDays.Value);
            user.BlockedUntil = BlockedUntil;
            user.BlockReason = request.Reason;
            user.LockoutEnd = BlockedUntil;
            await _userManager.UpdateAsync(user);
            await RevokedRefreshTokenAsync(userId);
            _logger.LogWarning("User {UserId} has been blocked was blocked by Admin {CurrentUserId} until {BlockedUntil}. Reason: {Reason}", userId, CurrentUserId, BlockedUntil, request.Reason);
            return Result<bool>.Success(true);
        }
     

        public async Task<Result<bool>> UnBlockUserAsync(string userId, string CurrentUserId)
        {
           var user = await _userManager.FindByIdAsync(userId);
            if (user is  null)
            {
                return Result<bool>.NotFound(["User not found."]);
            }
            var targetRole = await _userManager.GetRolesAsync(user);
            if (targetRole.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(CurrentUserId);
                var isCurrentUserSuperAdmin = CurrentUserId is not null && await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);
                if (!isCurrentUserSuperAdmin)
                {
                    return Result<bool>.Forbidden(["Only Super Admin can unblock an Admin."]);
                }
               
            }
            user.BlockedUntil = null;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
            await _userManager.UpdateAsync(user);
            return Result<bool>.Success(true);

        }

        public async Task<Result<bool>> ChangeUserRoleAsync(string userId, ChangeRoleRequest request, string CurrentUserId)
        {
            if(userId == CurrentUserId)
            {
                return Result<bool>.Forbidden(["You cannot change your own role."]);
            }
            var role = await _roleManager.FindByNameAsync(request.Role);
            if (role is null)
            {
                return Result<bool>.NotFound(["Role not found."]);
            }
            var newRole = role.Name;
            var user = await _userManager.FindByIdAsync(userId);
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Count==1 && currentRoles[0]==request.Role)
            {
               return Result<bool>.Success(true);
            }
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);
            await RevokedRefreshTokenAsync(user.Id);
            return Result<bool>.Success(true);
        }

        //helper method 
        private bool IsBlocked(ApplicationUser user)
        {
            return user.BlockedUntil.HasValue && user.BlockedUntil.Value > DateTimeOffset.Now;
        }
        private async Task RevokedRefreshTokenAsync(string userId)
        {
            var activeTokens = await _unitOfWork.RefreshTokens.GetAsync(
                filter: rt => rt.UserId == userId
                && rt.RevokedAt == null
                && rt.ExpiresAt > DateTime.UtcNow,
                tracked: true
                );

            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;

            }
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
