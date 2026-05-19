using ApiGateway.Model.Configs;
using Ocelot.Errors.Middleware;
using Ocelot.Middleware;
using Ocelot.Claims.Middleware;
using Ocelot.DownstreamPathManipulation.Middleware;
using Ocelot.DownstreamRouteFinder.Middleware;
using Ocelot.DownstreamUrlCreator.Middleware;
using Ocelot.Headers.Middleware;
using Ocelot.LoadBalancer.Middleware;
using Ocelot.Multiplexer;
using Ocelot.QueryStrings.Middleware;
using Ocelot.RateLimit.Middleware;
using Ocelot.Request.Middleware;
using Ocelot.Requester.Middleware;
using Ocelot.RequestId.Middleware;
using Ocelot.Responder.Middleware;
using Ocelot.Security.Middleware;
using ApiGateway.Middleware;

namespace ApiGateway.Container
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseCustomOcelotMiddleware(this IApplicationBuilder app, Action<AuthorizationOptions> authorizationOptions)
        {
            var options = new AuthorizationOptions();
            authorizationOptions(options);

            app.UseOcelot((ocelotBuilder, pipelineConfiguration) =>
            {
                // This sets up the downstream context and gets the config
                app.UseDownstreamContextMiddleware();

                // This is registered to catch any global exceptions that are not handled
                // It also sets the Request Id if anything is set globally
                ocelotBuilder.UseExceptionHandlerMiddleware();

                // This is registered first so it can catch any errors and issue an appropriate response
                ocelotBuilder.UseResponderMiddleware();
                ocelotBuilder.UseDownstreamRouteFinderMiddleware();
                ocelotBuilder.UseMultiplexingMiddleware();

                // This security module, IP whitelist blacklist, extended security mechanism
                ocelotBuilder.UseSecurityMiddleware();
                ocelotBuilder.UseHttpHeadersTransformationMiddleware();
                ocelotBuilder.UseDownstreamRequestInitialiser();

                // Check whether the request is ratelimit, and if there is no continue processing
                ocelotBuilder.UseRateLimiting();
                ocelotBuilder.UseRequestIdMiddleware();
                ocelotBuilder.UseMiddleware<OcelotAuthorizationMiddleware>(options);

                // The next thing we do is look at any claims transforms in case this is important for authorization
                ocelotBuilder.UseClaimsToClaimsMiddleware();

                // Now we can run the claims to headers transformation middleware
                ocelotBuilder.UseClaimsToHeadersMiddleware();

                // Allow the user to implement their own query string manipulation logic
                ocelotBuilder.UseIfNotNull(pipelineConfiguration.PreQueryStringBuilderMiddleware);

                // Now we can run any claims to query string transformation middleware
                ocelotBuilder.UseClaimsToQueryStringMiddleware();
                ocelotBuilder.UseClaimsToDownstreamPathMiddleware();
                ocelotBuilder.UseLoadBalancingMiddleware();
                ocelotBuilder.UseDownstreamUrlCreatorMiddleware();
                ocelotBuilder.UseHttpRequesterMiddleware();
            }).Wait();

            return app;
        }

        public static void UseIfNotNull(this IApplicationBuilder builder,
            Func<HttpContext, Func<Task>, Task> middleware)
        {
            if (middleware != null)
            {
                builder.Use(middleware);
            }
        }
    }
}
