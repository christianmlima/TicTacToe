using TicTacToe.Domain.Common;

namespace TicTacToe.Domain.Aggregates.GameAggregate;

public sealed class Cell : ValueObject
{
    public static readonly Cell Empty = new(CellState.Empty);
    public static readonly Cell X     = new(CellState.X);
    public static readonly Cell O     = new(CellState.O);

    public CellState State { get; }

    public bool IsEmpty => State == CellState.Empty;

    private Cell(CellState state) => State = state;

    public static Cell FromSymbol(string symbol) => symbol switch
    {
        "X" => X,
        "O" => O,
        _   => Empty
    };

    public string ToSymbol() => State switch
    {
        CellState.X => "X",
        CellState.O => "O",
        _           => "_"
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return State;
    }

    public override string ToString() => ToSymbol();
}

public enum CellState { Empty, X, O }