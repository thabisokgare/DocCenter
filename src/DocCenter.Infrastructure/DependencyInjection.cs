using DocCenter.Application.Common.Interfaces;
using DocCenter.Infrastructure.Persistence;
using DocCenter.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DocCenter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        var storageRoot = configuration["FileStorage:RootFolder"] ?? "App_Data/documents";
        services.AddSingleton<IFileStorageService>(_ => new LocalFileStorageService(storageRoot));

        var openAiApiKey = configuration["OpenAI:ApiKey"];
        var embeddingModel = configuration["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small";
        var chatModel = configuration["OpenAI:ChatModel"] ?? "gpt-4o-mini";

        services.AddHttpClient(nameof(OpenAiEmbeddingService), client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/v1/");
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAiApiKey}");
        });

        services.AddHttpClient(nameof(OpenAiChatCompletionService), client =>
        {
            client.BaseAddress = new Uri("https://api.openai.com/v1/");
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openAiApiKey}");
        });

        services.AddScoped<IEmbeddingService>(sp =>
        {
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OpenAiEmbeddingService));
            return new OpenAiEmbeddingService(httpClient, embeddingModel);
        });

        services.AddScoped<IChatCompletionService>(sp =>
        {
            var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OpenAiChatCompletionService));
            return new OpenAiChatCompletionService(httpClient, chatModel);
        });

        return services;
    }
}
