using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models.Node;
using FxNet.Test.Application.Models.Trees;
using FxNet.Test.Domain.Exceptions;

namespace FxNet.Test.Application.Services;

public class NodeService : INodeService
{
    private readonly INodeRepository _nodeRepository;
    private readonly ITreeRepository _treeRepository;

    public NodeService(INodeRepository nodeRepository, ITreeRepository treeRepository)
    {
        _nodeRepository = nodeRepository;
        _treeRepository = treeRepository;
    }

    public async Task CreateNodeAsync(CreateNodeRequest query, CancellationToken ct)
    {
        NodeItem? parent = null;
        TreeItem? tree;
        var skipUniquenessCheck = false;

        if (query.ParentNodeId.HasValue)
        {
            parent = await _nodeRepository.GetByIdAsync(query.ParentNodeId.Value, ct);

            if (parent == null)
            {
                throw new SecureException("Parent node not found");
            }

            if (!string.Equals(parent.TreeName, query.TreeName, StringComparison.Ordinal))
            {
                throw new SecureException("Parent node belongs to another tree");
            }

            tree = await _treeRepository.GetTreeByNameAsync(query.TreeName, ct)
                   ?? throw new SecureException("Tree not found");
        }
        else
        {
            tree = await _treeRepository.GetTreeByNameAsync(query.TreeName, ct);

            if (tree == null)
            {
                tree = new TreeItem
                {
                    Name = query.TreeName
                };

                await _treeRepository.CreateTreeAsync(tree, ct);

                skipUniquenessCheck = true;
            }
        }

        if (!skipUniquenessCheck)
        {
            var isUnique = await IsNameUniqueAmongSiblingsAsync(
                query.NodeName,
                tree.Id,
                query.ParentNodeId,
                ct);

            if (!isUnique)
            {
                throw new SecureException("Node name must be unique among siblings");
            }
        }

        var node = new NodeItem
        {
            Name = query.NodeName,
            ParentId = parent?.Id,
            TreeId = tree.Id,
            TreeName = tree.Name
        };

        await _nodeRepository.CreateAsync(node, ct);
    }

    public async Task DeleteNodeAsync(DeleteNodeRequest query, CancellationToken ct)
    {
        var node = await _nodeRepository.GetByIdAsync(query.NodeId, ct, false, false);

        if (node == null)
        {
            throw new SecureException("Node not found");
        }

        await _nodeRepository.DeleteAsync(node, ct);
    }

    public async Task RenameNodeAsync(RenameNodeRequest query, CancellationToken ct)
    {
        var node = await _nodeRepository.GetByIdAsync(query.NodeId, ct, false);

        if (node == null)
        {
            throw new SecureException("Node not found");
        }

        var isUnique = await IsNameUniqueAmongSiblingsAsync(query.NewNodeName, node.TreeId, node.ParentId, ct);

        if (!isUnique)
        {
            throw new SecureException("A new name of the node must be unique across all siblings");
        }

        node.Name = query.NewNodeName;

        await _nodeRepository.UpdateAsync(node, ct);
    }

    private async Task<bool> IsNameUniqueAmongSiblingsAsync(string nodeName, long treeId, long? parentId,
        CancellationToken ct)
    {
        return !await _nodeRepository.ExistsWithNameAsync(nodeName, treeId, parentId, ct);
    }
}