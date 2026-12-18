using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using TaskManagement.API.Extensions;
using TaskManagement.Core.Common;

namespace TaskManagement.API.Controllers;

/// <summary>
/// Saare controllers ki base class. Do common kaam ek jagah:
///   1. CurrentUser: token se login wala user
///   2. ToErrorResponse: service ke error ko sahi HTTP status code + ProblemDetails JSON mein badalna
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected CurrentUser CurrentUser => User.ToCurrentUser();

    protected ActionResult ToErrorResponse<T>(ServiceResult<T> result)
    {
        var statusCode = result.ErrorType switch
        {
            ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
            ServiceErrorType.Conflict => StatusCodes.Status409Conflict,
            ServiceErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ServiceErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status400BadRequest
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = ReasonPhrases.GetReasonPhrase(statusCode),
            Detail = result.ErrorMessage
        };

        return StatusCode(statusCode, problem);
    }
}
