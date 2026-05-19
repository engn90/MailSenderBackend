using Microsoft.AspNetCore.Mvc;

namespace Identity.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController: ControllerBase
    {


        protected IActionResult PrepareResult<T>(T value, object obj = null)
        {
            if (value == null)
            {
                return new NotFoundObjectResult(obj);
            }

            return new OkObjectResult(value);
        }
    }
}
