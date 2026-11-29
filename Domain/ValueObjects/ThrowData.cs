using Domain.Exceptions;

namespace Domain.ValueObjects;

/// <summary>
/// Raw numerical data of the single throw with certain restrictions.
/// </summary>
public sealed record ThrowData
{
    public int Value { get; }
    public int Multiplier { get; }
    public int Score => Value * Multiplier;

    public ThrowData(int value, int multiplier)
    {
        if (multiplier is < 1 or > 3)
        {
            throw new InvalidThrowExceptions(
                "Multiplier must be 1, 2 or 3.");
        }

        switch (value)
        {
            case < 0 or > 20 when value != 25:
                throw new InvalidThrowExceptions(
                    "Value must be either from 0 to 20 or 25.");
            case 25 when multiplier is not (1 or 2):
                throw new InvalidThrowExceptions(
                    "Invalid bull multiplier.");
        }
        
        Value = value;
        Multiplier = multiplier;
    }
}