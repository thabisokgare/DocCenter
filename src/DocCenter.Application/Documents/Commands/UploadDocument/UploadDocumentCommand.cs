using DocCenter.Application.Common.Interfaces;
using DocCenter.Application.Common.Text;
using DocCenter.Domain.Entities;
using MediatR;
using System.Text.Json;

namespace DocCenter.Application.Documents.Commands.UploadDocument;

/// <summary>Uploads a document, stores the file, chunks its text and embeds each chunk for later search/RAG.</summary>
public record UploadDocumentCommand(
    string Title,
    string FileName,
    string ContentType,
    string ExtractedText,
    string[] Tags,
    Stream FileContent) : IRequest<Guid>;

public class UploadDocumentCommandHandler(
    IApplicationDbContext dbContext,
    IFileStorageService fileStorage,
    IEmbeddingService embeddingService) : IRequestHandler<UploadDocumentCommand, Guid>
{
    public async Task<Guid> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var storagePath = await fileStorage.SaveAsync(request.FileName, request.FileContent, cancellationToken);

        var document = new Document
        {
            Title = request.Title,
            FileName = request.FileName,
            ContentType = request.ContentType,
            StoragePath = storagePath,
            Tags = request.Tags,
        };

        var chunks = TextChunker.Chunk(request.ExtractedText);
        var index = 0;
        foreach (var chunkText in chunks)
        {
            var embedding = await embeddingService.EmbedAsync(chunkText, cancellationToken);
            document.Chunks.Add(new DocumentChunk
            {
                ChunkIndex = index++,
                Content = chunkText,
                EmbeddingJson = JsonSerializer.Serialize(embedding),
            });
        }

        dbContext.Documents.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);

        return document.Id;
    }
}
