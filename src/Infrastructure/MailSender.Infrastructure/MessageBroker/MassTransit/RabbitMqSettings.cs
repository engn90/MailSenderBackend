namespace MailSender.Infrastructure.MessageBroker.MassTransit
{
    public  class RabbitMqSettings
    {
        public int EventBusRetryCount { get; set; }

        public string EventBusConnection { get; set; }

        public string SubscriptionClientName { get; set; }

        public string EventBusUserName { get; set; }

        public string EventBusPassword { get; set; }
    }
}
