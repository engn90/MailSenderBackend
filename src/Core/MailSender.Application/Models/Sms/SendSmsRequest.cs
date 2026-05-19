namespace MailSender.Application.Models.Sms
{
    public class SendSmsRequest
    {
        public string SmsHeader { get; set; }
        public string SmsBody { get; set; }
        public string ToGsmNo { get; set; }

        public SendSmsRequest()
        {

        }
        public SendSmsRequest(string smsHeader, string smsBody, string toGsmNo)
        {
            SmsHeader = smsHeader;
            SmsBody = smsBody;
            ToGsmNo = toGsmNo;
        }
    }
}
