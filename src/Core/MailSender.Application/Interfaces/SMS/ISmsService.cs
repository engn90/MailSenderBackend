using MailSender.Application.Models.Sms;

namespace MailSender.Application.Interfaces.SMS
{
    public interface ISmsService
    {
        Task<SendSmsResponse> SendSMSAsync(SendSmsRequest request, CancellationToken cancellation = default);
    }
}
