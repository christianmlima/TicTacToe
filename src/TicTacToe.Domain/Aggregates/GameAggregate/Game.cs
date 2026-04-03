using TicTacToe.Domain.Aggregates.GameAggregate.Events;
using TicTacToe.Domain.Common;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Aggregates.GameAggregate;

public class Game : AggregateRoot
{
    public Guid Player1Id { get; private set; }
    public Guid? Player2Id { get; private set; }
    public Guid? WinnerId { get; private set; }
    public bool IsDraw { get; private set; }
    public GameStatus Status { get; private set; }
    public Board Board { get; private set; } = Board.Empty();
    public Cell CurrentTurnSymbol { get; private set; } = Cell.X; // X sempre começa
    public int[]? WinningCombo { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }

    private readonly List<GameMove> _moves = [];
    public IReadOnlyList<GameMove> Moves => _moves.AsReadOnly();

    // ── Factory ────────────────────────────────────────────────────────────────

    private Game(Guid id, Guid player1Id, DateTime createdAt) : base(id)
    {
        Player1Id = player1Id;
        Status    = GameStatus.WaitingForPlayer;
        CreatedAt = createdAt;
    }

    public static Game Create(Guid player1Id)
    {
        var game = new Game(Guid.NewGuid(), player1Id, DateTime.UtcNow);
        game.AddDomainEvent(new GameCreatedEvent(game.Id, player1Id));
        return game;
    }

    // ── Comportamentos ─────────────────────────────────────────────────────────

    /// <summary>
    /// Player 2 entra na partida. Transiciona para InProgress.
    /// </summary>
    public void Join(Guid player2Id)
    {
        if (Status != GameStatus.WaitingForPlayer)
            throw new GameAlreadyHasPlayerException(Id);

        if (player2Id == Player1Id)
            throw new InvalidMoveException("Player 2 must be different from Player 1.");

        Player2Id = player2Id;
        Status    = GameStatus.InProgress;

        AddDomainEvent(new PlayerJoinedEvent(Id, player2Id));
    }

    /// <summary>
    /// Realiza uma jogada. Valida turno, posição e aplica ao tabuleiro.
    /// Emite MoveMadeEvent e, se a partida acabar, GameFinishedEvent.
    /// </summary>
    public void MakeMove(int position, Guid playerId)
    {
        EnsureInProgress();
        EnsureIsPlayerTurn(playerId);

        var symbol = CurrentTurnSymbol;

        Board = Board.WithMove(position, symbol); // lança InvalidMoveException se inválido

        var moveNumber = _moves.Count + 1;
        var move = GameMove.Create(Id, playerId, position, moveNumber, symbol, Board);
        _moves.Add(move);

        AddDomainEvent(new MoveMadeEvent(Id, playerId, position, moveNumber, symbol, Board));

        if (Board.HasWinner(symbol))
        {
            Finish(winnerId: playerId, isDraw: false, Board.GetWinningCombo(symbol));
        }
        else if (Board.IsFull())
        {
            Finish(winnerId: null, isDraw: true, winningCombo: null);
        }
        else
        {
            SwitchTurn();
        }
    }

    // ── Privados ───────────────────────────────────────────────────────────────

    private void Finish(Guid? winnerId, bool isDraw, int[]? winningCombo)
    {
        WinnerId     = winnerId;
        IsDraw       = isDraw;
        WinningCombo = winningCombo;
        Status       = GameStatus.Finished;
        FinishedAt   = DateTime.UtcNow;

        AddDomainEvent(new GameFinishedEvent(Id, WinnerId, IsDraw, WinningCombo));
    }

    private void SwitchTurn() =>
        CurrentTurnSymbol = CurrentTurnSymbol == Cell.X ? Cell.O : Cell.X;

    private void EnsureInProgress()
    {
        if (Status != GameStatus.InProgress)
            throw new GameNotInProgressException(Id);
    }

    private void EnsureIsPlayerTurn(Guid playerId)
    {
        var expectedPlayer = CurrentTurnSymbol == Cell.X ? Player1Id : Player2Id;
        if (playerId != expectedPlayer)
            throw new NotYourTurnException(playerId);
    }

    // ── Construtor para EF Core ────────────────────────────────────────────────
    private Game() : base(Guid.Empty) { }
}