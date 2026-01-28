namespace FxNet.Test.Application.Models;

public sealed record RangeResult<T>
{
    public int Skip { get; init; }

    public int Count { get; init; }

    public IReadOnlyList<T> Items { get; init; } = [];
}