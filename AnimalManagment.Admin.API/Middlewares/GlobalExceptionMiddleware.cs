using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace AnimalManagment.Admin.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred.");

                var statusCode = ex switch
                {
                    ValidationException =>
                        (int)HttpStatusCode.BadRequest,

                    HttpRequestException =>
                        (int)HttpStatusCode.BadGateway,

                    TaskCanceledException =>
                        StatusCodes.Status504GatewayTimeout,

                    _ => (int)HttpStatusCode.InternalServerError
                };

                var message = statusCode switch
                {
                    400 => ex.Message,
                    502 => "A downstream service is unavailable.",
                    504 => "The request timed out.",
                    _ => "An unexpected error occurred."
                };

                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(new
                {
                    statusCode,
                    message
                });
            }
        }
    }
}