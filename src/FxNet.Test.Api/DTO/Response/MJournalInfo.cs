namespace FxNet.Test.Api.DTO.Response;

public sealed record MJournalInfo(
    long Id,
    long EventId,
    DateTime CreatedAt
);