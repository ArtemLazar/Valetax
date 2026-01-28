namespace FxNet.Test.Domain.Entities;

public class Tree
{
    public long Id { get; init; }

    public required string Name { get; init; }

    public ICollection<Node> Nodes { get; init; } = new List<Node>();
}