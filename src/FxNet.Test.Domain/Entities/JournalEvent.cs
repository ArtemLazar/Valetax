namespace FxNet.Test.Domain.Entities;

public class JournalEvent
{
    public long Id { get; init; }

    public long EventId { get; init; }

    public DateTime CreatedAt { get; init; }

    public string Text { get; init; } = null!;

    public string Parameters { get; init; } = null!;
}