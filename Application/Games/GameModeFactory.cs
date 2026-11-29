using Application.Contracts;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Modes;
using Domain.Modes.ClassicCricket;
using Domain.Modes.ClassicLegs;
using Domain.Modes.ClassicSets;
using Domain.Modes.CutThroatCricket;
using Domain.Modes.FreeForAll;

namespace Application.Games;

/// <summary>
/// Builds a game mode based on a label and optional settings.
/// Default settings are taken from the domain.
/// </summary>
public static class GameModeFactory
{
    public static IGameMode Create(GameModeLabel label, GameSettingsRequest? requested)
        => label switch
    {
        GameModeLabel.ClassicSets => CreateClassicSets(requested),
        GameModeLabel.ClassicLegs => CreateClassicLegs(requested),
        GameModeLabel.ClassicCricket => CreateClassicCricket(requested),
        GameModeLabel.CutThroatCricket => CreateCutThroatCricket(requested),
        GameModeLabel.FreeForAll => CreateFreeForAll(requested),
        _ => throw new InvalidGameSetupException($"Unsupported game mode: {label}.")
    };

    private static ClassicLegs CreateClassicLegs(GameSettingsRequest? requested)
    {
        var defaults = new ClassicLegsSettings();
        return new ClassicLegs(new ClassicLegsSettings(
            dartsPerTurn: requested?.DartsPerTurn ?? defaults.DartsPerTurn,
            scorePerLeg: requested?.ScorePerLeg ?? defaults.ScorePerLeg,
            legsToWinMatch: requested?.LegsToWinMatch ?? defaults.LegsToWinMatch,
            doubleOutEnabled: requested?.DoubleOutEnabled ?? defaults.DoubleOutEnabled,
            advantagesEnabled: requested?.AdvantagesEnabled ?? defaults.AdvantagesEnabled,
            suddenDeathWinningLeg: requested?.SuddenDeathWinningLeg));
    }

    private static ClassicSets CreateClassicSets(GameSettingsRequest? requested)
    {
        var defaults = new ClassicSetsSettings();
        return new ClassicSets(new ClassicSetsSettings(
            dartsPerTurn: requested?.DartsPerTurn ?? defaults.DartsPerTurn,
            scorePerLeg: requested?.ScorePerLeg ?? defaults.ScorePerLeg,
            legsToWinSet: requested?.LegsToWinSet ?? defaults.LegsToWinSet,
            setsToWinMatch: requested?.SetsToWinMatch ?? defaults.SetsToWinMatch,
            doubleOutEnabled: requested?.DoubleOutEnabled ?? defaults.DoubleOutEnabled,
            advantagesEnabled: requested?.AdvantagesEnabled ?? defaults.AdvantagesEnabled,
            suddenDeathWinningLeg: requested?.SuddenDeathWinningLeg));
    }

    private static ClassicCricket CreateClassicCricket(GameSettingsRequest? requested)
    {
        var defaults = new ClassicCricketSettings();
        return new ClassicCricket(new ClassicCricketSettings(
            dartsPerTurn: requested?.DartsPerTurn ?? defaults.DartsPerTurn,
            hitsToCloseSector: requested?.HitsToCloseSector ?? defaults.HitsToCloseSector,
            countMultipliers: requested?.CountMultipliers ?? defaults.CountMultipliers));
    }

    private static CutThroatCricket CreateCutThroatCricket(GameSettingsRequest? requested)
    {
        var defaults = new CutThroatCricketSettings();
        return new CutThroatCricket(new CutThroatCricketSettings(
            dartsPerTurn: requested?.DartsPerTurn ?? defaults.DartsPerTurn,
            hitsToCloseSector: requested?.HitsToCloseSector ?? defaults.HitsToCloseSector,
            countMultipliers: requested?.CountMultipliers ?? defaults.CountMultipliers));
    }

    private static FreeForAll CreateFreeForAll(GameSettingsRequest? requested)
    {
        var defaults = new FreeForAllSettings();
        return new FreeForAll(new FreeForAllSettings(
            dartsPerTurn: requested?.DartsPerTurn ?? defaults.DartsPerTurn,
            scorePerLeg: requested?.ScorePerLeg ?? defaults.ScorePerLeg,
            legsToWinMatch: requested?.LegsToWinMatch ?? defaults.LegsToWinMatch,
            doubleOutEnabled: requested?.DoubleOutEnabled ?? defaults.DoubleOutEnabled));
    }
}