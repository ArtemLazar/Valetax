namespace FxNet.Test.Api.DTO.Response;

public sealed record MJournal(
    long Id,
    long EventId,
    DateTime CreatedAt,
    string Text
);