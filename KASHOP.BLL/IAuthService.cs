using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IAuthService
    {
        Task<Result<bool>> RegisterAsync(RegisterRequest registerRequest);
        Task<Result<AuthTokens>> LoginAsync(LoginRequest loginRequest);
        Task<Result<bool>> ConfirmEmailAsync(
        string userId,
        string token
    );
        Task<Result<string>> RefreshTokenAsync(string refreshToken);
        Task<Result<bool>> LogoutAsync(string refreshToken);
    }
}
