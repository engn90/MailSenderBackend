using MailSender.Application.Handlers.Commands.Attribute.RequestModels;
using MailSender.Application.Handlers.Queries.Attribute.RequestModels;
using MailSender.Application.Handlers.Queries.Attribute.ViewModels;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MailSender.WebApi.Controllers
{
    public class AttributeController : BaseApiController
    {
        public AttributeController(IMediator mediator) :base(mediator)
        {
        }

        [HttpPost]
        [Route("addAttributeAsync")]
        [ProducesResponseType(typeof(ApplicationResult<int>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> AddAttributeAsync(AddAttributeCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("updatettributeAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UpdateAttributeAsync(UpdateAttributeCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("deleteAttributeAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteAttributeAsync(DeleteAttributeCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpGet]
        [Route("getAttributesListAsync")]
        [ProducesResponseType(typeof(ApplicationResult<GetAttributeListVm>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAttributesListAsync()
        {
            var result = await _mediator.Send(new GetAttributeListRequest());
            return PrepareResult(result);
        }
    }
}
