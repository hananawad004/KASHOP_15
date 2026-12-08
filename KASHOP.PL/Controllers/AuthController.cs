
using KASHOP.BLL;
using KASHOP.DAL.DTO.Requests;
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
                return BadRequest(new { errors = result.Error });
            }
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var result= await _authService.LoginAsync(loginRequest);
            return result.IsSuccess ?Ok(result.Data) : BadRequest(new { errors = result.Error });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            Console.WriteLine($"Received UserId: {userId}");
            Console.WriteLine($"Received Token: {token}");
            var result = await _authService.ConfirmEmailAsync(userId, token);
            return result.IsSuccess ? Ok(new { message = "Email confirmed successfully." }) : BadRequest(new { errors = result.Error });
        }
     }
}
