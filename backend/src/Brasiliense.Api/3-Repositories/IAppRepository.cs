using Brasiliense.Api.Data.Entities;

namespace Brasiliense.Api.Repositories;

public interface IAppRepository
{
    Task<List<TEntity>> ListAsync<TEntity>(CancellationToken cancellationToken) where TEntity : class;
    Task<List<Apartamento>> ListApartamentosByEdificioAsync(int codigoEdificio, CancellationToken cancellationToken);
    Task<List<PagamentoCondominio>> ListPagamentosByApartamentoAsync(int codigoApartamento, CancellationToken cancellationToken);
    ValueTask<TEntity?> GetAsync<TEntity>(int id, CancellationToken cancellationToken) where TEntity : class;
    Task<bool> ExistsAsync<TEntity>(int id, CancellationToken cancellationToken) where TEntity : class;
    Task<bool> CidadeHasEdificiosAsync(int codigoCidade, CancellationToken cancellationToken);
    Task<bool> EdificioHasApartamentosAsync(int codigoEdificio, CancellationToken cancellationToken);
    Task<bool> ApartamentoHasPagamentosAsync(int codigoApartamento, CancellationToken cancellationToken);
    Task<int> GetNextCodigoEdificioAsync(CancellationToken cancellationToken);
    Task<int> GetNextCodigoApartamentoAsync(CancellationToken cancellationToken);
    Task<int> GetNextCodigoPagamentoAsync(CancellationToken cancellationToken);
    Task AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken) where TEntity : class;
    Task SaveAsync(CancellationToken cancellationToken);
    Task DeleteAsync<TEntity>(TEntity entity, CancellationToken cancellationToken) where TEntity : class;
}