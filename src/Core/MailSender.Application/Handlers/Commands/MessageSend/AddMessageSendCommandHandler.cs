using AutoMapper;
using MailSender.Application.Extensions;
using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Handlers.Queries.Attribute.Dto;
using MailSender.Application.Interfaces.File;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class AddMessageSendCommandHandler : IRequestHandler<AddMessageSendCommandRequest, ApplicationResult<AddMessageSendVM>>
    {
        private readonly IMapper _mapper;
        private readonly IMessageService _messageService;
        private readonly ICsvProcess _csvProcess;
        public AddMessageSendCommandHandler(ICsvProcess csvProcess, IMapper mapper, IMessageService messageService)
        {
            _csvProcess = csvProcess;
            _mapper = mapper;
            _messageService = messageService;
        }
        public async Task<ApplicationResult<AddMessageSendVM>> Handle(AddMessageSendCommandRequest request, CancellationToken cancellationToken)
        {
            if (!File.Exists(request.FilePath))
            {
                return ApplicationResult<AddMessageSendVM>.Fail($"Could not be found file.(File Path : {request.FilePath})");
            }

            string errMsg = String.Empty;
            var columnHeaders = _csvProcess.GetColumnHeaders(request.FilePath, out errMsg);
            if (!string.IsNullOrEmpty(errMsg))
                return ApplicationResult<AddMessageSendVM>.Fail(errMsg);

            if (columnHeaders.Count == 0)
                return ApplicationResult<AddMessageSendVM>.Fail("Could not be found headers");

            var addMessageSendResult = await _messageService.AddMessageSendAsync(request, cancellationToken);

            if (!addMessageSendResult.Succeeded)
                return ApplicationResult<AddMessageSendVM>.Fail(addMessageSendResult.UserMessage);

            var attrList = await _messageService.GetMessageGroupAttributes(request.MessageGroupId, cancellationToken);
            var attrListDto = _mapper.Map<IList<Domain.Entities.MailSender.Attribute>, IList<AttributeDto>>(attrList);

            var vm = new AddMessageSendVM()
            {
                MessageSendId = addMessageSendResult.Data,
                Attributes = attrListDto.ToList(),
            };

            vm.ColumnMappings = GetAutoColumnMapping(columnHeaders, vm.Attributes);

            return ApplicationResult<AddMessageSendVM>.Success(vm);
        }

        private List<ColumnMapping> GetAutoColumnMapping(List<string> columnHeaders, List<AttributeDto> attributes)
        {
            var attrNames = attributes.Select(x=>x.Name).ToList();

            List<ColumnMapping> columnMappings = new List<ColumnMapping>();

            string userNameHeader = "username".GetSmiliarString(columnHeaders);
            
            var compareHeaders = columnHeaders.Where(x => (x.ToLower().Trim() != "key") && ((x != userNameHeader))).ToList();
            foreach (var header in compareHeaders)
            {
                var mapping = new ColumnMapping(header);
                var similiarAttr = header.GetSmiliarString(attrNames);
                if (!string.IsNullOrEmpty(similiarAttr))
                {
                    var usedBefore = columnMappings.Select(x => x.Attribute.Name).Contains(similiarAttr);
                    if (usedBefore)
                        continue;

                    var attr = attributes.FirstOrDefault(x=>x.Name == similiarAttr);
                    mapping.Attribute = attr;
                }

                columnMappings.Add(mapping);
            }
            return columnMappings;
        }
    }
}