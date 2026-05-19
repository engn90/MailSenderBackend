using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Extensions;
using MailSender.Application.Interfaces.DataAccess;
using static MailSender.Domain.Constants;
using MailSender.Application.Exceptions;
using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.MessageBroker.Dto;
using MailSender.Application.Interfaces.Logging;
using MailSender.Domain.Entities.MailSender;

namespace MailSender.Application.MessageBroker
{
    public class OutboxProcessor
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventBus _eventBus;
        private readonly IAppLogger<OutboxProcessor> _logger;

        public OutboxProcessor(IUnitOfWork unitOfWork, IEventBus eventBus, IAppLogger<OutboxProcessor> logger) => (_unitOfWork, _eventBus, _logger) = (unitOfWork, eventBus, logger);
        public async Task SaveOutboxMessageAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default) where TMessage : IMessage
        {
            try
            {
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                var outboxMsgDto = OutboxDto.Create(message);

                // Auto Mapper Kullanılacak
                var entity = new OutboxMessage()
                {
                    Data = outboxMsgDto.Data,
                    DataType = outboxMsgDto.DataType,
                    Guid = outboxMsgDto.Guid,
                    MessageState = outboxMsgDto.MessageState,
                    MessageType = outboxMsgDto.MessageType,
                    OccurredOn = outboxMsgDto.OccurredOn
                };
                var outboxRepo = _unitOfWork.GetRepositoryAsync<OutboxMessage>();
                await outboxRepo.AddAsync(entity, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation($"OutboxMessage has been handled successfully. Id: {entity.Id}, Event: {entity.DataType}");
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                _logger.LogError(ex, "Error occured in SaveOutboxMessageAsync");
            }

        }
        public async Task PendingMessagesAsync(CancellationToken cancellationToken = default)
        {
            var outboxRepo = _unitOfWork.GetRepositoryAsync<OutboxMessage>();

            var pendingMessages = await outboxRepo.GetListAsync(
                x => x.MessageState == OutboxMessageState.NotPublished,
                x => x.OrderBy(y => y.OccurredOn),
                take: 50, cancellationToken: cancellationToken);
            if(pendingMessages.Count> 0)
            {
                foreach (var item in pendingMessages)
                {
                    await ProcessOutboxMessageAsync(item, cancellationToken);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task ProcessOutboxMessageAsync(OutboxMessage message, CancellationToken cancellationToken = default)
        {
            try
            {
                if (message == null)
                    throw new ArgumentNullException(nameof(message));

                if (string.IsNullOrEmpty(message.Data))
                    throw new ArgumentNullException(nameof(message.Data));

                if (string.IsNullOrEmpty(message.DataType))
                    throw new ArgumentNullException(nameof(message.DataType));

                var type = Type.GetType(message.DataType);
                if (type == null)
                    throw new AppCustomException($"Can not convert outbox message type.(Data Type : {message.DataType})");

                var data = message.Data.FromJson(type);

                if (data == null)
                    throw new ArgumentNullException(nameof(data));           

                switch (message.MessageType)
                {
                    case MessageType.Event:
                        await _eventBus.PublishAsync<IEvent>((IEvent)data, cancellationToken);
                        break;
                    case MessageType.Command:
                        await _eventBus.SendAsync<ICommand>((ICommand)data, cancellationToken);
                        break;
                    default:
                        throw new ArgumentException(nameof(message.MessageType));
                }

                message.MarkMessageAsPublished();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured when publishing message. Id: {Id}, Event: {Event}", message.Id, message.DataType);
                message.MarkMessageAsFailed();
            }
            finally
            {
                await _unitOfWork.GetRepositoryAsync<OutboxMessage>().UpdateAsync(message, cancellationToken);
            }
        }
    }
}
