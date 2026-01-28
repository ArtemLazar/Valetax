using FxNet.Test.Application.Models.Node;

namespace FxNet.Test.Application.Interfaces.Repositories;

public interface INodeRepository
{
    Task<NodeItem?> GetByIdAsync(long id, CancellationToken cancellationToken, bool includeChildren = true,
        bool includeTree = true);

    Task CreateAsync(NodeItem node, CancellationToken cancellationToken);

    Task UpdateAsync(NodeItem node, CancellationToken ct);

    Task DeleteAsync(NodeItem node, CancellationToken cancellationToken);

    Task<List<NodeItem>> GetRootNodesAsync(string treeName, CancellationToken ct);

    Task<bool> ExistsWithNameAsync(string nodeName, long treeId, long? parentId, CancellationToken ct);
}