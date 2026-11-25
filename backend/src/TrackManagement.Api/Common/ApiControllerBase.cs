using Microsoft.AspNetCore.Mvc;
using TrackManagement.Domain.Common;

namespace TrackManagement.Api.Common;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Turns a domain/application <see cref="Error"/> into an RFC 9457 ProblemDetails response.</summary>
    protected ObjectResult Problem(Error error)
    {
        var (status, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Invalid request"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            ErrorType.BusinessRule => (StatusCodes.Status422UnprocessableEntity, "Business rule violated"),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };

        var problem = ProblemDetailsFactory.CreateProblemDetails(HttpContext, status, title, detail: error.Description);
        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem) { StatusCode = status };
    }
}
