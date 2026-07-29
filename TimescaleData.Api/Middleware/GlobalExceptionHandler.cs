using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TimescaleData.Api.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Произошла необработанная ошибка: {Message}", exception.Message);

            var (statusCode, title, detail) = exception switch
            {
                System.ComponentModel.DataAnnotations.ValidationException valEx => (
                    StatusCodes.Status400BadRequest,
                    "Ошибка валидации данных CSV файла",
                    valEx.Message
                ),
                FluentValidation.ValidationException fluentEx => (
                    StatusCodes.Status400BadRequest,
                    "Ошибка валидации данных CSV файла",
                    fluentEx.Message
                ),
                ArgumentException argEx => (
                    StatusCodes.Status400BadRequest,
                    "Некорректный запрос",
                    argEx.Message
                ),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Внутренняя ошибка сервера",
                    "Произошла непредвиденная ошибка при обработке запроса."
                )
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
