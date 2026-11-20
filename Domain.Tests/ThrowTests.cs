using Domain.Entities;
using Domain.Exceptions;
using Domain.Modes;
using Domain.Modes.ClassicCricket;
using Domain.Modes.ClassicSets;
using Domain.ValueObjects;

namespace Domain.Tests;

public class ValueTest
{
    [Fact]
    public void Miss_with_multiplier_one_is_valid()
    {
        var miss = new ThrowData(0, 1);
        Assert.Equal(0, miss.Score);
    }

    [Theory]
    [InlineData(0, 2)]   // value = 0, multiplier = 2
    [InlineData(0, 3)]   // value = 0, multiplier = 3
    public void Miss_with_multiplier_other_than_one_is_invalid(int value, int multiplier)
    {
        Assert.Throws<InvalidThrowException>(() => new ThrowData(value, multiplier));
    }
}

public class UndoThrowTests
{
    private static (Game game, Player p1, Player p2)
        SetupForSets(
            int scorePerLeg = 201,
            int legsToWinSet = 2,
            int setsToWinMatch = 3)
    {
        var settings = new ClassicSetsSettings(
            scorePerLeg: scorePerLeg,
            legsToWinSet: legsToWinSet,
            setsToWinMatch: setsToWinMatch);

        var p1 = new Player("P_1");
        var p2 = new Player("P_2");
        var game = new Game(new ClassicSets(settings), [p1, p2]);

        return (game, p1, p2);
    }
    
    private static ClassicSetsScore ClassicSetsScore(Game game, Player player)
        => Assert.IsType<ClassicSetsScore>(game.ScoreStates[player.Id]);

    private static (Game game, Player p1, Player p2)
        SetupForCricket(
            int dartsPerTurn = 3,
            int hitsToCloseSector = 3,
            bool countMultipliers = true)
    {
        var settings = new ClassicCricketSettings(
            dartsPerTurn: dartsPerTurn,
            hitsToCloseSector: hitsToCloseSector,
            countMultipliers: countMultipliers);

        var p1 = new Player("P_1");
        var p2 = new Player("P_2");
        var game = new Game(new ClassicCricket(settings), [p1, p2]);

        return (game, p1, p2);
    }

    private static CricketScore CricketScore(Game game, Player player)
        => Assert.IsType<CricketScore>(game.ScoreStates[player.Id]);

    private static void ThrowDarts(
        Game game, Player player, params (int value, int multiplier)[] darts)
    {
        foreach (var (value, multiplier) in darts)
            game.RegisterThrow(player.Id, new ThrowData(value, multiplier));
    }

    [Fact]
    public void Undo_on_new_game_is_not_possible()
    {
        var (game, _, _) = SetupForSets();

        Assert.False(game.CanUndo);
        Assert.Throws<InvalidGameStateException>(() => game.UndoLastThrow());
    }

    [Fact]
    public void Undo_regular_throw_restores_score_and_history()
    {
        var (game, p1, _) = SetupForSets();

        ThrowDarts(game, p1, (20, 3));
        Assert.Equal(141, ClassicSetsScore(game, p1).RemainingInLeg);

        game.UndoLastThrow();
        
        Assert.Equal(p1.Id, game.CurrentPlayerId);
        Assert.Equal(0, game.DartsThrownInTurn);
        Assert.Equal(201, ClassicSetsScore(game, p1).RemainingInLeg);
        Assert.Empty(game.History);
        Assert.False(game.CanUndo);
    }

    [Fact]
    public void Undo_third_dart_returns_turn_to_previous_player()
    {
        var (game, p1, p2) = SetupForSets();

        ThrowDarts(game, p1,
            (20, 3), (20, 3), (20, 3)); // 201 -> 21

        Assert.Equal(p2.Id, game.CurrentPlayerId);

        game.UndoLastThrow(); // 21 -> 81

        Assert.Equal(p1.Id, game.CurrentPlayerId);
        Assert.Equal(2, game.DartsThrownInTurn);

        Assert.Equal(81, ClassicSetsScore(game, p1).RemainingInLeg);

        Assert.Equal(2, game.History.Count);
    }

