using DocCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocCenter.Application.Common.Interfaces;

/// <summary>
/// Application-layer view of the persistence context. Infrastructure implements this so
/// Application never depends on EF Core or any specific database.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Document> Documents { get; }
    DbSet<DocumentChunk> DocumentChunks { get; }
    DbSet<KnowledgeNote> KnowledgeNotes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
