namespace MailSender.Application.Models.Common
{
    public class Constants
    {
        public sealed class Status
        {
            public const string OK = "OK";
            public const string ERROR = "ERROR";
            public const string NotAuthenticated = "NotAuthenticated";

        }

        public sealed class SmsIntegrationName
        {
            public const string NETGSM = "NetGsmApi";
        }

        public enum OrderType
        {
            ASC = 1,
            DESC = 2
        }
    }
}
