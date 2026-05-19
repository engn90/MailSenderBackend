using System.Net;
using Microsoft.AspNetCore.Http;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Exceptions;
using MailSender.Application.Models.Common;
using MailSender.Application.Extensions;
using ValidationException = MailSender.Application.Exceptions.ValidationException;

namespace MailSender.Application.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAppLogger<ExceptionHandlingMiddleware> _logger;
        public ExceptionHandlingMiddleware(RequestDelegate next, IAppLogger<ExceptionHandlingMiddleware> logger) => (_next, _logger) = (next, logger);

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occured executing {httpContext.Request.Path.Value}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }
        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            string userMsg = "Unhandled exception has occurred.";
            switch (exception)
            {
                case ValidationException validationException:
                    code = HttpStatusCode.BadRequest;
                    userMsg = GetValidationMsg(validationException.Failures);
                    break;
                case BadRequestException badRequestException:
                    code = HttpStatusCode.BadRequest;
                    break;
                case NotFoundException notFoundException:
                    code = HttpStatusCode.NotFound;
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            var exceptionResult = ExceptionHandler.GetResult<Empty>(exception, userMsg);
            return context.Response.WriteAsync(exceptionResult.ToJson());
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
