using MailSender.Application.Handlers.Commands.Attribute.RequestModels;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.Attribute
{
    public class UpdateAttributeCommandHandler : IRequestHandler<UpdateAttributeCommandRequest, ApplicationResult<Empty>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateAttributeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApplicationResult<Empty>> Handle(UpdateAttributeCommandRequest request, CancellationToken cancellationToken)
        {
            var attrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();

            var entity = await attrRepo.SingleAsync(x => x.Id == request.Id, disableTracking: false, cancellationToken: cancellationToken);
            if (entity == null)
                return ApplicationResult<Empty>.Fail($"Could not be found entity.Attribute Id :{request.Id}");

            entity.Name = request.Name;
            entity.IsRequired = request.IsRequired;
            await attrRepo.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ApplicationResult<Empty>.Success();
        }
    }
}
