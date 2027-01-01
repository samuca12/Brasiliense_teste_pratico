using Brasiliense.Api.Api.DTOs;

namespace Brasiliense.Api.Repositories;

public interface IRankingRepository
{
    Task<IReadOnlyList<RankingCondominioDto>> ObterAsync(DateTime dataInicio, DateTime dataTermino, CancellationToken cancellationToken);
}