using MailSender.Application.Models.Mail;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using System.Text;

namespace MailSender.Infrastructure.Mail
{
    public class MailKitService : Application.Interfaces.Mail.IMailService
    {
        private readonly MailSettings _mailSettings;
        public MailKitService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }
        public async Task<MailSendingResponse> SendAsync(MailSendingRequest request, CancellationToken cancellationToken = default)
        {
            string ErrMsg = String.Empty;
            if (string.IsNullOrEmpty(request.From))
                request.From = _mailSettings.From;

            if (string.IsNullOrEmpty(request.DisplayName))
                request.DisplayName = _mailSettings.DisplayName;

            if (string.IsNullOrEmpty(request.Subject))
                request.Subject = _mailSettings.Subject;

            if (!ValidateMailSendingRequest(request, out ErrMsg))
            {
                return MailSendingResponse.Fail(ErrMsg);
            }

            var mail = GetMailData(request);
            try
            {
                await SendMailAsync(mail, cancellationToken);
                return MailSendingResponse.Success();
            }
            catch (Exception ex)
            {
                return MailSendingResponse.Fail(ex.Message);
            }
            finally
            {
                mail?.Dispose();
            }
        }

        private async Task SendMailAsync(MimeMessage mail, CancellationToken cancellationToken)
        {
            using (var smtp = new SmtpClient())
            {
                await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, _mailSettings.UseSSL, cancellationToken);
                await smtp.AuthenticateAsync(_mailSettings.UserName, _mailSettings.Password, cancellationToken);
                await smtp.SendAsync(mail, cancellationToken);
                await smtp.DisconnectAsync(true, cancellationToken);
            }
        }
        private MimeMessage GetMailData(MailSendingRequest request)
        {
            MimeMessage mimeMessage = new MimeMessage();
            mimeMessage.Subject = request.Subject;
            mimeMessage.From.Add(new MailboxAddress(request.DisplayName, request.From));
            mimeMessage.Sender = new MailboxAddress(_mailSettings.DisplayName, request.From);

            foreach (string toMailAddress in request.ToList)
                mimeMessage.To.Add(MailboxAddress.Parse(toMailAddress));

            if (request.CcList != null && request.CcList.Count > 0)
            {
                foreach (string ccMailAddress in request.CcList)
                    mimeMessage.Cc.Add(MailboxAddress.Parse(ccMailAddress.Trim()));
            }

            if (request.BccList != null && request.BccList.Count > 0)
            {
                foreach (string bccMailAddress in request.BccList)
                    mimeMessage.Bcc.Add(MailboxAddress.Parse(bccMailAddress.Trim()));
            }

            mimeMessage.Body = GetMailBody(request);

            return mimeMessage;
        }
        private MimeEntity GetMailBody(MailSendingRequest request)
        {
            var body = new BodyBuilder();
            if (!string.IsNullOrEmpty(request.Body))
            {

                body.HtmlBody = request.Body;
                SetAttachments(request.AttachmentPath!, ref body);
                return body.ToMessageBody();
            }
            using (FileStream fileStream = new FileStream(request.TemplatePath!, FileMode.Open, FileAccess.Read))
            using (StreamReader streamReader = new StreamReader(fileStream, Encoding.Default))
            {
                body.HtmlBody = streamReader.ReadToEnd();
            }
            return body.ToMessageBody();
        }
        private void SetAttachments(List<string> attachFilePaths, ref BodyBuilder body)
        {
            if (attachFilePaths == null || attachFilePaths.Count == 0)
                return;

            foreach (var path in attachFilePaths)
            {
                body.Attachments.Add(path);
            }
        }
        private bool ValidateMailSendingRequest(MailSendingRequest request, out string ErrMsg)
        {
            ErrMsg = String.Empty;

            if (request == null)
            {
                ErrMsg = "Mail sending request could not be null";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.Subject))
            {
                ErrMsg = "Subject could not be empty";
                return false;
            }

            if (string.IsNullOrEmpty(request.Body) && string.IsNullOrEmpty(request.TemplatePath))
            {
                ErrMsg = "Mail body could not be empty";
                return false;
            }

            if (!string.IsNullOrEmpty(request.TemplatePath) && !System.IO.File.Exists(request.TemplatePath))
            {
                ErrMsg = $"Could not be found mail template file.(File path : {request.TemplatePath})";
                return false;
            }

            bool hasError = false;
            if (request.AttachmentPath != null && request.AttachmentPath.Count > 0)
            {
                foreach (var attach in request.AttachmentPath)
                {
                    if (!System.IO.File.Exists(attach))
                    {
                        ErrMsg = $"Could not be found mail attachment file.(File path : {attach})";
                        hasError = true;
                        break;
                    }
                }
            }

            if (hasError)
                return false;

            if (!CheckMail(request.From, out ErrMsg))
            {
                ErrMsg = $"Error occured for {nameof(request.From)}. Detail :{ErrMsg}";
                return false;
            }

            if (!CheckMailList(request.ToList, "To", out ErrMsg))
            {
                return false;
            }

            if (request.CcList != null && request.CcList.Count > 0)
            {
                if (!CheckMailList(request.CcList, "Cc", out ErrMsg))
                {
                    return false;
                }
            }

            if (request.BccList != null && request.BccList.Count > 0)
            {
                if (!CheckMailList(request.BccList, "Bcc", out ErrMsg))
                {
                    return false;
                }
            }

            return true;
        }

        private bool CheckMailList(List<string> mailList, string listName, out string ErrMsg)
        {
            ErrMsg = String.Empty;
            try
            {
                if (mailList == null || mailList.Count == 0)
                {
                    ErrMsg = $"{listName} could not be nul";
                    return false;
                }

                foreach (var mail in mailList)
                {
                    if (!CheckMail(mail, out ErrMsg))
                    {
                        ErrMsg = $"Error occured for {listName} list. Detail :{ErrMsg}";
                        return false;
                    }
                }

                return true;
            }
            catch (FormatException ex)
            {
                ErrMsg = ex.Message;
                return false;
            }
        }

        private bool CheckMail(string mail, out string ErrMsg)
        {
            ErrMsg = String.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(mail))
                {
                    ErrMsg = "Mail could not be empty";
                    return false;
                }

                System.Net.Mail.MailAddress m = new System.Net.Mail.MailAddress(mail);
                return true;
            }
            catch (FormatException ex)
            {
                ErrMsg = ex.Message;
                return false;
            }
        }
    }
}
