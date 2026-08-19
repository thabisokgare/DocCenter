using DocCenter.Domain.Common;

namespace DocCenter.Domain.Entities;

/// <summary>A personal knowledge-base note (learning journal entry, snippet, concept summary).</summary>
public class KnowledgeNote : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string[] Tags { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
