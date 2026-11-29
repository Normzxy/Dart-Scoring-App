using Application.Contracts;
using Domain.Entities;
using Domain.Modes;

namespace Application.Games;

/// <summary>
/// Domain -> DTO. Domain records are never returned from the API directly,
/// so the public contract does not depend on internal types.
/// </summary>
public static class Mappers
{
    public static GameDto ToDto(Game game)
    {
        var players = game.Players
            .Select(p => new PlayerDto(p.Id, p.Name, ToDto(game.GetPlayerScore(p.Id))))
            .ToList();

        return new GameDto(
            game.Id,
            game.Label,
            players,
            game.CurrentPlayerId,
            game.DartsThrownInTurn,
            game.IsGameFinished,
            game.WinnerId,
            game.CanUndo);
    }

    private static PlayerScoreDto ToDto(PlayerScore score) => score switch
    {
        ClassicLegsScore s => new ClassicLegsScoreDto(
            s.RemainingInLeg, s.LegsWonInMatch),

        ClassicSetsScore s => new ClassicSetsScoreDto(
            s.RemainingInLeg, s.LegsWonInSet, s.SetsWonInMatch),

        CricketScore s => new CricketScoreDto(
            s.Score, s.HitsOn15, s.HitsOn16, s.HitsOn17,
            s.HitsOn18, s.HitsOn19, s.HitsOn20, s.HitsOnBull),

        _ => throw new InvalidOperationException(
            $"No DTO mapping for {score.GetType().Name} score type.")
    };
}