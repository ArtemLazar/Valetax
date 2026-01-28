using FxNet.Test.Application.Models.Trees;

namespace FxNet.Test.Application.Interfaces.Services;

public interface ITreeService
{
    Task<TreeItem> GetEntireTreeAsync(TreeRequest request, CancellationToken ct);
}