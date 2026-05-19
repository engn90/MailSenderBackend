using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace MailSender.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        protected readonly IMediator _mediator;

        public BaseApiController(IMediator mediator)
        {
            _mediator = mediator;
        }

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
