namespace FxNet.Test.Api.DTO.Request;

public sealed record DeleteNodeRequestDto
{
    public required long NodeId { get; init; }
}