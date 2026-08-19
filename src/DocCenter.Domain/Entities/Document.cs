using DocCenter.Domain.Common;

namespace DocCenter.Domain.Entities;

/// <summary>An uploaded source document (PDF, markdown, text) that gets chunked + embedded for search/RAG.</summary>
public class Document : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public string[] Tags { get; set; } = [];
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<DocumentChunk> Chunks { get; set; } = [];
}
