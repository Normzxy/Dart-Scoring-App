using Domain.Entities;

namespace Application.Abstractions;

public interface IGameRepository
{
    Task<Game?> GetAsync(Guid id, CancellationToken ct = default);

    Task SaveAsync(Game game, CancellationToken ct = default);

    // TODO DeleteAsync (delete old game, when new game starts).
}