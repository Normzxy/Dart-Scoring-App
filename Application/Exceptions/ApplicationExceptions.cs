namespace Application.Exceptions;

public class GameNotFoundException(Guid gameId)
    : Exception($"Game {gameId} was not found.");