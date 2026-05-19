using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace MailSender.Application.Extensions
{
    public static class HttpExtensions
    {
        public static string GetHeader(this HttpContext context, string key)
        {
            StringValues tokenValues = StringValues.Empty;
            var keys = context.Request.Headers.Keys;
            if (!keys.Any(s => s.Equals(key, StringComparison.OrdinalIgnoreCase)))
            {
                return tokenValues.ToString();
            }

            {
                var parameterKey = keys.FirstOrDefault(s => s.Equals(key, StringComparison.OrdinalIgnoreCase));
                if (!string.IsNullOrEmpty(parameterKey))
                {
                    context.Request.Headers.TryGetValue(parameterKey, out tokenValues);
                }
            }

            return tokenValues.ToString();
        }
        public static int GetUserId(this HttpContext httpContext)
        {
            string claimKey = "UserId";
            if (httpContext.Request.Headers.ContainsKey(claimKey))
            {
                return Convert.ToInt32(httpContext.Request.Headers[claimKey]);
            }

            return 0;
        }
        public static string GetClaimValue(this HttpContext httpContext, string claimKey)
        {
            if (httpContext.Request.Headers.ContainsKey(claimKey))
            {
                return httpContext.Request.Headers[claimKey].ToString();
            }

            return string.Empty;
        }
    }
}
