using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

[ApiController]
[Route("api/edificios")]
public sealed class EdificiosController(IEdificioService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EdificioDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EdificioDto>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("{codigoEdificio:int}/apartamentos", Name = "ApartamentosPorEdificio")]
    public async Task<ActionResult<IReadOnlyList<ApartamentoDto>>> GetApartamentos(int codigoEdificio, [FromServices] IApartamentoService apartamentos, CancellationToken cancellationToken)
    {
        var result = await apartamentos.GetByEdificioAsync(codigoEdificio, cancellationToken);
        return result.NotFound ? NotFound() : Ok(result.Value);
    }

    [HttpPost("{codigoEdificio:int}/apartamentos")]
    public async Task<ActionResult<ApartamentoDto>> CreateApartamento(int codigoEdificio, ApartamentoChildInput input, [FromServices] IApartamentoService apartamentos, CancellationToken cancellationToken)
    {
        var result = await apartamentos.CreateForEdificioAsync(codigoEdificio, input, cancellationToken);
        if (result.NotFound) return NotFound();
        if (result.Conflict) return Conflict();
        if (result.Error is not null) return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["relacionamento"] = [result.Error] }));
        return CreatedAtRoute("ApartamentoPorId", new { id = result.Value!.CodigoApartamento }, result.Value);
    }

    [HttpPut("{codigoEdificio:int}/apartamentos/{codigoApartamento:int}")]
    public async Task<IActionResult> UpdateApartamento(int codigoEdificio, int codigoApartamento, ApartamentoChildInput input, [FromServices] IApartamentoService apartamentos, CancellationToken cancellationToken) =>
        ToUpdateResult(await apartamentos.UpdateForEdificioAsync(codigoEdificio, codigoApartamento, input, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<EdificioDto>> Create(EdificioCreateInput input, CancellationToken cancellationToken)
    {
        var result = await service.CreateGeneratedAsync(input, cancellationToken);
        return ToCreateResult(result, nameof(Get), new { id = result.Value?.CodigoEdificio ?? 0 });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EdificioInput input, CancellationToken cancellationToken) =>
        ToUpdateResult(await service.UpdateAsync(id, input, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        ToDeleteResult(await service.DeleteAsync(id, cancellationToken));
}