using MailSender.Application.Handlers.Commands.MessageGroup.RequestModel;
using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.MailSender;

namespace MailSender.Application.Interfaces.Services
{
    public interface IMessageService
    {
        Task<ApplicationResult<Empty>> AddMessageGroupAsync(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UpdateMessageGroupAsync(SaveMessageGroupCommandRequest request, CancellationToken cancellationToken);
        Task<ApplicationResult<int>> AddMessageSendAsync(AddMessageSendCommandRequest request, CancellationToken cancellationToken);
        Task<List<Domain.Entities.MailSender.Attribute>> GetMessageGroupAttributes(int messageGroupId, CancellationToken cancellationToken);
        Task<ApplicationResult<MessageSend>> AddMappedColumns(AddMappedColumnsCommandRequest request, CancellationToken cancellationToken);
        Task<ApplicationResult<AddMappedColumnsVM>> GetMappedColumnVM(AddMappedColumnsCommandRequest request, MessageSend messageSend, CancellationToken cancellationToken);
        Task<int> GetMessageSendStatusId(string statusSystemName, CancellationToken cancellationToken);
        Task<List<ColumnMapping>> GetMappedColumns(int messageSendId, CancellationToken cancellationToken);
        Task CheckMessageSendIsCompleted(int messageSendId, CancellationToken cancellationToken);
        Task<ApplicationResult<Empty>> UpdateMessageSendStatus(int messageSendId, string systemName, CancellationToken cancellationToken, DateTime? date = null, string? errMsg = null);
        Task<ApplicationResult<Empty>> UpdateMessageSendDetailStatusAsync(int messageSendDetailId, string systemName, CancellationToken cancellationToken, string? errMsg = null);
        Task<int> GetMessageSendDetailStatusId(string systemName);
        Task<ApplicationResult<MessageSend>> GetMessageSend(int messageSendId, CancellationToken cancellationToken);
        Task<ApplicationResult<List<MessageSend>>> GetMessageSendListAsync(CancellationToken cancellationToken);
    }
}
