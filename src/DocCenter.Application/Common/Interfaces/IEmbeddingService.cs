namespace DocCenter.Application.Common.Interfaces;

/// <summary>Turns text into an embedding vector. Implemented in Infrastructure (e.g. OpenAI embeddings API).</summary>
public interface IEmbeddingService
{
    Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default);
}
