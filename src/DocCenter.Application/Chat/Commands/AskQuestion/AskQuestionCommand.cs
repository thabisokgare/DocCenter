using DocCenter.Application.Common.Interfaces;
using DocCenter.Application.Documents.Queries.SearchDocuments;
using MediatR;
using System.Text;

namespace DocCenter.Application.Chat.Commands.AskQuestion;

public record AskQuestionCommand(string Question) : IRequest<AskQuestionResult>;

public record AskQuestionResult(string Answer, List<SearchResultDto> Sources);

/// <summary>
/// Retrieval-Augmented Generation: retrieve the most relevant chunks, stuff them into a prompt,
/// and ask the chat model to answer grounded in that context.
/// </summary>
public class AskQuestionCommandHandler(ISender sender, IChatCompletionService chatService)
    : IRequestHandler<AskQuestionCommand, AskQuestionResult>
{
    private const string SystemPrompt =
        "You are DocCenter's assistant. Answer only using the provided context. " +
        "If the context does not contain the answer, say you don't know.";

    public async Task<AskQuestionResult> Handle(AskQuestionCommand request, CancellationToken cancellationToken)
    {
        var sources = await sender.Send(new SearchDocumentsQuery(request.Question), cancellationToken);

        var contextBuilder = new StringBuilder();
        foreach (var source in sources)
        {
            contextBuilder.AppendLine($"[{source.DocumentTitle}]: {source.ChunkContent}");
        }

        var userPrompt = $"Context:\n{contextBuilder}\n\nQuestion: {request.Question}";
        var answer = await chatService.CompleteAsync(SystemPrompt, userPrompt, cancellationToken);

        return new AskQuestionResult(answer, sources);
    }
}
