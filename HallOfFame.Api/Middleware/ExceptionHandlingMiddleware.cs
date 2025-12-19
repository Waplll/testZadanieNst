using System.Text.Json;
using HallOfFame.Application.DTOs;
using HallOfFame.Domain.Exceptions;

namespace HallOfFame.Api.Middleware
{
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
                _logger.LogError(ex, "Ошибка обработки запроса: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var statusCode = exception switch
            {
                PersonNotFoundException => StatusCodes.Status404NotFound,
                InvalidPersonDataException => StatusCodes.Status400BadRequest,
                ArgumentException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            var response = new ErrorResponseDto
            {
                StatusCode = statusCode,
                Message = statusCode == 500 ? "Внутренняя ошибка сервера" : exception.Message,
                Details = statusCode == 500 ? null : exception.StackTrace
            };

            context.Response.StatusCode = statusCode;
            
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsJsonAsync(response, options: jsonOptions);
        }
    }
}