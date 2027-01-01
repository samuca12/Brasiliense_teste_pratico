using Brasiliense.Api.Api.DTOs;
using Brasiliense.Api.Data.Entities;
using Brasiliense.Api.Repositories;

namespace Brasiliense.Api.Services;

public interface ICidadeService : IEntityCrudService<CidadeDto, CidadeInput>;
public interface IEdificioService : IEntityCrudService<EdificioDto, EdificioInput>
{
    Task<ServiceResult<EdificioDto>> CreateGeneratedAsync(EdificioCreateInput input, CancellationToken cancellationToken);
}
public interface IApartamentoService : IEntityCrudService<ApartamentoDto, ApartamentoInput>
{
    Task<ServiceResult<IReadOnlyList<ApartamentoDto>>> GetByEdificioAsync(int codigoEdificio, CancellationToken cancellationToken);
    Task<ServiceResult<ApartamentoDto>> CreateForEdificioAsync(int codigoEdificio, ApartamentoChildInput input, CancellationToken cancellationToken);
    Task<ServiceResult<ApartamentoDto>> UpdateForEdificioAsync(int codigoEdificio, int codigoApartamento, ApartamentoChildInput input, CancellationToken cancellationToken);
}

public interface IPagamentoService : IEntityCrudService<PagamentoDto, PagamentoInput>
{
    Task<ServiceResult<IReadOnlyList<PagamentoDto>>> GetByApartamentoAsync(int codigoApartamento, CancellationToken cancellationToken);
    Task<ServiceResult<PagamentoDto>> CreateForApartamentoAsync(int codigoApartamento, PagamentoChildInput input, CancellationToken cancellationToken);
    Task<ServiceResult<PagamentoDto>> UpdateForApartamentoAsync(int codigoApartamento, int codigoPagamento, PagamentoChildInput input, CancellationToken cancellationToken);
}

public sealed class CidadeService : CrudService<Cidade, CidadeDto, CidadeInput>, ICidadeService
{
    public CidadeService(IAppRepository repository) : base(repository,
        item => new CidadeDto(item.CodigoCidade, item.NomeCidade, item.Estado),
        input => input.CodigoCidade,
        input => new Cidade { CodigoCidade = input.CodigoCidade, NomeCidade = input.NomeCidade.Trim(), Estado = input.Estado.ToUpperInvariant() },
        (item, input) => { item.NomeCidade = input.NomeCidade.Trim(); item.Estado = input.Estado.ToUpperInvariant(); },
        item => item.CodigoCidade,
        (_, _) => Task.FromResult<string?>(null),
        async (item, token) => await repository.CidadeHasEdificiosAsync(item.CodigoCidade, token) ? "A cidade possui edifícios vinculados. Remova-os antes de excluir a cidade." : null) { }
}

public sealed class EdificioService : CrudService<Edificio, EdificioDto, EdificioInput>, IEdificioService
{
    public EdificioService(IAppRepository repository) : base(repository,
        item => new EdificioDto(item.CodigoEdificio, item.NomeEdificio, item.Andares, item.CodigoCidade),
        input => input.CodigoEdificio,
        input => new Edificio { CodigoEdificio = input.CodigoEdificio, NomeEdificio = input.NomeEdificio.Trim(), Andares = input.Andares, CodigoCidade = input.CodigoCidade },
        (item, input) => { item.NomeEdificio = input.NomeEdificio.Trim(); item.Andares = input.Andares; item.CodigoCidade = input.CodigoCidade; },
        item => item.CodigoEdificio,
        async (input, token) => await repository.ExistsAsync<Cidade>(input.CodigoCidade, token) ? null : "Cidade não encontrada.",
        async (item, token) => await repository.EdificioHasApartamentosAsync(item.CodigoEdificio, token) ? "O edifício possui apartamentos vinculados. Remova-os antes de excluir o edifício." : null) { }

    public async Task<ServiceResult<EdificioDto>> CreateGeneratedAsync(EdificioCreateInput input, CancellationToken cancellationToken)
    {
        var codigoEdificio = await Repository.GetNextCodigoEdificioAsync(cancellationToken);
        return await CreateAsync(new EdificioInput
        {
            CodigoEdificio = codigoEdificio,
            NomeEdificio = input.NomeEdificio,
            Andares = input.Andares,
            CodigoCidade = input.CodigoCidade
        }, cancellationToken);
    }
}

public sealed class ApartamentoService : CrudService<Apartamento, ApartamentoDto, ApartamentoInput>, IApartamentoService
{
    public ApartamentoService(IAppRepository repository) : base(repository,
        item => new ApartamentoDto(item.CodigoApartamento, item.CodigoEdificio, item.Metragem, item.Andar, item.NumeroQuartos),
        input => input.CodigoApartamento,
        input => new Apartamento { CodigoApartamento = input.CodigoApartamento, CodigoEdificio = input.CodigoEdificio, Metragem = input.Metragem, Andar = input.Andar, NumeroQuartos = input.NumeroQuartos },
        (item, input) => { item.CodigoEdificio = input.CodigoEdificio; item.Metragem = input.Metragem; item.Andar = input.Andar; item.NumeroQuartos = input.NumeroQuartos; },
        item => item.CodigoApartamento,
        async (input, token) => await repository.ExistsAsync<Edificio>(input.CodigoEdificio, token) ? null : "Edifício não encontrado.",
        async (item, token) => await repository.ApartamentoHasPagamentosAsync(item.CodigoApartamento, token) ? "O apartamento possui pagamentos vinculados. Remova-os antes de excluir o apartamento." : null) { }

