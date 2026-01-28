namespace FxNet.Test.Api.DTO;

public sealed record RangeResultDto<T>(
    int Skip,
    int Count,
    IReadOnlyList<T> Items
);