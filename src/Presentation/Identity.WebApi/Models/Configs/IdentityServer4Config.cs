using IdentityServer4.Models;
using IdentityServer4;

namespace Identity.WebApi.Models.Configs
{
    public sealed class Scope
    {
        public const string MailSender = "mailsender.scope";
    }
    public static class IdentityServer4Config
    {
        public static IEnumerable<Client> Clients(IConfiguration configuration) =>
            new Client[]
            {
                    new Client
                    {
                        ClientId = configuration.GetValue<string>("IdentityServer4:Clients:MailSender:ClientId"),
                        ClientSecrets =
                        {
                            new Secret(configuration.GetValue<string>("IdentityServer4:Clients:MailSender:ClientSecret").Sha256())
                        },
                        AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                        AccessTokenType = AccessTokenType.Jwt,
                        AccessTokenLifetime = (int)TimeSpan.FromHours(2).TotalSeconds,
                        UpdateAccessTokenClaimsOnRefresh = true,
                        AllowOfflineAccess = true,
                        RefreshTokenExpiration = TokenExpiration.Sliding,
                        RefreshTokenUsage = TokenUsage.OneTimeOnly,
                        SlidingRefreshTokenLifetime = (int)TimeSpan.FromDays(15).TotalSeconds,
                        AlwaysSendClientClaims = true,
                        AllowedScopes =
                        {
                            IdentityServerConstants.StandardScopes.OpenId,
                            IdentityServerConstants.StandardScopes.Profile,
                            IdentityServerConstants.StandardScopes.Email,
                            IdentityServerConstants.StandardScopes.OfflineAccess,
                            Scope.MailSender
                        }
                    }
            };
        public static IEnumerable<ApiResource> ApiResources =>
            new ApiResource[]
            {
                    new ApiResource("mailsender.apigateway")
                    {
                        Scopes =
                        {
                            Scope.MailSender
                        },
                        ApiSecrets = new[]
                        {
                            new Secret("fJKZlExoZs7WYH8ovTDmZo7WzKmvk5LB".Sha256())
                        }
                    }
            };
        public static IEnumerable<ApiScope> ApiScopes =>
            new List<ApiScope>()
            {
                     new ApiScope(Scope.MailSender, "Mail Sender Api Scope")
            };
        public static IEnumerable<IdentityResource> IdentityResources =>
               new IdentityResource[]
               {
                        new IdentityResources.OpenId(),
                        new IdentityResources.Profile(),
                        new IdentityResources.Email()
               };
    }
}
