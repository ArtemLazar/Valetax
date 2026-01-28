using FxNet.Test.Application.Models.Node;

namespace FxNet.Test.Application.Interfaces.Services;

public interface INodeService
{
    Task CreateNodeAsync(CreateNodeRequest query, CancellationToken ct);

    Task DeleteNodeAsync(DeleteNodeRequest query, CancellationToken ct);

    Task RenameNodeAsync(RenameNodeRequest query, CancellationToken ct);
}