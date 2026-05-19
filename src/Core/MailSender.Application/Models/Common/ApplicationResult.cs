using MailSender.Application.Interfaces.Models;
using System.Text.Json.Serialization;

namespace MailSender.Application.Models.Common
{
    public class ApplicationResult<T> : IApplicationResult
    {
        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("succeeded")]
        public bool Succeeded { get; set; }

        [JsonPropertyName("statusText")]
        public string StatusText { get; set; }

        [JsonPropertyName("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonPropertyName("userMessage")]
        public string UserMessage { get; set; }

        [JsonPropertyName("stackTrace")]
        public string StackTrace { get; set; }    

        public ApplicationResult() 
        {
            Succeeded = true;
            StatusText = Constants.Status.OK;
            UserMessage = "Completed successfully";
        }
        public ApplicationResult(T data)
        {
            Succeeded = true;
            StatusText = Constants.Status.OK;
            UserMessage = "Completed successfully";
            Data = data;
        }
        public ApplicationResult(T data, string userMsg)
        {
            Succeeded = true;
            StatusText = Constants.Status.OK;
            UserMessage = userMsg;
            Data = data;
        }
        public ApplicationResult(string errMsg,string userMsg, string stackTrace = null)
        {
            Succeeded = false;
            StatusText = Constants.Status.ERROR;
            ErrorMessage = errMsg;
            UserMessage = userMsg;
            StackTrace = stackTrace;
        }
        public static ApplicationResult<T> Success()
        {
            var result = new ApplicationResult<T> { 
                Succeeded = true,
                UserMessage = "Completed successfully",
                StatusText = Constants.Status.OK
            };
            return result;
        }
        public static ApplicationResult<T> Success(string userMsg)
        {
            var result = new ApplicationResult<T> { 
                Succeeded = true, 
                UserMessage = userMsg,
                StatusText = Constants.Status.OK
            };
            return result;
        }
        public static ApplicationResult<T> Success(T data)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = true,
                Data = data,
                UserMessage = "Completed successfully",
                StatusText = Constants.Status.OK
            };
            return result;
        }
        public static ApplicationResult<T> Success(T data, string userMsg)
        {
            var result = new ApplicationResult<T> { 
                Succeeded = true, 
                Data = data, 
                UserMessage = userMsg,
                StatusText = Constants.Status.OK
            };
            return result;
        }

        public static ApplicationResult<T> NotFound()
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                UserMessage = $"Could not be found any data",
                StatusText = Constants.Status.ERROR
            };
            return result;
        }
        public static ApplicationResult<T> NotAuth(string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                UserMessage = userMsg,
                ErrorMessage = "Authentication fail",
                StatusText = Constants.Status.NotAuthenticated
            };
            return result;
        }
        public static ApplicationResult<T> NotAuth(string errMsg, string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                UserMessage = userMsg,
                ErrorMessage = errMsg,
                StatusText = Constants.Status.NotAuthenticated
            };
            return result;
        }
        public static ApplicationResult<T> Fail()
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                UserMessage = "Error occurred !",
                StatusText = Constants.Status.ERROR
            };
            return result;
        }
        public static ApplicationResult<T> Fail(string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                UserMessage = userMsg,
                ErrorMessage = "",
                StatusText = Constants.Status.ERROR
            };
            return result;
        }
        public static ApplicationResult<T> Fail(string errMsg, string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                ErrorMessage = errMsg,
                UserMessage = userMsg,
                StatusText = Constants.Status.ERROR
            };
            return result;
        }

        public static ApplicationResult<T> Fail(T data)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                Data = data,
                UserMessage = "Error occurred !",
                StatusText = Constants.Status.ERROR
            };
            return result;
        }
        public static ApplicationResult<T> Fail(T data, string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                Data = data,
                UserMessage = userMsg,
                ErrorMessage = "",
                StatusText = Constants.Status.OK
            };
            return result;
        }

        public static ApplicationResult<T> Fail(T data, string errMsg, string userMsg)
        {
            var result = new ApplicationResult<T>
            {
                Succeeded = false,
                Data = data,
                UserMessage = userMsg,
                ErrorMessage = errMsg,
                StatusText = Constants.Status.OK
            };
            return result;
        }
    }
    public class Empty
    {
    }
}
