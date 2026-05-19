namespace MailSender.Application.Models.Mail
{
    public class MailSendingResponse
    {
        public bool IsSucceed { get; set; }
        public string ErrorMessage { get; set; }

        public static MailSendingResponse Success()
        {
            var result = new MailSendingResponse()
            {
                IsSucceed = true
            };
            return result;
        }
        public static MailSendingResponse Fail(string errMsg)
        {
            var result = new MailSendingResponse()
            {
                IsSucceed = false,
                ErrorMessage = errMsg
            };
            return result;
        }
    }
}
