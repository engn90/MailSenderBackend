using MailSender.Application.Models.Common;

namespace MailSender.Application.Exceptions
{
    public static class ExceptionHandler
    {
        public static ApplicationResult<T> GetResult<T>(Exception ex, string userMsg = null)
        {
            if (ex is AppCustomException)
            {
                return ApplicationResult<T>.Fail(ex.Message);
            }

            var resultMsg = GetErrorMessage(ex);

            return new ApplicationResult<T>()
            {
                Succeeded = false,
                UserMessage = userMsg ?? "Error occurred ",
                StatusText = Constants.Status.ERROR,
                ErrorMessage = resultMsg.Item1,
                StackTrace = resultMsg.Item2
            };
        }

        public static Tuple<string, string> GetErrorMessage(Exception exp)
        {

            var message = exp.Message;
            var stackTrace = exp.StackTrace;
            if (exp.InnerException != null)
            {
                var result = GetErrorMessage(exp.InnerException);
                message += result.Item1;
                stackTrace += result.Item2;
            }
            return Tuple.Create(message, stackTrace);
        }
    }
}
