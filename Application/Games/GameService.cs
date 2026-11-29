using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Application.Games;
/// <summary>
/// Use cases. Every method does the same: get (or create) the game,
/// call the domain, save, map to DTO. The rules stay in the domain.
/// </summary>
public sealed class GameService(IGameRepository repository)
{
    public async Task<GameDto> GetGameAsync(
        Guid gameId, CancellationToken ct = default)
    {
        var game = await GetOrThrowAsync(gameId, ct);
        return Mappers.ToDto(game);
    }

    public async Task<GameDto> CreateGameAsync(
        CreateGameRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Request comes from JSON, so a null list is a user error.
        var names = request.PlayerNames
                    ?? throw new InvalidGameSetupException("Player names are required.");

        var mode = GameModeFactory.Create(request.Label, request.Settings);
        var players = names.Select(name => new Player(name)).ToList();
        var game = new Game(mode, players);

        await repository.SaveAsync(game, ct);
        return Mappers.ToDto(game);
    }

    public async Task<RegisterThrowResponse> RegisterThrowAsync(
        Guid gameId, RegisterThrowRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var game = await GetOrThrowAsync(gameId, ct);
        var result = game.RegisterThrow(
            request.PlayerId,
            new ThrowData(request.Value, request.Multiplier));

        await repository.SaveAsync(game, ct);
        return new RegisterThrowResponse(result.Outcome, result.Progress, Mappers.ToDto(game));
    }

    public async Task<GameDto> UndoLastThrowAsync(Guid gameId, CancellationToken ct = default)
    {
        var game = await GetOrThrowAsync(gameId, ct);
        game.UndoLastThrow();

        await repository.SaveAsync(game, ct);
        return Mappers.ToDto(game);
    }

    // Potential problem: two parallel requests to the same game can overlap (the in-memory repository returns the same object).
    private async Task<Game> GetOrThrowAsync(Guid gameId, CancellationToken ct)
        => await repository.GetAsync(gameId, ct) ?? throw new GameNotFoundException(gameId);
}