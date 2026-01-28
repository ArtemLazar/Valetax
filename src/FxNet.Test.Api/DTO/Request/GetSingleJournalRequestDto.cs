namespace FxNet.Test.Api.DTO.Request;

public sealed record GetSingleJournalRequestDto
{
    public required long Id { get; init; }
}