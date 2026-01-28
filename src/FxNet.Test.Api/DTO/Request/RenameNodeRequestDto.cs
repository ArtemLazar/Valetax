namespace FxNet.Test.Api.DTO.Request;

public sealed record RenameNodeRequestDto
{
    public required long NodeId { get; init; }

    public required string NewNodeName { get; init; }
}