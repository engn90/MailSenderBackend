using MailSender.Application.Handlers.Commands.Template.RequestModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.MailSender;
using MediatR;

namespace MailSender.Application.Handlers.Commands.Template
{
    public class DeleteTemplateCommandHandler : IRequestHandler<DeleteTemplateCommandRequest, ApplicationResult<Empty>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTemplateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApplicationResult<Empty>> Handle(DeleteTemplateCommandRequest request, CancellationToken cancellationToken)
        {
            var templateRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Template>();

            var entity = await templateRepo.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
                return ApplicationResult<Empty>.Fail($"This entity already removed before.Template Id :{request.Id}");

            var messageGroupTempRepo = _unitOfWork.GetRepositoryAsync<MessageGroupTemplate>();
            var messageGroupTemp = await messageGroupTempRepo.SingleAsync(x => x.TemplateId == entity.Id, cancellationToken: cancellationToken);
            if (messageGroupTemp != null)
                return ApplicationResult<Empty>.Fail($"You cant delete this entity.Because of defined with message group.Message Group Id :{messageGroupTemp.MessageGroupId}");


            await templateRepo.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<Empty>.Success();
        }
    }
}
