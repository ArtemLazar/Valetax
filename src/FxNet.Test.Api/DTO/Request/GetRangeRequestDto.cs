namespace FxNet.Test.Api.DTO.Request;

public sealed record GetRangeRequestDto
{
    public required int Skip { get; init; }

    public required int Take { get; init; }
}