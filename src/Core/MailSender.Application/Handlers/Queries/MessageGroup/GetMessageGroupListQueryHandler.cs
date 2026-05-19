using AutoMapper;
using MailSender.Application.Handlers.Queries.MessageGroup.Dto;
using MailSender.Application.Handlers.Queries.MessageGroup.RequestModel;
using MailSender.Application.Handlers.Queries.MessageGroup.ViewModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.MailSender;
using MediatR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Queries.MessageGroup
{
    public class GetMessageGroupListQueryHandler : IRequestHandler<GetMessageGroupListRequest, ApplicationResult<List<MessageGroupVM>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetMessageGroupListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ApplicationResult<List<MessageGroupVM>>> Handle(GetMessageGroupListRequest request, CancellationToken cancellationToken)
        {
            var messageGroupTemplateRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();
            var templateTypeRepo = _unitOfWork.GetRepositoryAsync<TemplateType>();

            var messageGroupTemplateEntityList = await messageGroupTemplateRepo
                .GetAllAsync(x => x.OrderByDescending(y => y.Id), 0, true, cancellationToken, (x => x.Template), (x => x.MessageGroup));
            if (messageGroupTemplateEntityList == null)
                return ApplicationResult<List<MessageGroupVM>>.NotFound();

            var messageGroupTemplateDtoList = _mapper.Map<IList<MessageGroupTemplate>, IList<MessageGroupTemplateDto>>(messageGroupTemplateEntityList).ToList();

            var messageGroupDtoList = messageGroupTemplateDtoList.GroupBy(x => x.MessageGroupId)
                .Select(x => x.ToList()).ToList();

            var templateTypeList = await templateTypeRepo.GetAllAsync(cancellationToken: cancellationToken);
            var mailType = templateTypeList.FirstOrDefault(x => x.SystemName == TemplateTypeSystemName.Mail);
            var smsType = templateTypeList.FirstOrDefault(x => x.SystemName == TemplateTypeSystemName.Sms);
            var attachmentType = templateTypeList.FirstOrDefault(x => x.SystemName == TemplateTypeSystemName.Attachment);

            List<MessageGroupVM> vmList = new List<MessageGroupVM>();

            foreach (var messageGroupDto in messageGroupDtoList)
            {

                var messageGroup = messageGroupDto.First();
                var mailTemplate = messageGroupDto.FirstOrDefault(x => x.TemplateTypeId == mailType.Id);
                var smsTemplate = messageGroupDto.FirstOrDefault(x => x.TemplateTypeId == smsType.Id);
                var attachTemplate = messageGroupDto.FirstOrDefault(x => x.TemplateTypeId == attachmentType.Id);

                var vm = new MessageGroupVM()
                {
                    Id = messageGroup.MessageGroupId,
                    Name = messageGroup.MessageGroupName,
                    IsDefault = messageGroup.MessageGroupIsDefault,
                    MailTemplateId = mailTemplate?.TemplateId ?? 0,
                    MailTemplateName = mailTemplate?.TemplateName ?? "",
                    SmsTemplateId = smsTemplate?.TemplateId ?? 0,
                    SmsTemplateName = smsTemplate?.TemplateName ?? "",
                    AttachmentTemplateId = attachTemplate?.TemplateId ?? 0,
                    AttachmentTemplateName = attachTemplate?.TemplateName ?? ""
                };
                vmList.Add(vm);
            }

            return ApplicationResult<List<MessageGroupVM>>.Success(vmList);
        }
    }
}
