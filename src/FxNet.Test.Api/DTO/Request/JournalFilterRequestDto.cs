namespace FxNet.Test.Api.DTO.Request;

public sealed record JournalFilterRequestDto(
    DateTime? From,
    DateTime? To,
    string? Search
);