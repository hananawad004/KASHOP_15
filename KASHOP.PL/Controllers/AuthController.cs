
using KASHOP.BLL;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.PL.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            var result = await _authService.RegisterAsync(registerRequest);
            if (!result.IsSuccess)
            {
                return result.ToErrorResponse();
            }
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var result= await _authService.LoginAsync(loginRequest);
            if (!result.IsSuccess) return result.ToErrorResponse();
            var tokens = result.Data;
            setRefreshTokenInCookie(tokens.RefreshToken, tokens.RefreshTokenExpiresAt);
            return Ok(new LoginResponse{ Token = tokens.AccessToken });

        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            Console.WriteLine($"Received UserId: {userId}");
            Console.WriteLine($"Received Token: {token}");
            var result = await _authService.ConfirmEmailAsync(userId, token);
            return result.IsSuccess ? Ok(new { message = "Email confirmed successfully." }) : result.ToErrorResponse();
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new { errors = new[] { "Refresh token is missing." } });
            }
            var result = await _authService.RefreshTokenAsync(refreshToken);
            if (!result.IsSuccess)
            {
                return result.ToErrorResponse();
            }
           return Ok(new LoginResponse { Token = result.Data });
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if(!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken);
             
            }
            deleteRefreshTokenCookie();
            return Ok(new { message = "Logged out successfully." });
        }

        private void setRefreshTokenInCookie(string refreshToken, DateTime expiresAt)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Expires = expiresAt,
                Secure = true, // Set to true in production for HTTPS
                SameSite = SameSiteMode.Strict, // Adjust based on your requirements
                Path = "/api/auth"
            };
            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
        private void deleteRefreshTokenCookie()
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // Set to true in production for HTTPS
                SameSite = SameSiteMode.Strict, // Adjust based on your requirements
                Path = "/api/auth"
            };
            Response.Cookies.Delete("refreshToken", cookieOptions);
        }
    }
}
