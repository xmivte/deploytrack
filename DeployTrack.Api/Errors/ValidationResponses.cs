using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace DeployTrack.Api.Errors;

public static class ValidationResponses
{
    // ASP.NET Core calls this whenever model validation fails, before the controller
    // method runs. By default it always answers 400. We answer 400 only when the request
    // itself cannot be read (broken JSON, a value of the wrong type, an empty body, or bad
    // query parameters on a GET), and 422 when the JSON was read fine but its values
    // break a rule, such as a name that is too short or an invalid URL.
    public static IActionResult Create(ActionContext context)
    {
        bool isGet = HttpMethods.IsGet(context.HttpContext.Request.Method);

        // JSON reading errors are reported under keys that start with "$" (for example
        // "$.name"), and an empty body is reported under an empty key.
        bool bodyUnreadable = context.ModelState.Keys.Any(key => key == "" || key.StartsWith("$"));

        int status;
        string title;

        if (bodyUnreadable)
        {
            // When the body cannot be read, ASP.NET Core also adds a vague "The request field
            // is required." error for the body parameter. Every controller names that
            // parameter "request", so we drop it and keep only the useful JSON error.
            context.ModelState.Remove("request");
        }

        if (isGet || bodyUnreadable)
        {
            status = StatusCodes.Status400BadRequest;
            title = "Bad Request";
        }
        else
        {
            status = StatusCodes.Status422UnprocessableEntity;
            title = "Validation failed";
        }

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(context.HttpContext, context.ModelState, status, title);

        var result = new ObjectResult(problem) { StatusCode = status };
        result.ContentTypes.Add("application/problem+json");
        return result;
    }
}
