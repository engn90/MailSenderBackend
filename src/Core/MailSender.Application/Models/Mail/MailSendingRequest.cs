namespace MailSender.Application.Models.Mail
{
    public class MailSendingRequest
    {
        public string Subject { get; set; }
        public List<string> ToList { get; set; }
        public List<string> BccList { get; set; }
        public List<string> CcList { get; set; }
        public string From { get; set; }
        public string DisplayName { get; set; }
        public string? Body { get; set; }
        public string? TemplatePath { get; set; }
        public List<string>? AttachmentPath { get; set; }
        public MailSendingRequest()
        {

        }
        public MailSendingRequest(string subject, string from, string to)
        {
            Subject = subject;
            From = from;
            ToList = new List<string>() { to };
        }
        public MailSendingRequest(string subject, string from, List<string> to)
        {
            Subject = subject;
            From = from;
            ToList = to;
        }

    }
}
