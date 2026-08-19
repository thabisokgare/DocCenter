using DocCenter.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DocCenter.Application.Documents.Queries.SearchDocuments;

public record SearchResultDto(Guid DocumentId, string DocumentTitle, string ChunkContent, double Score);

public record SearchDocumentsQuery(string QueryText, int TopK = 5) : IRequest<List<SearchResultDto>>;

/// <summary>Semantic search: embeds the query, then ranks chunks by cosine similarity (naive in-memory version).</summary>
public class SearchDocumentsQueryHandler(
    IApplicationDbContext dbContext,
    IEmbeddingService embeddingService) : IRequestHandler<SearchDocumentsQuery, List<SearchResultDto>>
{
    public async Task<List<SearchResultDto>> Handle(SearchDocumentsQuery request, CancellationToken cancellationToken)
    {
        var queryEmbedding = await embeddingService.EmbedAsync(request.QueryText, cancellationToken);

        var chunks = await dbContext.DocumentChunks
            .Include(c => c.Document)
            .ToListAsync(cancellationToken);

        return chunks
            .Select(c => new
            {
                Chunk = c,
                Score = CosineSimilarity(queryEmbedding, JsonSerializer.Deserialize<float[]>(c.EmbeddingJson) ?? []),
            })
            .OrderByDescending(x => x.Score)
            .Take(request.TopK)
            .Select(x => new SearchResultDto(x.Chunk.DocumentId, x.Chunk.Document!.Title, x.Chunk.Content, x.Score))
            .ToList();
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length == 0 || b.Length == 0 || a.Length != b.Length)
        {
            return 0;
        }

        double dot = 0, magA = 0, magB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            magA += a[i] * a[i];
            magB += b[i] * b[i];
        }

        return magA == 0 || magB == 0 ? 0 : dot / (Math.Sqrt(magA) * Math.Sqrt(magB));
    }
}
