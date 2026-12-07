using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Errors;

// Catches exceptions thrown anywhere in a request and writes them as ProblemDetails JSON
// with the matching status code. Anything not listed here falls through to the default
// handler, which returns 500.
public class ApiExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public ApiExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        int status;
        string title;
        string detail;

        if (exception is UnauthorizedException)
        {
            status = StatusCodes.Status401Unauthorized;
            title = "Unauthorized";
            detail = exception.Message;
        }
        else if (exception is ForbiddenException)
        {
            status = StatusCodes.Status403Forbidden;
            title = "Forbidden";
            detail = exception.Message;
        }
        else if (exception is NotFoundException)
        {
            status = StatusCodes.Status404NotFound;
            title = "Not Found";
            detail = exception.Message;
        }
        else if (exception is ConflictException)
        {
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = exception.Message;
        }
        else if (exception is DbUpdateException)
        {
            // The database rejected the change, for example a unique index was violated
            // by two requests arriving at the same moment.
            status = StatusCodes.Status409Conflict;
            title = "Conflict";
            detail = "The change conflicts with existing data.";
        }
        else
        {
            return false;
        }

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            }
        });
    }
}
