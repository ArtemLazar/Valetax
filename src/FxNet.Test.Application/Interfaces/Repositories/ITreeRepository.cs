using FxNet.Test.Application.Models.Trees;

namespace FxNet.Test.Application.Interfaces.Repositories;

public interface ITreeRepository
{
    Task CreateTreeAsync(TreeItem tree, CancellationToken cancellationToken);

    Task<TreeItem?> GetTreeByNameAsync(string treeName, CancellationToken ct);
}