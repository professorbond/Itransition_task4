using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Rps.Ai;

public static class AiServiceCollectionExtensions
{
    public static void AddGeminiAi(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(GeminiOptions.SectionName).Get<GeminiOptions>() ?? new GeminiOptions();
        services.AddSingleton(Options.Create(options));
        services.AddHttpClient<GeminiClient>(client => client.Timeout = TimeSpan.FromSeconds(30));
        services.AddScoped<AiNameGenerator>();
        services.AddScoped<AssistantService>();
        services.AddScoped<InterfaceTranslator>();
    }
}
