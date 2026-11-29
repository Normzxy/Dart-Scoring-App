using Domain.Modes;

namespace Application.Contracts;

/// <summary>
/// One flat set of optional settings for all modes.
/// Every mode reads only its own fields, the rest is ignored.
/// </summary>
public sealed record GameSettingsRequest(
    int? DartsPerTurn = null,
    int? ScorePerLeg = null,
    int? LegsToWinMatch = null,
    int? LegsToWinSet = null,
    int? SetsToWinMatch = null,
    bool? DoubleOutEnabled = null,
    bool? AdvantagesEnabled = null,
    int? SuddenDeathWinningLeg = null,
    int? HitsToCloseSector = null,
    bool? CountMultipliers = null);

public sealed record CreateGameRequest(
    GameModeLabel Label,
    IReadOnlyList<string> PlayerNames,
    GameSettingsRequest? Settings = null);

public sealed record RegisterThrowRequest(
    Guid PlayerId,
    int Value,
    int Multiplier);
    
// Undoing a throw is also a request, but there's no need of creating body object.
// The game ID from the route is sufficient.