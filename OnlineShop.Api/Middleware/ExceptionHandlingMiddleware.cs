
using FluentValidation;
using OnlineShop.Application.Common.Exceptions;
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
            _logger.LogWarning(
                "Validation failed: {Message}",
                exception.Message);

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

            await WriteErrorResponse(
                context,
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
                errors);
        }
        catch (NotFoundException exception)
        {
            _logger.LogWarning(
                "Resource not found: {Message}",
                exception.Message);

            await WriteErrorResponse(
                context,
                HttpStatusCode.NotFound,
                exception.Message);
        }
        catch (ConflictException exception)
        {
            _logger.LogWarning(
                "Business conflict: {Message}",
                exception.Message);

            await WriteErrorResponse(
                context,
                HttpStatusCode.Conflict,
                exception.Message);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected or cancelled the request.
            _logger.LogDebug("Request was cancelled by the client.");
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred.");

            await WriteErrorResponse(
                context,
                HttpStatusCode.InternalServerError,
                "An unexpected server error occurred.");
        }
    }

    private static async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, string title, object? errors = null)
    {
        if (context.Response.HasStarted)
            throw new InvalidOperationException(
                "The response has already started.");

        context.Response.Clear();
        context.Response.StatusCode = (int)statusCode;

        await context.Response.WriteAsJsonAsync(new
        {
            Status = (int)statusCode,
            Title = title,
            Errors = errors,
            TraceId = context.TraceIdentifier
        });
    }
}
