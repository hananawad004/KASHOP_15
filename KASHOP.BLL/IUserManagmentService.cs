using KASHOP.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IUserManagmentService
    {
         Task<List<UserResponse>>GetUsersAsync(CancellationToken cancellationToken = default);
    }
}
