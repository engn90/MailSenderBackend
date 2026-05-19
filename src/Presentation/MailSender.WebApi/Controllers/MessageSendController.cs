using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Handlers.Queries.MessageSend.RequestModel;
using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MailSender.WebApi.Controllers
{
    public class MessageSendController : BaseApiController
    {
        public MessageSendController(IMediator mediator) : base(mediator)
        {

        }

        [HttpPost]
        [Route("addMessageSendAsync")]
        [ProducesResponseType(typeof(ApplicationResult<AddMessageSendVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> AddMessageSendAsync(AddMessageSendCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("addMappedColumnsAsync")]
        [ProducesResponseType(typeof(ApplicationResult<AddMappedColumnsVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> AddMappedColumnsAsync(AddMappedColumnsCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("updateMessageSendStatusAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UpdateMessageSendStatusAsync(UpdateMessageSendStatusRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }
        [HttpPost]
        [Route("updateMessageSendDetailStatusAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UpdateMessageSendDetailStatusAsync(UpdateMessageSendDetailStatusRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("messageSendSetScheduleAsync")]
        [ProducesResponseType(typeof(ApplicationResult<Empty>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> MessageSendSetScheduleAsync(MessageSendSetScheduleRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpPost]
        [Route("uploadCsvAsync")]
        [ProducesResponseType(typeof(ApplicationResult<UploadCsvVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UploadCsvAsync([FromForm] UploadCsvCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }

        [HttpGet]
        [Route("getMessageSendListAsync")]
        [ProducesResponseType(typeof(ApplicationResult<MessageSendVM>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetMessageSendListAsync()
        {
            var result = await _mediator.Send(new GetMessageSendListRequest());
            return PrepareResult(result);
        }

        [HttpGet]
        [Route("getMessageSendDetailListAsync")]
        [ProducesResponseType(typeof(ApplicationResult<List<GetMessageSendDetailVM>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetMessageSendDetailListAsync([FromQuery] GetMessageSendDetailListRequest request)
        {
            var result = await _mediator.Send(request);
            return PrepareResult(result);
        }
    }
}
