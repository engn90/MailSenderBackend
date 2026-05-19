using MailSender.Application.Handlers.Commands.Attribute.RequestModels;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MediatR;
using static MailSender.Domain.Constants;

namespace MailSender.Application.Handlers.Commands.Attribute
{
    public class DeleteAttributeCommandHandler : IRequestHandler<DeleteAttributeCommandRequest, ApplicationResult<Empty>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteAttributeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApplicationResult<Empty>> Handle(DeleteAttributeCommandRequest request, CancellationToken cancellationToken)
        {
            var attrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();
            var entity = await attrRepo.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
                return ApplicationResult<Empty>.Fail($"This entity already removed before.Attribute Id :{request.Id}");

            if (entity.Name == DefaultAttributeName.UserName)
                return ApplicationResult<Empty>.Fail($"This entity can not be deleted.");

            var tempAttrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.TemplateAttribute>();
            var tempAttr = await tempAttrRepo.SingleAsync(x => x.AttributeId == request.Id, cancellationToken: cancellationToken);
            if (tempAttr != null)
                return ApplicationResult<Empty>.Fail($"You cant delete this entity.Because of defined with template.");

            await attrRepo.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<Empty>.Success();
        }
    }
}
