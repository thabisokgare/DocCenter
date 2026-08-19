using DocCenter.Domain.Common;

namespace DocCenter.Domain.Entities;

/// <summary>A single embeddable slice of a Document's text, used for semantic search and RAG retrieval.</summary>
public class DocumentChunk : BaseEntity
{
    public Guid DocumentId { get; set; }
    public Document? Document { get; set; }

    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;

    /// <summary>Embedding vector serialized as a JSON float array (kept simple; swap for a vector column later).</summary>
    public string EmbeddingJson { get; set; } = string.Empty;
}
