using Brasiliense.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> ToReadResult<T>(ServiceResult<T> result)
    {
        if (result.NotFound) return NotFound();
        if (result.Conflict) return Conflict();
        if (result.Error is not null) return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["relacionamento"] = [result.Error] }));
        return Ok(result.Value);
    }

    protected ActionResult<T> ToCreateResult<T>(ServiceResult<T> result, string action, object routeValues)
    {
        if (result.Conflict) return Conflict();
        if (result.Error is not null) return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["relacionamento"] = [result.Error] }));
        return CreatedAtAction(action, routeValues, result.Value);
    }

    protected IActionResult ToUpdateResult<T>(ServiceResult<T> result)
    {
        if (result.NotFound) return NotFound();
        if (result.Error is not null) return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["relacionamento"] = [result.Error] }));
        return NoContent();
    }

    protected IActionResult ToDeleteResult(DeleteResult result)
    {
        if (result.NotFound) return NotFound();
        if (result.Conflict is not null)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Exclusão bloqueada",
                Detail = result.Conflict
            });
        }

        return NoContent();
    }
}