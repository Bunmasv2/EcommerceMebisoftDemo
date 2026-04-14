using System.Text.Json;
using Ecommerce.WebAPI.Common.Exceptions;

namespace Ecommerce.WebAPI.Middleware;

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
            _logger.LogError(ex, "Đã xảy ra lỗi hệ thống: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        if (exception is ErrorException errorException)
        {
            context.Response.StatusCode = errorException.StatusCode;
            var result = JsonSerializer.Serialize(new
            {
                StatusCode = errorException.StatusCode,
                ErrorCode = errorException.ErrorCode,
                Message = errorException.ErrorMessage
            });
            return context.Response.WriteAsync(result);
        }

        var statusCode = StatusCodes.Status500InternalServerError;
        var message = "Đã xảy ra lỗi không xác định từ hệ thống.";
        var errorCode = "INTERNAL_SERVER_ERROR";
        switch (exception)
        {
            case KeyNotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                message = exception.Message;
                errorCode = "NOT_FOUND";
                break;
            case UnauthorizedAccessException:
                statusCode = StatusCodes.Status401Unauthorized;
                message = exception.Message;
                errorCode = "UNAUTHORIZED";
                break;
            case ForbiddenAccessException:
                statusCode = StatusCodes.Status403Forbidden;
                message = exception.Message;
                errorCode = "FORBIDDEN";
                break;
            case InvalidOperationException:
                statusCode = StatusCodes.Status400BadRequest;
                message = exception.Message;
                errorCode = "BAD_REQUEST";
                break;
            case ArgumentNullException:
                statusCode = StatusCodes.Status400BadRequest;
                message = exception.Message;
                errorCode = "INVALID_ARGUMENT";
                break;
            case ArgumentException:
                statusCode = StatusCodes.Status400BadRequest;
                message = exception.Message;
                errorCode = "INVALID_ARGUMENT";
                break;
        }

        context.Response.StatusCode = statusCode;
        var errorResult = JsonSerializer.Serialize(new
        {
            StatusCode = statusCode,
            ErrorCode = errorCode,
            Message = message
        });

        return context.Response.WriteAsync(errorResult);
    }
}