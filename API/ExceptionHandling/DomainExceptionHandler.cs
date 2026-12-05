using Application.Exceptions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.ExceptionHandling;

/// <summary>
/// Translates expected exceptions into ProblemDetails responses.
/// Unexpected error returns false and the framework answers with a generic 500.
/// Simplified version without IProblemDetailsService as a constructor argument.
/// </summary>
public sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            GameNotFoundException => (StatusCodes.Status404NotFound, "Game not found"),
            InvalidGameStateException => (StatusCodes.Status409Conflict, "Action not allowed in the current game state"),
            InvalidGameSetupException => (StatusCodes.Status400BadRequest, "Invalid game setup"),
            InvalidThrowException => (StatusCodes.Status400BadRequest, "Invalid throw"),
            DomainException => (StatusCodes.Status400BadRequest, "Domain rule violation"),
            _ => (0, null)
        };

        if (status is 0) return false;

        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message
            }, ct);

        return true;
    }
}