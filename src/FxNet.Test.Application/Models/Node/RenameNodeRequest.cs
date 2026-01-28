namespace FxNet.Test.Application.Models.Node;

public sealed record RenameNodeRequest
{
    public required long NodeId { get; init; }

    public required string NewNodeName { get; init; }
}