using AutoMapper;
using AutoMapper.QueryableExtensions;
using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Models.Node;
using FxNet.Test.Domain.Entities;
using FxNet.Test.Domain.Exceptions;
using FxNet.Test.Infrastructure.Persistence;
using FxNet.Test.Infrastructure.Repositories.Extensions;
using Microsoft.EntityFrameworkCore;

namespace FxNet.Test.Infrastructure.Repositories;

public class NodeRepository : INodeRepository
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public NodeRepository(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<NodeItem?> GetByIdAsync(long id, CancellationToken ct, bool includeChildren = true, bool includeTree = true)
    {
        var query = _dbContext.Nodes.AsNoTracking();

        if (includeChildren)
        {
            query = query.IncludeChildren();
        }

        if (includeTree)
        {
            query = query.IncludeTree();
        }

        return await query
            .Where(x => x.Id == id)
            .ProjectTo<NodeItem>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<NodeItem>> GetRootNodesAsync(string treeName, CancellationToken ct)
    {
        return await _dbContext.Nodes
            .AsNoTracking()
            .IncludeTree()
            .Where(node => node.Tree.Name == treeName)
            .Select(node => _mapper.Map<NodeItem>(node))
            .ToListAsync(ct);
    }

    public Task<bool> ExistsWithNameAsync(string nodeName, long treeId, long? parentId, CancellationToken ct)
    {
        return _dbContext.Nodes
            .AsNoTracking()
            .AnyAsync(x =>
                x.TreeId == treeId &&
                x.ParentId == parentId &&
                x.Name.ToLower() == nodeName.ToLower(),
            ct);
    }

    public async Task CreateAsync(NodeItem node, CancellationToken ct)
    {
        var entity = new Node
        {
            Name = node.Name,
            ParentId = node.ParentId,
            TreeId = node.TreeId
        };

        await _dbContext.Nodes.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        node.Id = entity.Id;
    }

    public async Task UpdateAsync(NodeItem node, CancellationToken ct)
    {
        var entity = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Id == node.Id, ct);

        if (entity != null)
        {
            entity.Name = node.Name;

            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            throw new SecureException("Node not found");
        }
    }

    public async Task DeleteAsync(NodeItem node, CancellationToken ct)
    {
        var entity = await _dbContext.Nodes.FirstOrDefaultAsync(x => x.Id == node.Id, ct);

        if (entity == null)
        {
            return;
        }

        _dbContext.Nodes.Remove(entity);

        await _dbContext.SaveChangesAsync(ct);
    }
}