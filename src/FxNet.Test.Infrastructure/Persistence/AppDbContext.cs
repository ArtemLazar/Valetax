using FxNet.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FxNet.Test.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) :  base(options) { }

    public DbSet<Tree> Trees => Set<Tree>();

    public DbSet<Node> Nodes => Set<Node>();

    public DbSet<JournalEvent> JournalEvents => Set<JournalEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}