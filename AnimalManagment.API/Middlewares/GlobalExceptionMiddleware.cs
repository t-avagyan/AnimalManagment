using AnimalManagment.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace AnimalManagment.API.Middlewares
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
                LogException(ex);

                var statusCode = GetStatusCode(ex);
                var message = GetErrorMessage(ex, statusCode);

                await WriteResponseAsync(context, statusCode, message);
            }
        }

        private int GetStatusCode(Exception ex)
        {
            return ex switch
            {
                NotFoundException => (int)HttpStatusCode.NotFound,
                ValidationException => (int)HttpStatusCode.BadRequest,
                BusinessRuleException => 422,
                ConflictException => (int)HttpStatusCode.Conflict,
                DbUpdateConcurrencyException => (int)HttpStatusCode.Conflict,
                _ => (int)HttpStatusCode.InternalServerError
            };
        }

        private string GetErrorMessage(Exception ex, int statusCode)
        {
            if (statusCode == (int)HttpStatusCode.InternalServerError)
            {
                return "An unexpected error occurred.";
            }

            return ex.Message;
        }

        private void LogException(Exception ex)
        {
            if (ex is NotFoundException ||
                ex is ValidationException ||
                ex is BusinessRuleException)
            {
                _logger.LogWarning(ex, "A business exception occurred.");
            }
            else
            {
                _logger.LogError(ex, "An unexpected error occurred.");
            }
        }

        private async Task WriteResponseAsync(
            HttpContext context,
            int statusCode,
            string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                statusCode,
                message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}