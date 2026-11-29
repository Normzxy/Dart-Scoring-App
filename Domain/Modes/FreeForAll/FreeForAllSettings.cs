using Domain.Exceptions;

namespace Domain.Modes.FreeForAll;

public class FreeForAllSettings
{
    public int DartsPerTurn { get; }
    public int ScorePerLeg { get; }
    public int LegsToWinMatch { get; }
    public bool DoubleOutEnabled { get; }

    private static readonly int[] AllowedStartingScores = [ 101, 201, 301, 401, 501, 601, 701, 801, 901 ];

    public FreeForAllSettings(
        int dartsPerTurn = 3,
        int scorePerLeg = 501,
        int legsToWinMatch = 3,
        bool doubleOutEnabled = false)
    {
        if (dartsPerTurn is < 1 or > 3)
            throw new InvalidGameSetupException(
                "In the selected mode, the number of darts per turn must be between 1 and 3.");

        if (!AllowedStartingScores.Contains(scorePerLeg))
            throw new InvalidGameSetupException(
                $"Score per leg must be one of: {string.Join(", ", AllowedStartingScores)}.");

        if (legsToWinMatch is < 1 or > 18)
            throw new InvalidGameSetupException(
                "Number of legs required to win a match must be between 1 and 18 (inclusive).");

        DartsPerTurn = dartsPerTurn;
        ScorePerLeg = scorePerLeg;
        LegsToWinMatch = legsToWinMatch;
        DoubleOutEnabled = doubleOutEnabled;
    }
}