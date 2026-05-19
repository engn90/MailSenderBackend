using AutoMapper;
using MailSender.Application.Handlers.Queries.MessageSend.Dto;
using MailSender.Application.Handlers.Queries.MessageSend.RequestModel;
using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.MessageSend
{
    public class GetMessageSendListQueryHandler : IRequestHandler<GetMessageSendListRequest, ApplicationResult<MessageSendVM>>
    {
        private readonly IMessageService _messageService;
        private readonly IMapper _mapper;
        public GetMessageSendListQueryHandler(IMessageService messageService, IMapper mapper)
        {
            _messageService = messageService;
            _mapper = mapper;
        }
        public async Task<ApplicationResult<MessageSendVM>> Handle(GetMessageSendListRequest request, CancellationToken cancellationToken)
        {
            var getListResult = await _messageService.GetMessageSendListAsync(cancellationToken);
            if (!getListResult.Succeeded)
                return ApplicationResult<MessageSendVM>.Fail(getListResult.UserMessage);

            var messageSendDtoList = _mapper.Map<IList<Domain.Entities.MailSender.MessageSend>, IList<MessageSendDto>>(getListResult.Data).ToList();
            var viewModel = new MessageSendVM()
            {
                MessageSends = messageSendDtoList
            };

            return ApplicationResult<MessageSendVM>.Success(viewModel);
        }
    }
}
