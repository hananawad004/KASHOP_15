using KASHOP.PL.Autherization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public class UserController : ControllerBase
    {
        public UserController()
        {
        }

        [Authorize (Policy = AppPolicies.SuperAdminOnly)]
        public async Task<IActionResult> ChangeRole()
        {
           
        }
    }
}
