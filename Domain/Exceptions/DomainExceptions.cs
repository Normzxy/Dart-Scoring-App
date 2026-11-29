namespace Domain.Exceptions;

public class DomainExceptions(string message) : Exception(message);

public class InvalidGameSetupException(string message) : DomainExceptions(message);
public class InvalidGameStateException(string message) : DomainExceptions(message);
public class InvalidThrowExceptions(string message) : DomainExceptions(message);