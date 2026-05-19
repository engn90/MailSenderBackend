using MailSender.Application.Interfaces.SMS;
using Microsoft.Extensions.Options;
using MailSender.Application.Models.Sms;
using static MailSender.Application.Models.Common.Constants;
using MailSender.Application.Extensions;

namespace MailSender.Infrastructure.Sms.NetGsm
{
    public class NetGsmSmsService : ISmsService
    {
        private readonly NetGsmSettings _settings;
        private readonly IHttpClientFactory _httpClientFactory;
        public NetGsmSmsService(IOptions<NetGsmSettings> settings, IHttpClientFactory httpClientFactory)
        {
            _settings = settings.Value;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<SendSmsResponse> SendSMSAsync(SendSmsRequest request, CancellationToken cancellation = default)
        {
            try
            {
                string errMsg = String.Empty;
                if (!ValidSmsRequest(request, out errMsg))
                    return SendSmsResponse.Fail(errMsg);

                string apiResponse = String.Empty;
                using (var client = _httpClientFactory.CreateClient(SmsIntegrationName.NETGSM))
                {

                    var formData = GetFromData(request);
                    var response = await client.PostAsync(_settings.RequestUrl, new FormUrlEncodedContent(formData), cancellation);

                    if (!response.IsSuccessStatusCode)
                        errMsg = $"Error has occured sending sms message.Response status code : {response.StatusCode}";

                    apiResponse = await response.Content.ReadAsStringAsync();
                }

                if (!string.IsNullOrEmpty(apiResponse))
                    errMsg = GetErrorMsgFromResponse(apiResponse);

                if (!string.IsNullOrEmpty(errMsg))
                    return SendSmsResponse.Fail(errMsg);

                return SendSmsResponse.Success();
            }
            catch (Exception ex)
            {
                return SendSmsResponse.Fail(ex.Message);
            }
        }
        private bool ValidSmsRequest(SendSmsRequest request, out string errMsg)
        {
            errMsg = String.Empty;
            if (string.IsNullOrWhiteSpace(request.SmsHeader))
            {
                errMsg = "Sms header could not be empty";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.SmsBody))
            {
                errMsg = "Sms header could not be empty";
                return false;
            }
            else if (request.SmsBody.Length > 916)
            {
                errMsg = "The number of characters cannot be more than 916 for sms body";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.ToGsmNo))
            {
                errMsg = "Sms header could not be empty";
                return false;
            }

            if (!request.ToGsmNo.IsValidGsmForTr())
            {
                errMsg = "Please check your phone numner";
                return false;
            }

            return true;
        }
        private List<KeyValuePair<string, string>> GetFromData(SendSmsRequest request)
        {
            List<KeyValuePair<string, string>> formData = new List<KeyValuePair<string, string>>();

            formData.Add(new KeyValuePair<string, string>("usercode", _settings.UserName));
            formData.Add(new KeyValuePair<string, string>("password", _settings.Password));
            formData.Add(new KeyValuePair<string, string>("gsmno", request.ToGsmNo));
            formData.Add(new KeyValuePair<string, string>("message", request.SmsBody));
            formData.Add(new KeyValuePair<string, string>("msgheader", request.SmsHeader));
            formData.Add(new KeyValuePair<string, string>("dil", _settings.Language));
            formData.Add(new KeyValuePair<string, string>("appkey", _settings.AppKey));

            return formData;
        }

        private string GetErrorMsgFromResponse(string code)
        {
            string errMsg = String.Empty;

            switch (code)
            {
                case "20":
                    errMsg = "Incorrect sms body.";
                    break;
                case "30":
                    errMsg = "Incorrect user name.Dont have permission to access api";
                    break;
                case "40":
                    errMsg = "Could not be found username in api service";
                    break;
                case "50":
                    errMsg = "Dont have permission for İYS";
                    break;
                case "51":
                    errMsg = "Could not be found İYS definition";
                    break;
                case "70":
                    errMsg = "Bad request parameters.";
                    break;
                case "85":
                    errMsg = "Sms sending limit exceeded";
                    break;
            }

            return errMsg;
        }
    }
}
