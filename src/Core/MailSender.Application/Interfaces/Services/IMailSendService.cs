using MailSender.Application.Models.Common;

namespace MailSender.Application.Interfaces.Services
{
    public interface IMailSendService
    {
        Task<ApplicationResult<Empty>> SendEmailAsync(int messageSendDetailContentId, CancellationToken cancellationToken);
    }
}
