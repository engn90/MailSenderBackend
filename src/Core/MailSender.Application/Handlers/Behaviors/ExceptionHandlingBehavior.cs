using MailSender.Application.Exceptions;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.Models;
using MediatR;
using MediatR.Pipeline;

namespace MailSender.Application.Handlers.Behaviors
{
    public class ExceptionHandlingBehavior<TRequest, TResponse, TException> : IRequestExceptionHandler<TRequest, TResponse, TException>
        where TRequest : notnull, IRequest<TResponse>
        where TException : Exception
        where TResponse : IApplicationResult
    {
        private readonly IAppLogger<ExceptionHandlingBehavior<TRequest, TResponse, TException>> _logger;

        public ExceptionHandlingBehavior(IAppLogger<ExceptionHandlingBehavior<TRequest, TResponse, TException>> logger) => (_logger) = logger;

        public Task Handle(TRequest request, TException exception, RequestExceptionHandlerState<TResponse> state, CancellationToken cancellationToken)
        {
            string userMsg = "Unhandled exception has occurred.";
            switch (exception)
            {
                case ValidationException validationException:
                    userMsg = GetValidationMsg(validationException.Failures);
                    break;
            }

            _logger.LogError(exception, $"ExceptionHandlingBehavior. Request : {request.GetType().FullName}");
            var errMsg = ExceptionHandler.GetErrorMessage(exception);
            object responseObj = Activator.CreateInstance(typeof(TResponse), errMsg.Item1, userMsg, errMsg.Item2);
            state.SetHandled((TResponse)responseObj);
            return Task.FromResult(responseObj);
        }

        private string GetValidationMsg(IDictionary<string, string[]> fails)
        {
            string errMsg = "Validation errors has occured.";
            foreach (var item in fails)
            {
                errMsg += $"{item.Key} : {string.Join(string.Empty, item.Value)}";
            }

            return errMsg;
        }
    }
}
