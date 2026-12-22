using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using OpenAI;

namespace BobaShop.Infrastructure.AI;

public static class ChatProvider
{
    public static void AddChatProvider(this IServiceCollection services, IConfiguration config)
    {
        services.AddMemoryCache();
        services.AddSingleton(new ChatMode(config["Chat:Provider"] == "Ollama"));
        services.AddHttpClient<TasteHead>();
        services.AddSingleton<MenuIndex>();
        services.AddSingleton<ChatSessions>();
        services.AddScoped<MenuTools>();
        services.AddScoped<BobaShop.Application.Chat.IMenuChat, MenuChatService>();
        services.AddSingleton(_ =>
        {
            var options = new OpenAIClientOptions();
            if (config["Chat:Provider"] == "Ollama")
            {
                options.Endpoint = new Uri("http://127.0.0.1:11434/v1");
                // Ollama ignores the credential required by the OpenAI-compatible SDK.
                return new OpenAIClient(new System.ClientModel.ApiKeyCredential("ollama"), options);
            }
            if (config["Chat:Provider"] == "OpenAICompatible")
                options.Endpoint = new Uri(config["Chat:Endpoint"] ?? throw new InvalidOperationException("Missing endpoint"));
            else if (config["Chat:Provider"] != "OpenAI") throw new InvalidOperationException("Unknown provider");
            return new OpenAIClient(new System.ClientModel.ApiKeyCredential(
                config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("Missing key")), options);
        });
        services.AddSingleton<IChatClient>(sp => sp.GetRequiredService<OpenAIClient>()
            .GetChatClient(config["Chat:Model"]!).AsIChatClient());
        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp => sp.GetRequiredService<OpenAIClient>()
            .GetEmbeddingClient(config["Chat:EmbeddingModel"]!).AsIEmbeddingGenerator());
    }
}
