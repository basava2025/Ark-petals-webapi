using System.Net;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using ProfileManagementAPI_CQRS.Resources;

namespace ProfileManagementAPI_CQRS.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger,
            IStringLocalizer<SharedResource> localizer)
        {
            _next = next;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    status = 500,
                    error = _localizer["ServerError"].Value
                };

                await context.Response.WriteAsync(
                    JsonConvert.SerializeObject(errorResponse)
                );
            }
        }
    }
}
