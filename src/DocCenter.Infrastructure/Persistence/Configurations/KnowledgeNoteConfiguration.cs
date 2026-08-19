using DocCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocCenter.Infrastructure.Persistence.Configurations;

public class KnowledgeNoteConfiguration : IEntityTypeConfiguration<KnowledgeNote>
{
    public void Configure(EntityTypeBuilder<KnowledgeNote> builder)
    {
        builder.Property(n => n.Title).IsRequired().HasMaxLength(300);
        builder.Property(n => n.Content).IsRequired();

        builder.Property(n => n.Tags)
            .HasConversion(
                tags => string.Join(';', tags),
                value => value.Split(';', StringSplitOptions.RemoveEmptyEntries));
    }
}
