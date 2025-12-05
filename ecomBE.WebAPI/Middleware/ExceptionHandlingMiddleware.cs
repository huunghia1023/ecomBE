using System.Net;
using System.Text.Json;

namespace ecomBE.WebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Invoke(HttpContext context)
        {
            if (context == null)
            {
                _logger.LogError("HttpContext is null in ExceptionHandlingMiddleware");
                return;
            }

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception caught in ExceptionHandlingMiddleware");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            try
            {
                // Check if context and response are valid
                if (context?.Response == null)
                {
                    _logger.LogError("HttpContext or Response is null when handling exception");
                    return;
                }

                // Check if response has already been started
                if (context.Response.HasStarted)
                {
                    _logger.LogWarning("Cannot modify response after it has started. Exception: {Exception}", ex.Message);
                    return;
                }

                // Set response properties
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = "Internal Server Error",
                    Detail = ex?.Message ?? "Unknown error occurred"
                };

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = false
                };

                var json = JsonSerializer.Serialize(response, options);

                if (!string.IsNullOrEmpty(json))
                {
                    await context.Response.WriteAsync(json);
                }
            }
            catch (Exception handlingEx)
            {
                _logger.LogError(handlingEx, "Exception occurred while handling original exception: {OriginalException}", ex?.Message ?? "Unknown");

                try
                {
                    if (context?.Response != null && !context.Response.HasStarted)
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        await context.Response.WriteAsync("Internal Server Error");
                    }
                }
                catch
                {
                    _logger.LogError("Failed to write error response to client");
                }
            }
        }
    }
}
