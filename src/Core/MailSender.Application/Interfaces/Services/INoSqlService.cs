using MailSender.Application.Models.Common;
using MailSender.Application.Models.NoSql.Collections;

namespace MailSender.Application.Interfaces.Services
{
    public interface INoSqlService
    {
        Task<ApplicationResult<Empty>> AddMessageSendCollectionAsync(MessageSendCollection collection, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> AddMessageSendDetailListAsync(List<MessageSendDetailCollection> collectionList, CancellationToken cancellationToken);
        Task<bool> CheckMessageSend(int messageSendId, string statusSystemName, CancellationToken cancellation);
        Task<ApplicationResult<MessageSendCollection>> GetMessageSendCollectionAsync(int messageSendId, CancellationToken cancellationToken);
        Task UpdateMessageSendCollectionStaus(int messageSendId, string statusName, CancellationToken cancellationToken, DateTime? date = null);
        Task UpdateMessageSendDetailCollectionStatus(int messageSendId, int messageSendDetailId, string statusName, CancellationToken cancellationToken);
        Task<ApplicationResult<List<MessageSendDetailCollection>>> GetAllMessageSendDetailCollectionAsync(int messageSendId, CancellationToken cancellationToken);
        Task<ApplicationResult<List<MessageSendDetailCollection>>> GetMessageSendDetailCollectionByStatus(int messageSendId, string statusName, CancellationToken cancellationToken);
        Task<ApplicationResult<MessageSendDetailCollection>> GetMessageSendDetailCollection(int messageSendId, int messageSendDetailId, CancellationToken cancellationToken);
        Task<ApplicationResult<MessageSendDetailCollection>> FindAndModifyStatusMessageSendDetailCollection(int messageSendId, string findStatus, string updateStatus, CancellationToken cancellationToken);
        Task<ApplicationResult<MessageSendDetailCollection>> FindAndModifyStatusMessageSendDetailCollection(int messageSendId, int messageSendDetailContentId, string findStatus, string updateStatus, CancellationToken cancellationToken);
        Task SetPdfCodeToMessageSendDetailCollection(int messageSendId, int messageSendDetailId, string code, CancellationToken cancellationToken);
        Task SetContentIdToMessageSendDetailCollection(int messageSendId, int index, int contentId, CancellationToken cancellationToken);
        Task SetErrMsgToMessageSendDetailCollection(int messageSendId, int messageSendDetailId, string errMsg, CancellationToken cancellationToken);
        Task<long> GetMessageSendDetailCollectionCount(int messageSendId, CancellationToken cancellationToken);
        Task SetStatusToMessageSendDetailCollection(int messageSendId, int index, string statusName, CancellationToken cancellationToken);
        Task<bool> IsCompletedMessageSendCollectionAsync(int messageSendId, CancellationToken cancellationToken);
    }
}
