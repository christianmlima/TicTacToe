namespace TicTacToe.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class GameNotFoundException(Guid gameId) : DomainException($"Game '{gameId}' was not found.");

public class PlayerNotFoundException(Guid playerId) : DomainException($"Player '{playerId}' was not found.");

public class InvalidMoveException(string reason) : DomainException($"Invalid move: {reason}");

public class NotYourTurnException(Guid playerId) : DomainException($"It is not player '{playerId}' turn.");

public class GameNotInProgressException(Guid gameId) : DomainException($"Game '{gameId}' is not in progress.");

public class GameAlreadyHasPlayerException(Guid gameId) : DomainException($"Game '{gameId}' already has two players.");