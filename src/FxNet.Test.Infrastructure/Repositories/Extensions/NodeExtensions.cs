using FxNet.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FxNet.Test.Infrastructure.Repositories.Extensions;

public static class NodeExtensions
{
    public static IQueryable<Node> IncludeTree(this IQueryable<Node> query)
    {
        return query.Include(node => node.Tree);
    }

    public static IQueryable<Node> IncludeChildren(this IQueryable<Node> query)
    {
        return query.Include(node => node.Children);
    }
}