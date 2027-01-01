using Brasiliense.Api.Repositories;

namespace Brasiliense.Api.Services;

public sealed record ServiceResult<T>(T? Value = default, bool NotFound = false, bool Conflict = false, string? Error = null);
public sealed record DeleteResult(bool NotFound = false, string? Conflict = null);

public interface IEntityCrudService<TDto, in TInput>
{
    Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<TDto?> GetAsync(int id, CancellationToken cancellationToken);
    Task<ServiceResult<TDto>> CreateAsync(TInput input, CancellationToken cancellationToken);
    Task<ServiceResult<TDto>> UpdateAsync(int id, TInput input, CancellationToken cancellationToken);
    Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken);
}

public abstract class CrudService<TEntity, TDto, TInput> : IEntityCrudService<TDto, TInput>
    where TEntity : class
{
    private readonly Func<TEntity, TDto> _map;
    private readonly Func<TInput, int> _inputId;
    private readonly Func<TInput, TEntity> _create;
    private readonly Action<TEntity, TInput> _apply;
    private readonly Func<TEntity, int> _entityId;
    private readonly Func<TInput, CancellationToken, Task<string?>> _validate;
    private readonly Func<TEntity, CancellationToken, Task<string?>> _validateDelete;

    protected CrudService(
        IAppRepository repository,
        Func<TEntity, TDto> map,
        Func<TInput, int> inputId,
        Func<TInput, TEntity> create,
        Action<TEntity, TInput> apply,
        Func<TEntity, int> entityId,
        Func<TInput, CancellationToken, Task<string?>> validate,
        Func<TEntity, CancellationToken, Task<string?>> validateDelete)
    {
        Repository = repository;
        _map = map;
        _inputId = inputId;
        _create = create;
        _apply = apply;
        _entityId = entityId;
        _validate = validate;
        _validateDelete = validateDelete;
    }

    protected IAppRepository Repository { get; }

    public async Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken) =>
        (await Repository.ListAsync<TEntity>(cancellationToken)).Select(_map).ToList();

    public async Task<TDto?> GetAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await Repository.GetAsync<TEntity>(id, cancellationToken);
        return entity is null ? default : _map(entity);
    }

    public async Task<ServiceResult<TDto>> CreateAsync(TInput input, CancellationToken cancellationToken)
    {
        var error = await _validate(input, cancellationToken);
        if (error is not null) return new ServiceResult<TDto>(Error: error);
        var entity = _create(input);
        if (await Repository.ExistsAsync<TEntity>(_entityId(entity), cancellationToken)) return new ServiceResult<TDto>(Conflict: true);
        await Repository.AddAsync(entity, cancellationToken);
        return new ServiceResult<TDto>(_map(entity));
    }

    public async Task<ServiceResult<TDto>> UpdateAsync(int id, TInput input, CancellationToken cancellationToken)
    {
        var entity = await Repository.GetAsync<TEntity>(id, cancellationToken);
        if (entity is null) return new ServiceResult<TDto>(NotFound: true);
        var error = await _validate(input, cancellationToken);
        if (error is not null) return new ServiceResult<TDto>(Error: error);
        _apply(entity, input);
        await Repository.SaveAsync(cancellationToken);
        return new ServiceResult<TDto>(_map(entity));
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await Repository.GetAsync<TEntity>(id, cancellationToken);
        if (entity is null) return new DeleteResult(NotFound: true);
        var error = await _validateDelete(entity, cancellationToken);
        if (error is not null) return new DeleteResult(Conflict: error);
        await Repository.DeleteAsync(entity, cancellationToken);
        return new DeleteResult();
    }
}