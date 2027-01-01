using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

[ApiController]
[Route("api/apartamentos")]
public sealed class ApartamentosController(IApartamentoService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ApartamentoDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}", Name = "ApartamentoPorId")]
    public async Task<ActionResult<ApartamentoDto>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("{codigoApartamento:int}/pagamentos", Name = "PagamentosPorApartamento")]
    public async Task<ActionResult<IReadOnlyList<PagamentoDto>>> GetPagamentos(int codigoApartamento, [FromServices] IPagamentoService pagamentos, CancellationToken cancellationToken)
    {
        var result = await pagamentos.GetByApartamentoAsync(codigoApartamento, cancellationToken);
        return result.NotFound ? NotFound() : Ok(result.Value);
    }

    [HttpPost("{codigoApartamento:int}/pagamentos")]
    public async Task<ActionResult<PagamentoDto>> CreatePagamento(int codigoApartamento, PagamentoChildInput input, [FromServices] IPagamentoService pagamentos, CancellationToken cancellationToken)
    {
        var result = await pagamentos.CreateForApartamentoAsync(codigoApartamento, input, cancellationToken);
        if (result.NotFound) return NotFound();
        if (result.Conflict) return Conflict();
        if (result.Error is not null) return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]> { ["relacionamento"] = [result.Error] }));
        return CreatedAtRoute("PagamentoPorId", new { id = result.Value!.CodigoPagamento }, result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<ApartamentoDto>> Create(ApartamentoInput input, CancellationToken cancellationToken) =>
        ToCreateResult(await service.CreateAsync(input, cancellationToken), nameof(Get), new { id = input.CodigoApartamento });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ApartamentoInput input, CancellationToken cancellationToken) =>
        ToUpdateResult(await service.UpdateAsync(id, input, cancellationToken));

    [HttpPut("{codigoApartamento:int}/pagamentos/{codigoPagamento:int}")]
    public async Task<IActionResult> UpdatePagamento(int codigoApartamento, int codigoPagamento, PagamentoChildInput input, [FromServices] IPagamentoService pagamentos, CancellationToken cancellationToken) =>
        ToUpdateResult(await pagamentos.UpdateForApartamentoAsync(codigoApartamento, codigoPagamento, input, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        ToDeleteResult(await service.DeleteAsync(id, cancellationToken));
}