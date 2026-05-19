using MailSender.Application.Handlers.Commands.MessageGroup.RequestModel;
using MailSender.Application.Handlers.Queries.MessageGroup.RequestModel;
using MailSender.Application.Handlers.Queries.MessageGroup.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace MailSender.WebApi.Controllers
{
    public class MessageGroupController: BaseApiController
    {
        public MessageGroupController(IMediator mediator) : base(mediator)
        {

        }

        [HttpGet]
        [Route("getMessageGroupListAsync")]
        [ProducesResponseType(typeof(ApplicationResult<List<MessageGroupVM>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetMessageGroupListAsync()
        {
            var result = await _mediator.Send(new GetMessageGroupListRequest());
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("deleteMessageGroupAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteMessageGroupAsync(DeleteMessageGroupCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("saveMessageGroupAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> SaveMessageGroupAsync(SaveMessageGroupCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }           
    }
}
