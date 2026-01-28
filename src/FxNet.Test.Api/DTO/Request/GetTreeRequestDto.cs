namespace FxNet.Test.Api.DTO.Request;

public sealed record GetTreeRequestDto
{
    public required string TreeName { get; init; }
}