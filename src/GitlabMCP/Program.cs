var builder = WebApplication.CreateBuilder(args);

builder.ConfigureGitLabConfiguration();

builder.Services
    .AddGitLabOptions(builder.Configuration)
    .AddGitLabHttpClients(builder.Configuration)
    .AddGitLabSerialization()
    .AddHealthChecks()
    .AddGitLabMcpServer();

var app = builder.Build();

app.UseGitLabStartupChecks()
    .MapGitLabEndpoints();

app.Run();