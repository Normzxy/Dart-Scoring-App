using System.Collections.Concurrent;
using Application.Abstractions;
using Domain.Entities;

namespace Infrastructure.Persistence;

/// <summary>
/// Keeps games in memory for the lifetime of the application.
/// </summary>
public sealed class InMemoryGameRepository : IGameRepository
{
    // Concurrent, because the web server handles requests on many threads.
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Task<Game?> GetAsync(Guid id, CancellationToken ct = default)
    {
        _games.TryGetValue(id, out var game);
        return Task.FromResult(game);
    }

    public Task SaveAsync(Game game, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(game);

        // The stored object is the same instance that Application modifies,
        // so for the in-memory version "save" only registers it under its ID.
        _games[game.Id] = game;
        return Task.CompletedTask;
    }
}