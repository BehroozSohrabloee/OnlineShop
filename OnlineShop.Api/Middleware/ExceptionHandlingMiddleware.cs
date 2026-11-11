
using FluentValidation;
using System.Net;

namespace OnlineShop.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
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
        catch (ValidationException exception)
        {
            _logger.LogWarning("Validation failed: {Message}", exception.Message);

            if (context.Response.HasStarted)
                throw;

            var errors = exception.Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(x => x.ErrorMessage)
                        .Distinct()
                        .ToArray());

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            await context.Response.WriteAsJsonAsync(new
            {
                Status = context.Response.StatusCode,
                Title = "One or more validation errors occurred.",
                Errors = errors,
                TraceId = context.TraceIdentifier
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unexpected error occurred.");

            if (context.Response.HasStarted)
                throw;

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                Status = context.Response.StatusCode,
                Title = "An unexpected server error occurred.",
                TraceId = context.TraceIdentifier
            });
        }
    }
}
