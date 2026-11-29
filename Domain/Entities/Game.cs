using Domain.Exceptions;
using Domain.Interfaces;
using Domain.Modes;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// Aggregate root representing the overall state of a game.
/// Stores the current game state and the history of the match, without any mode-specific rules.
/// </summary>
public class Game
{
    // Doesn't change in case of rollback.
    private readonly IGameMode _gameMode;
    private readonly List<Player> _players = [];

    // May change in case of rollback.
    private readonly Dictionary<Guid, PlayerScore> _scoreStates = new();
    private readonly List<Throw> _history = [];
    private int _currentPlayerIdx;
    private int _legStartingPlayerIdx;
    private int _setStartingPlayerIdx;
    private PlayerScore? _turnSnapshot;

    // Rollback mechanism
    private readonly Stack<GameSnapshot> _undoStack = new();

    public Game(IGameMode gameMode, List<Player> players)
    {
        _gameMode = gameMode ?? throw new ArgumentNullException(nameof(gameMode));
        ArgumentNullException.ThrowIfNull(players);
        _players.AddRange(players);
        _gameMode.ValidatePlayers(_players);

        foreach (var player in _players)
            _scoreStates[player.Id] = _gameMode.CreateInitialScore(player.Id);
    }

    public Guid Id { get; } = Guid.NewGuid(); // Game ID
    public GameModeLabel Label => _gameMode.Label;

    // Views of collections
    public IReadOnlyList<Player> Players => _players.AsReadOnly();
    public IReadOnlyDictionary<Guid, PlayerScore> ScoreStates => _scoreStates;
    public IReadOnlyList<Throw> History => _history.AsReadOnly();

    // Simple state values
    public int DartsThrownInTurn { get; private set; }
    public bool IsGameFinished { get; private set; }
    public Guid? WinnerId { get; private set; }

    // Derived from private
    public Guid CurrentPlayerId => _players[_currentPlayerIdx].Id;
    public bool CanUndo => _undoStack.Count > 0;

    // Public methods
    public PlayerScore GetPlayerScore(Guid playerId) =>
        _scoreStates.TryGetValue(playerId, out var state)
            ? state
            : throw new KeyNotFoundException($"Player with the ID = {playerId} doesn't exist.");

    public IReadOnlyDictionary<Guid, PlayerScore> GetAllPlayerStates()
        => _scoreStates;

    public ThrowEvaluationResult RegisterThrow(Guid playerId, ThrowData throwData)
    {
        if (IsGameFinished)
            throw new InvalidGameStateException("Game already finished.");

        if (playerId != CurrentPlayerId)
            throw new InvalidGameStateException("Not this player's turn.");

        ArgumentNullException.ThrowIfNull(throwData);

        _undoStack.Push(CreateSnapshot());

        // Scores snapshot before editing.
        if (DartsThrownInTurn == 0)
            _turnSnapshot= _scoreStates[playerId];

        // Save throw data with additional identifiers.
        var @throw = new Throw(playerId, throwData);
        _history.Add(@throw);

        // Score evaluation for a specific game mode, based on a throw info.
        var throwEvaluation = _gameMode.EvaluateThrow(
            playerId,
            throwData,
            _scoreStates);

        // Update other player's score if needed.
        if (throwEvaluation.OtherUpdatedScores != null)
            foreach (var kv in throwEvaluation.OtherUpdatedScores)
                _scoreStates[kv.Key] = kv.Value;

        // Game state update for latest throw.
        switch (throwEvaluation.Outcome)
        {
            case ThrowOutcome.Bust:
                _scoreStates[playerId] = _turnSnapshot ?? throw new InvalidOperationException("Turn snapshot missing during bust.");
                EndTurn();
                return throwEvaluation;

            case ThrowOutcome.Win:
                _scoreStates[playerId] = throwEvaluation.UpdatedScore!;
                IsGameFinished = true;
                WinnerId = playerId;
                return throwEvaluation;

            case ThrowOutcome.Continue:
                _scoreStates[playerId] = throwEvaluation.UpdatedScore!;
                DartsThrownInTurn++;

                switch (throwEvaluation.Progress)
                {
                    case ProgressInfo.LegWon:
                        EndLeg();
                        return throwEvaluation;

                    case ProgressInfo.SetWon:
                        EndSet();
                        return throwEvaluation;

                    case ProgressInfo.None:
                        break;

                    default:
                        throw new InvalidOperationException("Unsupported ProgressInfo.");
                }

                if (DartsThrownInTurn >= _gameMode.DartsPerTurn)
                    EndTurn();

                return throwEvaluation;

            default:
                throw new InvalidOperationException("Unsupported ThrowOutcome.");
        }
    }

    public void UndoLastThrow()
    {
        if (!CanUndo)
            throw new InvalidGameStateException("Nothing to undo.");

        var snapshot = _undoStack.Pop();

        _scoreStates.Clear();
        foreach (var kv in snapshot.Scores)
            _scoreStates[kv.Key] = kv.Value;

        _legStartingPlayerIdx = snapshot.LegStartingPlayerIdx;
        _setStartingPlayerIdx = snapshot.SetStartingPlayerIdx;
        _currentPlayerIdx = snapshot.CurrentPlayerIdx;
        DartsThrownInTurn = snapshot.DartsThrown;
        _turnSnapshot = snapshot.TurnSnapshot;
        IsGameFinished = snapshot.IsGameFinished;
        WinnerId = snapshot.WinnerId;

        _history.RemoveAt(_history.Count - 1);
    }

    // Private methods
    private void EndTurn()
    {
        _currentPlayerIdx = (_currentPlayerIdx + 1) % _players.Count;
        DartsThrownInTurn = 0;
        _turnSnapshot = null;
    }

    private void EndLeg()
    {
        _legStartingPlayerIdx = (_legStartingPlayerIdx + 1) % _players.Count;
        _currentPlayerIdx = _legStartingPlayerIdx;
        DartsThrownInTurn = 0;
        _turnSnapshot = null;
    }

    private void EndSet()
    {
        _setStartingPlayerIdx = (_setStartingPlayerIdx + 1) % _players.Count;
        _legStartingPlayerIdx = _setStartingPlayerIdx;
        _currentPlayerIdx = _legStartingPlayerIdx;
        DartsThrownInTurn = 0;
        _turnSnapshot = null;
    }

    private GameSnapshot CreateSnapshot() => new(
        new Dictionary<Guid, PlayerScore>(_scoreStates),
        _legStartingPlayerIdx,
        _setStartingPlayerIdx,
        _currentPlayerIdx,
        DartsThrownInTurn,
        _turnSnapshot,
        IsGameFinished,
        WinnerId);

    // Inner objects
    private sealed record GameSnapshot(
        Dictionary<Guid, PlayerScore> Scores,
        int LegStartingPlayerIdx,
        int SetStartingPlayerIdx,
        int CurrentPlayerIdx,
        int DartsThrown,
        PlayerScore? TurnSnapshot,
        bool IsGameFinished,
        Guid? WinnerId);
}