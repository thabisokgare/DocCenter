using DocCenter.Application.Common.Interfaces;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace DocCenter.Infrastructure.Services;

/// <summary>Calls the OpenAI chat completions endpoint to answer a prompt (used by the RAG pipeline).</summary>
public class OpenAiChatCompletionService(HttpClient httpClient, string model) : IChatCompletionService
{
    public async Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        var request = new ChatRequest(model,
        [
            new ChatMessage("system", systemPrompt),
            new ChatMessage("user", userPrompt),
        ]);

        var response = await httpClient.PostAsJsonAsync("chat/completions", request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken: cancellationToken);
        return result?.Choices.FirstOrDefault()?.Message.Content ?? string.Empty;
    }

    private record ChatRequest([property: JsonPropertyName("model")] string Model, [property: JsonPropertyName("messages")] List<ChatMessage> Messages);
    private record ChatMessage([property: JsonPropertyName("role")] string Role, [property: JsonPropertyName("content")] string Content);
    private record ChatResponse([property: JsonPropertyName("choices")] List<ChatChoice> Choices);
    private record ChatChoice([property: JsonPropertyName("message")] ChatMessage Message);
}
