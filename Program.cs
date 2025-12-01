using System.Net.Http.Headers;
using Calculator;
using Cocona;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = CoconaApp.CreateBuilder();

builder.Logging.AddFilter("System.Net.Http", LogLevel.Warning);

builder.Services.AddOptions<RouteHelperOptions>().Configure(opt =>
{
    opt.ApiKey = builder.Configuration["api-key"]!;
}).ValidateOnStart();
builder.Services.AddSingleton<RouteHelper>();
builder.Services.AddHttpClient<RouteHelper>(client =>
{
    client.BaseAddress = new Uri("https://api.openrouteservice.org");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");
});
builder.Services.AddSingleton<IStore, LocalFileStore>();


var app = builder.Build();

app.AddSubCommand("locations", commandsBuilder => commandsBuilder.AddCommands<LocationsCommands>());
app.AddSubCommand("hunt", commandsBuilder => commandsBuilder.AddCommands<HuntCommands>());

await app.RunAsync();