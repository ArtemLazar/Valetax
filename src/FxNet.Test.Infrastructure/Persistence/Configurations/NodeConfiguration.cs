using FxNet.Test.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FxNet.Test.Infrastructure.Persistence.Configurations;

public class NodeConfiguration : IEntityTypeConfiguration<Node>
{
    public void Configure(EntityTypeBuilder<Node> builder)
    {
        builder.HasIndex(x => new { x.ParentId, x.Name }).IsUnique();

        builder
            .HasOne(x => x.Parent)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Tree)
            .WithMany(t => t.Nodes)
            .HasForeignKey(x => x.TreeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}