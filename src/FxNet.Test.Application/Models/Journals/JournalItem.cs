namespace FxNet.Test.Application.Models.Journals;

public sealed record JournalItem
{
    public long Id { get; init; }

    public long EventId { get; init; }

    public DateTime CreatedAt { get; init; }

    public required string Text { get; init; }

    public required string Parameters { get; init; }
}