    [Fact]
    public void Undo_bust_restores_state_and_turn_start_score()
    {
        var (game, p1, p2) = SetupForSets();

        ThrowDarts(game, p1, 
            (20, 3), (20, 3), (20, 3)); // 201 -> 21

        ThrowDarts(game, p2,
            (1, 1), (1, 1), (1, 1));

        ThrowDarts(game, p1,
            (1, 1), (20, 3)); // Bust

        Assert.Equal(p2.Id, game.CurrentPlayerId);

        Assert.Equal(21, ClassicSetsScore(game, p1).RemainingInLeg);

        game.UndoLastThrow();

        Assert.Equal(p1.Id, game.CurrentPlayerId);
        Assert.Equal(1, game.DartsThrownInTurn);

        Assert.Equal(20, ClassicSetsScore(game, p1).RemainingInLeg);

        // Bust again. Check if whole score returns to proper state.
        ThrowDarts(game, p1, (20, 3));

        Assert.Equal(p2.Id, game.CurrentPlayerId);

        Assert.Equal(21, ClassicSetsScore(game, p1).RemainingInLeg);
    }

    [Fact]
    public void Undo_leg_winning_throw_restores_both_players_and_starting_player()
    {
        var (game, p1, p2) = SetupForSets();

        ThrowDarts(game, p1, 
            (20, 3), (20, 3), (20, 3)); // 201 -> 21

        ThrowDarts(game, p2, 
            (1, 1), (1, 1), (1, 1)); // 201 -> 198

        ThrowDarts(game, p1, (7, 3)); // 21 -> 0, leg won (no double-out)

        Assert.Equal(p2.Id, game.CurrentPlayerId);

        Assert.Equal(201, ClassicSetsScore(game, p1).RemainingInLeg);
        Assert.Equal(1, ClassicSetsScore(game, p1).LegsWonInSet);
        
        Assert.Equal(201, ClassicSetsScore(game, p2).RemainingInLeg);

        game.UndoLastThrow();

        Assert.Equal(p1.Id, game.CurrentPlayerId);
        Assert.Equal(0, game.DartsThrownInTurn);

        Assert.Equal(0, ClassicSetsScore(game, p1).LegsWonInSet);
        Assert.Equal(21, ClassicSetsScore(game, p1).RemainingInLeg);

        Assert.Equal(198, ClassicSetsScore(game, p2).RemainingInLeg);

        // P_1 wins leg again, go back to P_2.
        ThrowDarts(game, p1, (7, 3));
        Assert.Equal(p2.Id, game.CurrentPlayerId);
    }

    [Fact]
    public void Undo_winning_throw_reopens_the_game()
    {
        var (game, p1, p2) = SetupForCricket();

        ThrowDarts(game, p1,
            (20, 3), (19, 3), (18, 3));

        ThrowDarts(game, p2,
            (5, 1), (5, 1), (5, 1));

        ThrowDarts(game, p1,
            (17, 3), (16, 3), (15, 3));

        ThrowDarts(game, p2,
            (5, 1), (5, 1), (5, 1));

        ThrowDarts(game, p1,
            (25, 2), (25, 1));

        Assert.True(game.IsGameFinished);
        Assert.Equal(p1.Id, game.WinnerId);

        game.UndoLastThrow();

        Assert.False(game.IsGameFinished);
        Assert.Null(game.WinnerId);
        Assert.Equal(1, game.DartsThrownInTurn);
        Assert.Equal(2, CricketScore(game, p1).HitsOnBull);
        Assert.Equal(p1.Id, game.CurrentPlayerId);

        // P_1 wins again, go back to P_2.
        ThrowDarts(game, p1, (25, 1));
        Assert.True(game.IsGameFinished);
        Assert.Equal(p1.Id, game.WinnerId);
    }

    [Fact]
    public void Undo_several_throws()
    {
        var (game, p1, p2) = SetupForSets();

        ThrowDarts(game, p1,
            (20, 3), (19, 1));

        var p1Checkpoint = ClassicSetsScore(game, p1);
        var p2Checkpoint = ClassicSetsScore(game, p2);

        ThrowDarts(game, p1,
            (5, 2)); // +2

        ThrowDarts(game, p2,
            (20, 1), (20, 1), (20, 1)); // +3

        ThrowDarts(game, p1,
            (1, 1), (1, 1)); // +2

        // + 7 in total
        for (var i = 0; i < 6; i++)
            game.UndoLastThrow();

        // Records have value equality, so this compares every field.
        Assert.Equal(p1Checkpoint, ClassicSetsScore(game, p1));
        Assert.Equal(p2Checkpoint, ClassicSetsScore(game, p2));
        Assert.Equal(p1.Id, game.CurrentPlayerId);
        Assert.Equal(2, game.DartsThrownInTurn);
        Assert.Equal(2, game.History.Count);
        Assert.True(game.CanUndo);
    }
}