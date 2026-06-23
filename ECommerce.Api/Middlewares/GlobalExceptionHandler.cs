using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Api.Middlewares;

public sealed class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        RequestDelegate next,
        ILogger<GlobalExceptionHandler> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(httpContext, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext httpContext,
        Exception exception)
    {
        _logger.LogError(exception,
            "Unhandled exception: {Message}", exception.Message);

        var (statusCode, title) = exception switch
        {
            NotFoundException ex =>
                (StatusCodes.Status404NotFound, ex.Message),

            ValidationException =>
                (StatusCodes.Status400BadRequest, "Validation failed"),

            DomainException ex =>
                (StatusCodes.Status422UnprocessableEntity, ex.Message),

            _ =>
                (StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred")
        };

        httpContext.Response.Clear();
        httpContext.Response.ContentType = "application/problem+json";
        httpContext.Response.StatusCode = statusCode;

        if (exception is ValidationException validationEx)
        {
            var errors = validationEx.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            await httpContext.Response.WriteAsJsonAsync(
                new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    title,
                    status = statusCode,
                    instance = httpContext.Request.Path.Value,
                    errors
                });
        }
        else
        {
            await httpContext.Response.WriteAsJsonAsync(
                new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Instance = httpContext.Request.Path
                });
        }
    }
}
