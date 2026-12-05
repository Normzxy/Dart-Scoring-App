namespace Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class InvalidGameSetupException(string message) : DomainException(message);
public class InvalidGameStateException(string message) : DomainException(message);
public class InvalidThrowException(string message) : DomainException(message);