namespace DocCenter.Application.Common.Interfaces;

/// <summary>Sends a prompt (system + user + retrieved context) to a chat completion model.</summary>
public interface IChatCompletionService
{
    Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}
