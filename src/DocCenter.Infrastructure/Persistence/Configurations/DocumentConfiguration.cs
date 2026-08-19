using DocCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocCenter.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.Property(d => d.Title).IsRequired().HasMaxLength(300);
        builder.Property(d => d.FileName).IsRequired().HasMaxLength(300);
        builder.Property(d => d.StoragePath).IsRequired();

        // SQL Server has no native string[] column type, so tags are stored as a delimited string.
        builder.Property(d => d.Tags)
            .HasConversion(
                tags => string.Join(';', tags),
                value => value.Split(';', StringSplitOptions.RemoveEmptyEntries));

        builder.HasMany(d => d.Chunks)
            .WithOne(c => c.Document)
            .HasForeignKey(c => c.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
