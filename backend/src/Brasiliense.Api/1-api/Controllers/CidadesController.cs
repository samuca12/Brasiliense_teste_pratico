using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brasiliense.Api.Api.Controllers;

[ApiController]
[Route("api/cidades")]
public sealed class CidadesController(ICidadeService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CidadeDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CidadeDto>> Get(int id, CancellationToken cancellationToken)
    {
        var item = await service.GetAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CidadeDto>> Create(CidadeInput input, CancellationToken cancellationToken) =>
        ToCreateResult(await service.CreateAsync(input, cancellationToken), nameof(Get), new { id = input.CodigoCidade });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CidadeInput input, CancellationToken cancellationToken) =>
        ToUpdateResult(await service.UpdateAsync(id, input, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        ToDeleteResult(await service.DeleteAsync(id, cancellationToken));
}