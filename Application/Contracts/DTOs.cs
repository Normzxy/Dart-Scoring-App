using System.Text.Json.Serialization;
using Domain.Modes;
using Domain.ValueObjects;

namespace Application.Contracts;

/// <summary>
/// Score shapes differ between modes, so the DTO is polymorphic.
/// Deserialize creates proper object based on the "type" attribute.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ClassicLegsScoreDto), "classicLegs")]
[JsonDerivedType(typeof(ClassicSetsScoreDto), "classicSets")]
[JsonDerivedType(typeof(CricketScoreDto), "cricket")]
public abstract record PlayerScoreDto;

public sealed record ClassicLegsScoreDto(
    int RemainingInLeg,
    int LegsWonInMatch) : PlayerScoreDto;

public sealed record ClassicSetsScoreDto(
    int RemainingInLeg,
    int LegsWonInSet,
    int SetsWonInMatch) : PlayerScoreDto;

public sealed record CricketScoreDto(
    int Score,
    int HitsOn15,
    int HitsOn16,
    int HitsOn17,
    int HitsOn18,
    int HitsOn19,
    int HitsOn20,
    int HitsOnBull) : PlayerScoreDto;

public sealed record PlayerDto(
    Guid Id,
    string Name,
    PlayerScoreDto Score);

public sealed record GameDto(
    Guid Id,
    GameModeLabel Label,
    IReadOnlyList<PlayerDto> Players,
    Guid CurrentPlayerId,
    int DartsThrownInTurn,
    bool IsFinished,
    Guid? WinnerId,
    bool CanUndo);

public sealed record RegisterThrowResponse(
    ThrowOutcome Outcome,
    ProgressInfo Progress,
    GameDto Game);