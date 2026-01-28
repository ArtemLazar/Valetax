using FxNet.Test.Application.Models.Node;

namespace FxNet.Test.Application.Models.Trees;

public class TreeItem
{
    public long Id { get; set; }

    public required string Name { get; init; }

    public ICollection<NodeItem> Nodes { get; init; } = new List<NodeItem>();
}