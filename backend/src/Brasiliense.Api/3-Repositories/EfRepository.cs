using Brasiliense.Api.Data;
using Brasiliense.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brasiliense.Api.Repositories;

public sealed class EfRepository(AppDbContext db) : IAppRepository
{
    public Task<List<TEntity>> ListAsync<TEntity>(CancellationToken cancellationToken) where TEntity : class =>
        db.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

    public Task<List<Apartamento>> ListApartamentosByEdificioAsync(int codigoEdificio, CancellationToken cancellationToken) =>
        db.Apartamentos.AsNoTracking()
            .Where(item => item.CodigoEdificio == codigoEdificio)
            .OrderBy(item => item.CodigoApartamento)
            .ToListAsync(cancellationToken);

    public Task<List<PagamentoCondominio>> ListPagamentosByApartamentoAsync(int codigoApartamento, CancellationToken cancellationToken) =>
        db.Pagamentos.AsNoTracking()
            .Where(item => item.CodigoApartamento == codigoApartamento)
            .OrderByDescending(item => item.DataPagamento)
            .ToListAsync(cancellationToken);

    public ValueTask<TEntity?> GetAsync<TEntity>(int id, CancellationToken cancellationToken) where TEntity : class =>
        db.Set<TEntity>().FindAsync([id], cancellationToken);

    public async Task<bool> ExistsAsync<TEntity>(int id, CancellationToken cancellationToken) where TEntity : class =>
        await db.Set<TEntity>().FindAsync([id], cancellationToken) is not null;

    public Task<bool> CidadeHasEdificiosAsync(int codigoCidade, CancellationToken cancellationToken) =>
        db.Edificios.AnyAsync(item => item.CodigoCidade == codigoCidade, cancellationToken);

    public Task<bool> EdificioHasApartamentosAsync(int codigoEdificio, CancellationToken cancellationToken) =>
        db.Apartamentos.AnyAsync(item => item.CodigoEdificio == codigoEdificio, cancellationToken);

    public Task<bool> ApartamentoHasPagamentosAsync(int codigoApartamento, CancellationToken cancellationToken) =>
        db.Pagamentos.AnyAsync(item => item.CodigoApartamento == codigoApartamento, cancellationToken);

    public async Task<int> GetNextCodigoEdificioAsync(CancellationToken cancellationToken)
    {
        var max = await db.Edificios.AsNoTracking().Select(item => (int?)item.CodigoEdificio).MaxAsync(cancellationToken);
        return (max ?? 0) + 1;
    }

    public async Task<int> GetNextCodigoApartamentoAsync(CancellationToken cancellationToken)
    {
        var max = await db.Apartamentos.AsNoTracking().Select(item => (int?)item.CodigoApartamento).MaxAsync(cancellationToken);
        return (max ?? 0) + 1;
    }

    public async Task<int> GetNextCodigoPagamentoAsync(CancellationToken cancellationToken)
    {
        var max = await db.Pagamentos.AsNoTracking().Select(item => (int?)item.CodigoPagamento).MaxAsync(cancellationToken);
        return (max ?? 0) + 1;
    }

    public async Task AddAsync<TEntity>(TEntity entity, CancellationToken cancellationToken) where TEntity : class
    {
        await db.Set<TEntity>().AddAsync(entity, cancellationToken);
        await SaveAsync(cancellationToken);
    }

    public async Task SaveAsync(CancellationToken cancellationToken) => await db.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync<TEntity>(TEntity entity, CancellationToken cancellationToken) where TEntity : class
    {
        db.Set<TEntity>().Remove(entity);
        await SaveAsync(cancellationToken);
    }
}