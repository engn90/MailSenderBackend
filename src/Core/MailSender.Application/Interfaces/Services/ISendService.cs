using MailSender.Application.Models.Common;

namespace MailSender.Application.Interfaces.Services
{
    public interface ISendService
    {
        Task<ApplicationResult<Empty>> SendMessageSendStartedEvent(int messageSendId, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UploadMessageSendDataToNoSql(int messageSendId, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UpdateMessageSendStatus(int messageSendId, string statusName, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UpdateMessageSendDetailStatus(int messageSendId, int messageSendDetailId, string statusName, CancellationToken cancellationToken);
        Task ReSendPendingMessageSend(int messageSendId, CancellationToken cancellation);
        Task<ApplicationResult<Empty>> ReSendPendingMessageSendDetail(int messageSendId, int messageSendDetailId, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> ValidateUpdateMessageSend(int messageSendId, string updateStatusName, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> ValidateUpdateMessageSendDetail(int messageSendId, int messageSendDetailId, string updateStatusName, CancellationToken cancellationToken);
    }
}
