namespace FxNet.Test.Api.DTO.Response;

public sealed record MNode
{
    public long TreeId { get; init; }

    public required string TreeName { get; init; }

    public List<MNodeItem> Children { get; init; } = [];
}