namespace MailSender.Application.Contracts.Interfaces
{
    public  interface IMessage
    {
        Guid GuidId { get; init; }

        DateTime OccurredOn { get; init; }
    }
}
