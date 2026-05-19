using MailSender.Application.Models.Mail;

namespace MailSender.Application.Interfaces.Mail
{
    public interface IMailService
    {
        Task<MailSendingResponse> SendAsync(MailSendingRequest request, CancellationToken cancellationToken = default);
    }
}
