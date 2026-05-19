using MailSender.Application.Handlers.Commands.MessageGroup.RequestModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.MessageGroup
{
    public class DeleteMessageGroupCommandHandler : IRequestHandler<DeleteMessageGroupCommandRequest, ApplicationResult<Empty>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteMessageGroupCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApplicationResult<Empty>> Handle(DeleteMessageGroupCommandRequest request, CancellationToken cancellationToken)
        {
            var messageGroupRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.MessageGroup>();
            var entity = await messageGroupRepo.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
                return ApplicationResult<Empty>.Fail($"This entity already removed before.MessageGroup Id :{request.Id}");

            await messageGroupRepo.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<Empty>.Success();
        }
    }
}
