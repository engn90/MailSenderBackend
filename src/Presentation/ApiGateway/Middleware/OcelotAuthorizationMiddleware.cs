using Microsoft.AspNetCore.Authentication;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Ocelot.Authorization;
using Ocelot.Configuration;
using Ocelot.Logging;
using Ocelot.Middleware;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using ApiGateway.Model.Configs;
using System.IdentityModel.Tokens.Jwt;
using ApiGateway.Model.ViewModels;

namespace ApiGateway.Middleware
{
    public class OcelotAuthorizationMiddleware : OcelotMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AuthorizationOptions _options;
        private readonly IHttpClientFactory _clientFactory;

        public OcelotAuthorizationMiddleware(RequestDelegate next, IHttpClientFactory clientFactory, IOcelotLoggerFactory loggerFactory, AuthorizationOptions options) : base(loggerFactory.CreateLogger<OcelotAuthorizationMiddleware>())
        {
            _next = next;
            _options = options;
            _clientFactory = clientFactory ?? throw new ArgumentNullException(nameof(clientFactory));
        }

        public async Task Invoke(HttpContext httpContext)
        {
            DownstreamRoute downstreamRoute = httpContext.Items.DownstreamRoute();
            string authenticationProviderKey = downstreamRoute.AuthenticationOptions.AuthenticationProviderKey;

            if (string.IsNullOrWhiteSpace(authenticationProviderKey))
            {
                await _next.Invoke(httpContext);
                return;
            }

            AuthenticateResult result = await httpContext.AuthenticateAsync(authenticationProviderKey);
            if (result.Principal != null)
            {
                httpContext.User = result.Principal;
            }

            ClaimsPrincipal user = httpContext.User;
            HttpRequest request = httpContext.Request;

              

            if (user.Identity?.IsAuthenticated == true)
            {
                var claimsIdentity = (ClaimsIdentity)user.Identity;
                var claim = claimsIdentity.FindFirst(JwtRegisteredClaimNames.Sub);
                int userId = Convert.ToInt32(claim.Value);

                bool isAuthorized = await IsAuthorized(request.Path.ToString(), userId);
                if (!isAuthorized)
                {
                    httpContext.Items.SetError(new UnauthorizedError("forbidden, you shall not pass!"));
                    return;
                }
            }
            else
            {
                //_logger.LogInformation("Authentication failed:{@failure}", result.Failure);
                httpContext.Items.SetError(new UnauthenticatedError("unauthorized, need access token!"));
                return;
            }

            await _next.Invoke(httpContext);
        }

        private async Task<bool> IsAuthorized(string requestPath, int userId)
        {
            var claims = await RequestUserClaimsAsync(userId);
            foreach (var claim in claims)
            {
                if (Regex.IsMatch(claim.Name, requestPath, RegexOptions.IgnoreCase))
                    return true;
            }
            return false;
        }

        private async Task<List<ClaimVM>> RequestUserClaimsAsync(int userId)
        {
            List<ClaimVM> claims = new List<ClaimVM>();
            using (var client = _clientFactory.CreateClient())
            {
                try
                {
                    string url = $"{_options.ClaimRequestUrl}?userId=" + userId;
                    var requestMessage = new HttpRequestMessage
                    {
                        RequestUri = new Uri(url),
                        Method = HttpMethod.Get
                    };

                    var response = await client.SendAsync(requestMessage, CancellationToken.None);
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var responseStream = await response.Content.ReadAsStringAsync();
                        var jParse = JObject.Parse(responseStream);
                        if (jParse.ContainsKey("data"))
                        {
                            claims = JsonConvert.DeserializeObject<List<ClaimVM>>(jParse["data"].ToString());
                        }
                    }
                }
                catch
                {

                }
            }
            return claims;
        }
    }
}