    public async Task<ServiceResult<IReadOnlyList<ApartamentoDto>>> GetByEdificioAsync(int codigoEdificio, CancellationToken cancellationToken)
    {
        if (!await Repository.ExistsAsync<Edificio>(codigoEdificio, cancellationToken))
            return new ServiceResult<IReadOnlyList<ApartamentoDto>>(NotFound: true);

        var items = await Repository.ListApartamentosByEdificioAsync(codigoEdificio, cancellationToken);
        return new ServiceResult<IReadOnlyList<ApartamentoDto>>(items.Select(Map).ToList());
    }

    public async Task<ServiceResult<ApartamentoDto>> CreateForEdificioAsync(int codigoEdificio, ApartamentoChildInput input, CancellationToken cancellationToken)
    {
        var nextCode = await Repository.GetNextCodigoApartamentoAsync(cancellationToken);
        return await CreateAsync(new ApartamentoInput
        {
            CodigoApartamento = nextCode,
            CodigoEdificio = codigoEdificio,
            Metragem = input.Metragem,
            Andar = input.Andar,
            NumeroQuartos = input.NumeroQuartos
        }, cancellationToken);
    }

    public async Task<ServiceResult<ApartamentoDto>> UpdateForEdificioAsync(int codigoEdificio, int codigoApartamento, ApartamentoChildInput input, CancellationToken cancellationToken)
    {
        var current = await Repository.GetAsync<Apartamento>(codigoApartamento, cancellationToken);
        if (current is null || current.CodigoEdificio != codigoEdificio)
            return new ServiceResult<ApartamentoDto>(NotFound: true);

        return await UpdateAsync(codigoApartamento, new ApartamentoInput
        {
            CodigoApartamento = codigoApartamento,
            CodigoEdificio = codigoEdificio,
            Metragem = input.Metragem,
            Andar = input.Andar,
            NumeroQuartos = input.NumeroQuartos
        }, cancellationToken);
    }

    private static ApartamentoDto Map(Apartamento item) =>
        new(item.CodigoApartamento, item.CodigoEdificio, item.Metragem, item.Andar, item.NumeroQuartos);
}

public sealed class PagamentoService : CrudService<PagamentoCondominio, PagamentoDto, PagamentoInput>, IPagamentoService
{
    public PagamentoService(IAppRepository repository) : base(repository,
        item => new PagamentoDto(item.CodigoPagamento, item.CodigoApartamento, item.DataPagamento, item.ValorPagamento),
        input => input.CodigoPagamento,
        input => new PagamentoCondominio { CodigoPagamento = input.CodigoPagamento, CodigoApartamento = input.CodigoApartamento, DataPagamento = input.DataPagamento!.Value, ValorPagamento = input.ValorPagamento },
        (item, input) => { item.CodigoApartamento = input.CodigoApartamento; item.DataPagamento = input.DataPagamento!.Value; item.ValorPagamento = input.ValorPagamento; },
        item => item.CodigoPagamento,
        async (input, token) => await repository.ExistsAsync<Apartamento>(input.CodigoApartamento, token) ? null : "Apartamento não encontrado.",
        (_, _) => Task.FromResult<string?>(null)) { }

    public async Task<ServiceResult<IReadOnlyList<PagamentoDto>>> GetByApartamentoAsync(int codigoApartamento, CancellationToken cancellationToken)
    {
        if (!await Repository.ExistsAsync<Apartamento>(codigoApartamento, cancellationToken))
            return new ServiceResult<IReadOnlyList<PagamentoDto>>(NotFound: true);

        var items = await Repository.ListPagamentosByApartamentoAsync(codigoApartamento, cancellationToken);
        return new ServiceResult<IReadOnlyList<PagamentoDto>>(items.Select(Map).ToList());
    }

    public async Task<ServiceResult<PagamentoDto>> CreateForApartamentoAsync(int codigoApartamento, PagamentoChildInput input, CancellationToken cancellationToken)
    {
        var nextCode = await Repository.GetNextCodigoPagamentoAsync(cancellationToken);
        return await CreateAsync(new PagamentoInput
        {
            CodigoPagamento = nextCode,
            CodigoApartamento = codigoApartamento,
            DataPagamento = input.DataPagamento!.Value,
            ValorPagamento = input.ValorPagamento
        }, cancellationToken);
    }

    public async Task<ServiceResult<PagamentoDto>> UpdateForApartamentoAsync(int codigoApartamento, int codigoPagamento, PagamentoChildInput input, CancellationToken cancellationToken)
    {
        var current = await Repository.GetAsync<PagamentoCondominio>(codigoPagamento, cancellationToken);
        if (current is null || current.CodigoApartamento != codigoApartamento)
            return new ServiceResult<PagamentoDto>(NotFound: true);

        return await UpdateAsync(codigoPagamento, new PagamentoInput
        {
            CodigoPagamento = codigoPagamento,
            CodigoApartamento = codigoApartamento,
            DataPagamento = input.DataPagamento!.Value,
            ValorPagamento = input.ValorPagamento
        }, cancellationToken);
    }

    private static PagamentoDto Map(PagamentoCondominio item) =>
        new(item.CodigoPagamento, item.CodigoApartamento, item.DataPagamento, item.ValorPagamento);

}