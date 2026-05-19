using MailSender.Application.Handlers.Commands.Template.RequestModel;
using MailSender.Application.Handlers.Queries.Template.RequestModel;
using MailSender.Application.Handlers.Queries.Template.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MailSender.WebApi.Controllers
{
    public class TemplateController: BaseApiController
    {
        public TemplateController(IMediator mediator) : base(mediator)
        {

        }

        [HttpGet]
        [Route("getTemplatesListAsync")]
        [ProducesResponseType(typeof(ApplicationResult<GetTemplateListVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetTemplatesListAsync()
        {
            var result = await _mediator.Send(new GetTemplateListRequest());
            return PrepareResult(result);
        }

        [HttpGet]
        [Route("getTemplateByIdAsync")]
        [ProducesResponseType(typeof(ApplicationResult<GetTemplateByIdVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetTemplateByIdAsync([FromQuery]GetTemplateByIdRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("saveTemplateAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> SaveTemplateAsync(SaveTemplateCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("deleteTemplateAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteTemplateAsync(DeleteTemplateCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }
    }
}
