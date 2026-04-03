using TicTacToe.Domain.Common;
using TicTacToe.Domain.Exceptions;

namespace TicTacToe.Domain.Aggregates.GameAggregate;

/// <summary>
/// Tabuleiro 3x3 representado como array de 9 células. Imutável.
/// Posições (row-major):
///   0 | 1 | 2
///   ---------
///   3 | 4 | 5
///   ---------
///   6 | 7 | 8
/// </summary>
public sealed class Board : ValueObject
{
    public static readonly int Size = 9;

    private static readonly int[][] WinningCombinations =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8], // linhas
        [0, 3, 6], [1, 4, 7], [2, 5, 8], // colunas
        [0, 4, 8], [2, 4, 6]              // diagonais
    ];

    private readonly Cell[] _cells;

    public IReadOnlyList<Cell> Cells => _cells;

    private Board(Cell[] cells) => _cells = cells;

    public static Board Empty() =>
        new(Enumerable.Repeat(Cell.Empty, Size).ToArray());

    /// <summary>
    /// Constrói um Board a partir de uma string de 9 chars (ex: "X_O__X__O").
    /// </summary>
    public static Board FromString(string state)
    {
        if (state.Length != Size)
            throw new DomainException($"Board state must be exactly {Size} characters.");

        return new Board(state.Select(c => Cell.FromSymbol(c.ToString())).ToArray());
    }

    /// <summary>
    /// Retorna um novo Board com a jogada aplicada. Não muta o atual.
    /// </summary>
    public Board WithMove(int position, Cell cell)
    {
        if (position < 0 || position >= Size)
            throw new InvalidMoveException($"Position {position} is out of bounds (0-8).");

        if (!_cells[position].IsEmpty)
            throw new InvalidMoveException($"Position {position} is already occupied.");

        var newCells = (Cell[])_cells.Clone();
        newCells[position] = cell;
        return new Board(newCells);
    }

    public bool IsCellEmpty(int position) => _cells[position].IsEmpty;

    public bool IsFull() => _cells.All(c => !c.IsEmpty);

    /// <summary>
    /// Verifica se o símbolo dado tem uma combinação vencedora.
    /// </summary>
    public bool HasWinner(Cell cell) =>
        WinningCombinations.Any(combo =>
            _cells[combo[0]] == cell &&
            _cells[combo[1]] == cell &&
            _cells[combo[2]] == cell);

    /// <summary>
    /// Retorna as posições da combinação vencedora, ou null se não houver.
    /// </summary>
    public int[]? GetWinningCombo(Cell cell) =>
        WinningCombinations.FirstOrDefault(combo =>
            _cells[combo[0]] == cell &&
            _cells[combo[1]] == cell &&
            _cells[combo[2]] == cell);

    public override string ToString() =>
        string.Concat(_cells.Select(c => c.ToSymbol()));

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        foreach (var cell in _cells)
            yield return cell.State;
    }
}