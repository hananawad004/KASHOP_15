using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IUserManagmentService
    {
         Task<List<UserResponse>>GetUsersAsync(CancellationToken cancellationToken = default);
         Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request,string CurrentUserId);
         Task<Result<bool>> UnBlockUserAsync(string userId, string CurrentUserId);
    }
}
