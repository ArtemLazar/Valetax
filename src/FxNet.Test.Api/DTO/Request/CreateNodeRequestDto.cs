namespace FxNet.Test.Api.DTO.Request;

public sealed record CreateNodeRequestDto
{
    public required string TreeName { get; init; }

    public required string NodeName { get; init; }

    public long? ParentNodeId { get; init; }
}