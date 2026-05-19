using MailSender.Application.Models.Common;

namespace MailSender.Application.Interfaces.Services
{
    public interface IContentService
    {
        Task<ApplicationResult<Empty>> GenerateContents(int messageSendId, CancellationToken cancellationToken);
    }
}
