using System.Net;
using System.Text.Json;
using StudentEventManagementSystem.Core.Exceptions;

namespace StudentEventManagementSystem.API.Middleware
{
    /// <summary>
    /// Centralized exception handling middleware. Catches exceptions thrown anywhere
    /// in the pipeline (typically from the service layer) and converts them into a
    /// consistent JSON (ProblemDetails-style) error response with the correct
    /// HTTP status code, instead of letting them bubble up as unhandled 500 errors.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, title) = exception switch
            {
                NotFoundException => (HttpStatusCode.NotFound, "Resource not found"),
                ConflictException => (HttpStatusCode.Conflict, "Conflict"),
                BadRequestException => (HttpStatusCode.BadRequest, "Bad request"),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
            };

            if (statusCode == HttpStatusCode.InternalServerError)
                _logger.LogError(exception, "Unhandled exception while processing {Path}", context.Request.Path);
            else
                _logger.LogWarning("{ExceptionType} while processing {Path}: {Message}",
                    exception.GetType().Name, context.Request.Path, exception.Message);

            var problemDetails = new
            {
                status = (int)statusCode,
                title,
                detail = exception.Message,
                instance = context.Request.Path.Value
            };

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
