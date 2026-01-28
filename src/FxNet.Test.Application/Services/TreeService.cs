using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models.Trees;

namespace FxNet.Test.Application.Services;

public class TreeService : ITreeService
{
    private readonly ITreeRepository _treeRepository;
    private readonly INodeRepository _nodeRepository;

    public TreeService(ITreeRepository treeRepository, INodeRepository nodeRepository)
    {
        _treeRepository = treeRepository;
        _nodeRepository = nodeRepository;
    }

    public async Task<TreeItem> GetEntireTreeAsync(TreeRequest request, CancellationToken ct)
    {
        var tree = await _treeRepository.GetTreeByNameAsync(request.TreeName, ct);

        if (tree == null)
        {
            tree = new TreeItem
            {
                Name = request.TreeName
            };

            await _treeRepository.CreateTreeAsync(tree, ct);

            return tree;
        }

        var nodes = await _nodeRepository.GetRootNodesAsync(request.TreeName, ct);

        var dict = nodes.ToDictionary(
            node => node.Id,
            node => node
        );

        foreach (var node in nodes)
        {
            if (node.ParentId.HasValue)
            {
                dict[node.ParentId.Value].Children.Add(dict[node.Id]);
            }
        }

        var roots = nodes
            .Where(x => x.ParentId == null)
            .Select(x => dict[x.Id])
            .ToList();

        return new TreeItem
        {
            Id = tree.Id,
            Name = tree.Name,
            Nodes = roots
        };
    }
}