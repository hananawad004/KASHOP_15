using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IAuthService
    {
        Task<Result<bool>> RegisterAsync(RegisterRequest registerRequest);
        Task<Result<LoginResponse>> LoginAsync(LoginRequest loginRequest);
        Task<Result<bool>> ConfirmEmailAsync(
        string userId,
        string token
    );
    }
}
