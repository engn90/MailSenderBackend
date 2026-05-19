using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.MessageBroker.Dto;
using MailSender.Domain.Entities.MailSender;

namespace MailSender.Application.MessageBroker
{
    public class InboxProcessor
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppLogger<InboxProcessor> _logger;

        public InboxProcessor(IUnitOfWork unitOfWork, IAppLogger<InboxProcessor> logger) => (_unitOfWork, _logger) = (unitOfWork, logger);

        public async Task<bool> ExistMessageAsync(Guid guidId, CancellationToken cancellationToken = default)
        {
            var inboxRepo = _unitOfWork.GetRepositoryAsync<InboxMessage>();
            var data = await inboxRepo.SingleAsync(x => x.Guid == guidId, cancellationToken: cancellationToken);
            return data != null;
        }

        public async Task SaveInboxMessageAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : IMessage
        {
            try
            {
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                var inboxDto = InboxDto.Create(message);

                // Auto Mapper Kullanılacak
                var entity = new InboxMessage()
                {
                    Guid = inboxDto.Guid,
                    Data = inboxDto.Data,
                    DataType = inboxDto.DataType,
                    MessageType = inboxDto.MessageType,
                    CreationDate = inboxDto.CreationDate
                };

                var inboxRepo = _unitOfWork.GetRepositoryAsync<InboxMessage>();
                await inboxRepo.AddAsync(entity, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation($"InboxMessage has been handled successfully. Id: {entity.Id}, Event: {entity.DataType}");
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                _logger.LogError(ex, "Error occured in SaveInboxMessageAsync");
            }

        }
    }
}
