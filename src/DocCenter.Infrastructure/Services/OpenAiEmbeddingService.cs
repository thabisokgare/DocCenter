using DocCenter.Application.Common.Interfaces;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace DocCenter.Infrastructure.Services;

/// <summary>Calls the OpenAI embeddings endpoint. HttpClient base address + auth header set up in DependencyInjection.</summary>
public class OpenAiEmbeddingService(HttpClient httpClient, string model) : IEmbeddingService
{
    public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "embeddings",
            new EmbeddingRequest(model, text),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(cancellationToken: cancellationToken);
        return result?.Data.FirstOrDefault()?.Embedding ?? [];
    }

    private record EmbeddingRequest([property: JsonPropertyName("model")] string Model, [property: JsonPropertyName("input")] string Input);
    private record EmbeddingResponse([property: JsonPropertyName("data")] List<EmbeddingData> Data);
    private record EmbeddingData([property: JsonPropertyName("embedding")] float[] Embedding);
}
