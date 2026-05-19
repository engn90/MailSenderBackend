namespace MailSender.Application.Models.Sms
{
    public class SendSmsResponse
    {
        public bool IsSucceed { get; set; }
        public string ErrorMessage { get; set; }

        public static SendSmsResponse Success()
        {
            var result = new SendSmsResponse()
            {
                IsSucceed = true
            };
            return result;
        }
        public static SendSmsResponse Fail(string errMsg)
        {
            var result = new SendSmsResponse()
            {
                IsSucceed = false,
                ErrorMessage = errMsg
            };
            return result;
        }
    }
}
