using Domain.Exceptions;

namespace Domain.Modes.ClassicSets;

public sealed class ClassicSetsSettings
{
    public int DartsPerTurn { get; }
    public int ScorePerLeg { get; }
    public int LegsToWinSet { get; }
    public int SetsToWinMatch { get; }
    public bool DoubleOutEnabled { get; }
    public bool AdvantagesEnabled { get; }
    public int? SuddenDeathWinningLeg { get; }

    private static readonly int[] AllowedStartingScores = [ 201, 301, 401, 501, 601, 701, 801, 901 ];

    public ClassicSetsSettings(
        int dartsPerTurn = 3,
        int scorePerLeg = 501,
        int legsToWinSet = 3,
        int setsToWinMatch = 3,
        bool doubleOutEnabled = false,
        bool advantagesEnabled = false,
        int? suddenDeathWinningLeg = null)
    {
        if (dartsPerTurn is not 3)
            throw new InvalidGameSetupException(
                "In classic mode, the number of darts per turn must be equal to 3.");

        if (!AllowedStartingScores.Contains(scorePerLeg))
            throw new InvalidGameSetupException(
                $"Score per leg must be one of: {string.Join(", ", AllowedStartingScores)}.");

        if (setsToWinMatch is < 3 or > 7)
            throw new InvalidGameSetupException(
                "Number of sets required to win the match must be between 3 and 7 (inclusive).");

        if (legsToWinSet is < 2 or > 4)
            throw new InvalidGameSetupException(
                "Number of legs required to win a set must be between 2 and 4 (inclusive).");

        if (advantagesEnabled)
        {
            suddenDeathWinningLeg ??= legsToWinSet + 2;

            if (suddenDeathWinningLeg <= legsToWinSet)
                throw new InvalidGameSetupException(
                    "Sudden death winning leg must be greater than number of legs required to win a set.");
        }
        else
            suddenDeathWinningLeg = null;

        DartsPerTurn = dartsPerTurn;
        ScorePerLeg = scorePerLeg;
        LegsToWinSet = legsToWinSet;
        SetsToWinMatch = setsToWinMatch;
        DoubleOutEnabled = doubleOutEnabled;
        AdvantagesEnabled = advantagesEnabled;
        SuddenDeathWinningLeg = suddenDeathWinningLeg;
    }
}