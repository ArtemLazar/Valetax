namespace FxNet.Test.Application.Models.Journals;

public sealed record JournalFilter(
    DateTime? From,
    DateTime? To,
    string? Search
);