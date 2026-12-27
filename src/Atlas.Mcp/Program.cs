using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMcpServer().WithHttpTransport(options =>
{
    options.Stateless = true;
}).WithToolsFromAssembly();

var app = builder.Build();
app.MapGet("/healthz", () => Results.Ok("Healthy"));
app.MapMcp();
app.Run();