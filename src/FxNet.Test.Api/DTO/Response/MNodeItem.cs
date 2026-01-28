namespace FxNet.Test.Api.DTO.Response;

public class MNodeItem
{
    public long Id { get; init; }

    public required string Name { get; init; }

    public List<MNodeItem> Children { get; init; } = [];
}