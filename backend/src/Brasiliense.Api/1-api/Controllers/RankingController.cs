using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

[ApiController]
[Route("api/ranking")]
public sealed class RankingController(IRankingRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RankingCondominioDto>>> Get(
        [FromQuery(Name = "dt_inicio")] DateTime? dataInicio,
        [FromQuery(Name = "dt_termino")] DateTime? dataTermino,
        CancellationToken cancellationToken)
    {
        if (dataInicio.HasValue != dataTermino.HasValue)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["periodo"] = ["Informe dt_inicio e dt_termino juntos."] }));
        }

        var inicio = dataInicio?.Date ?? new DateTime(DateTime.Today.Year, 1, 1);
        var termino = dataTermino?.Date ?? DateTime.Today;
        if (inicio > termino)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["periodo"] = ["dt_inicio deve ser anterior ou igual a dt_termino."] }));
        }

        return Ok(await repository.ObterAsync(inicio, termino, cancellationToken));
    }
}