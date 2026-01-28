using AutoMapper;
using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Models.Trees;
using FxNet.Test.Domain.Entities;
using FxNet.Test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FxNet.Test.Infrastructure.Repositories;

public class TreeRepository : ITreeRepository
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public TreeRepository(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task CreateTreeAsync(TreeItem tree, CancellationToken ct)
    {
        var entity = _mapper.Map<Tree>(tree);

        await _dbContext.Trees.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        tree.Id = entity.Id;
    }

    public async Task<TreeItem?> GetTreeByNameAsync(string treeName, CancellationToken ct)
    {
        var entity =  await _dbContext.Trees
            .AsNoTracking()
            .FirstOrDefaultAsync(node => node.Name == treeName, ct);

        return entity == null ? null : _mapper.Map<TreeItem>(entity);
    }
}