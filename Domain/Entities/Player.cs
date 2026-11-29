using Domain.Exceptions;

namespace Domain.Entities;

/// <summary>
/// Basic player information.
/// </summary>
public class Player
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }

    public Player(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidGameSetupException(
                "Player name cannot be empty.");

        Name = name.Trim();
    }
}