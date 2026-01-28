namespace FxNet.Test.Api.DTO.Request;

public sealed record RememberMeRequestDto
{
    public required string Code { get; init; }
}