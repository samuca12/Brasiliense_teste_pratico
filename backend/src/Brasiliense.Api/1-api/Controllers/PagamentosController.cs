using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

[ApiController]
[Route("api/pagamentos")]
public sealed class PagamentosController(IPagamentoService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PagamentoDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}", Name = "PagamentoPorId")]
    public async Task<ActionResult<PagamentoDto>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<PagamentoDto>> Create(PagamentoInput input, CancellationToken cancellationToken) =>
        ToCreateResult(await service.CreateAsync(input, cancellationToken), nameof(Get), new { id = input.CodigoPagamento });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PagamentoInput input, CancellationToken cancellationToken) =>
        ToUpdateResult(await service.UpdateAsync(id, input, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        ToDeleteResult(await service.DeleteAsync(id, cancellationToken));
}