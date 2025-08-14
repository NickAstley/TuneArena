using StackExchange.Redis;
using TuneArenaApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect("localhost")
);

builder.Services.AddSingleton<RedisManager>();
builder.Services.AddSingleton<LobbyService>();

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

app.MapHub<GameHub>("/gamehub");

app.Run();