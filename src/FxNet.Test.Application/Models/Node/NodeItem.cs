namespace FxNet.Test.Application.Models.Node;

public sealed class NodeItem
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public List<NodeItem> Children { get; init; } = [];

    public long? ParentId { get; init; }

    public long TreeId { get; init; }

    public required string TreeName { get; init; }
}