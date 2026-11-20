namespace Domain.ValueObjects;
using Exceptions;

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
            throw new InvalidThrowException("Multiplier must be 1, 2 or 3.");
        }

        switch (value)
        {
            case < 0 or > 20 when value != 25:
                throw new InvalidThrowException("Value must be either from 0 to 20 or 25.");
            case 25 when multiplier is not (1 or 2):
                throw new InvalidThrowException("Invalid bull multiplier.");
            case 0 when multiplier is not 1:
                throw new InvalidThrowException("A miss must have multiplier of 1.");
        }
        
        Value = value;
        Multiplier = multiplier;
    }
}