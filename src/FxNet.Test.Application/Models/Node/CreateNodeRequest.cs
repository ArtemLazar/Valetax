namespace FxNet.Test.Application.Models.Node;

public sealed record CreateNodeRequest
{
    public required string TreeName { get; init; }

    public required string NodeName { get; init; }

    public long? ParentNodeId { get; init; }
}