using AutoMapper;
using MailSender.Application.Handlers.Queries.MessageSend.RequestModel;
using MailSender.Application.Handlers.Queries.MessageSend.ViewModel;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MailSender.Application.Models.NoSql.Collections;
using MediatR;

namespace MailSender.Application.Handlers.Queries.MessageSend
{
    public class GetMessageSendDetailListQueryHandler : IRequestHandler<GetMessageSendDetailListRequest, ApplicationResult<List<GetMessageSendDetailVM>>>
    {
        private readonly INoSqlService _noSqlService;
        private readonly IMapper _mapper;
        public GetMessageSendDetailListQueryHandler(INoSqlService noSqlService, IMapper mapper)
        {
            _noSqlService = noSqlService;
            _mapper = mapper;
        }
        public async Task<ApplicationResult<List<GetMessageSendDetailVM>>> Handle(GetMessageSendDetailListRequest request, CancellationToken cancellationToken)
        {
            var getCollectionResult = await _noSqlService.GetAllMessageSendDetailCollectionAsync(request.MessageSendId, cancellationToken);
            if (!getCollectionResult.Succeeded)
                return  ApplicationResult<List<GetMessageSendDetailVM>>.Fail(getCollectionResult.UserMessage);

            var viewModel = _mapper.Map<IList<MessageSendDetailCollection>, IList<GetMessageSendDetailVM>>(getCollectionResult.Data).ToList();

            return ApplicationResult<List<GetMessageSendDetailVM>>.Success(viewModel);
        }
    }
}
