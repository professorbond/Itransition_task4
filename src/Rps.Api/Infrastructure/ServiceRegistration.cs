using Rps.Ai;
using Rps.Api.Services;

namespace Rps.Api.Infrastructure;

public static class ServiceRegistration
{
    public static void AddGameServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddProblemDetails();
        services.AddHealthChecks();
        services.AddMemoryCache();
        services.AddAiRateLimit();
        services.AddGeminiAi(configuration);
        services.AddSingleton<RoundStore>();
        services.AddSingleton<RandomNameGenerator>();
        services.AddScoped<MoveNameService>();
        services.AddScoped<TranslationService>();
    }
}
