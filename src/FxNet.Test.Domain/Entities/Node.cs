namespace FxNet.Test.Domain.Entities;

public class Node
{
    public long Id { get; init; }

    public string Name { get; set; } = null!;

    public long TreeId { get; init; }

    public Tree Tree { get; init; } = null!;

    public long? ParentId { get; init; }

    public Node? Parent { get; init; }

    public ICollection<Node> Children { get; init; } = new List<Node>();
}