using MailSender.Application.Contracts.Interfaces;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.MessageBroker;
using MassTransit;

namespace MailSender.Infrastructure.MessageBroker.MassTransit.Filters
{
    public class InboxFilter<T> : IFilter<ConsumeContext<T>> where T : class
    {
        private readonly InboxProcessor _inboxProcessor;
        private readonly IAppLogger<InboxFilter<T>> _logger;
        public InboxFilter(InboxProcessor inboxProcessor, IAppLogger<InboxFilter<T>> logger) => (_inboxProcessor, _logger) = (inboxProcessor, logger);

        public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
        {
            if (context == null || context.Message == null || !(context.Message is IMessage))
                return;

            if (context.Message is IMessage recievedMsg)
            {

                _logger.LogInformation($"Inbox message has arrived. GuId: {recievedMsg.GuidId}");

                bool hasAnyMessage = await _inboxProcessor.ExistMessageAsync(recievedMsg.GuidId);
                if (hasAnyMessage)
                {
                    _logger.LogInformation($"Inbox message was skipped since it has already been handled. GuId: {recievedMsg.GuidId}");
                    return;
                }

                await next.Send(context);

                await _inboxProcessor.SaveInboxMessageAsync(recievedMsg);
                _logger.LogInformation($"Inbox message has been handled successfully. GuId: {recievedMsg.GuidId}");

            }
        }

        public void Probe(ProbeContext context)
        {

        }
    }
}
