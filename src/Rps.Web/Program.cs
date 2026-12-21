using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using Rps.Web.App;
using Rps.Web.Entities.Chat.Api;
using Rps.Web.Entities.Moves.Api;
using Rps.Web.Entities.Moves.Model;
using Rps.Web.Entities.Rounds.Api;
using Rps.Web.Shared.I18n;
using Rps.Web.Shared.Lib;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<Root>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddMudServices();
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<Localizer>();
builder.Services.AddScoped<ClipboardService>();
builder.Services.AddScoped<IRoundsApi, RoundsApi>();
builder.Services.AddScoped<IMovesApi, MovesApi>();
builder.Services.AddScoped<IAssistantApi, AssistantApi>();
builder.Services.AddScoped<GameState>();

var host = builder.Build();
await host.Services.GetRequiredService<Localizer>().InitializeAsync();
await host.RunAsync();
