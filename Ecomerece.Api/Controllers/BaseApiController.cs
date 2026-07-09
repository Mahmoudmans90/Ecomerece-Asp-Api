using Microsoft.AspNetCore.Mvc;
 using Microsoft.AspNetCore.Http;
using Ecomerece.Application.Common;

namespace Ecomerece.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> res)
        {
            if (res.IsSucced)
            {
                return new OkObjectResult(res.value);
            }
            return ToProplem(res.Errors);
        }
        public static ActionResult<T> ToActionResult<T>(Result res)
        {
            if (res.IsSucced)
            {
                return new OkResult();
            }
            return ToProplem(res.Errors);
        }
        public static ObjectResult ToProplem(IReadOnlyList<Error> errors)
        {
            var first = errors[0];
            var status = errors[0].Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError

            };
            var proplem = new ProblemDetails
            {
                Status = status,
                Title = first.Code,
                Detail = first.Message,
                Extensions = { ["errors"] = errors }
            };
            return new ObjectResult(proplem)
            {
                StatusCode = status
            };
        }
    }
}
