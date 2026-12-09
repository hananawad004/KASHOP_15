using KASHOP.BLL.common;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            var body = new {errors=result.Error };
           if (result.ErrorType == ErrorType.Validation)
            {
                return new BadRequestObjectResult(body);
            }
            else if (result.ErrorType == ErrorType.UnAuthorized)
            {
                return new UnauthorizedObjectResult(body);
            }
            else if (result.ErrorType == ErrorType.Forbidden)
            {
                return new ObjectResult(body) { StatusCode = 403 };
            }
            else if (result.ErrorType == ErrorType.NotFound)
            {
                return new NotFoundObjectResult(body);
            }
            else if (result.ErrorType == ErrorType.Conflict)
            {
                return new ConflictObjectResult(body);
            }
            else
            {
                return new OkObjectResult(result.Data);
            }


        }
    }
}
