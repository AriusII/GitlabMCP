using GitlabMCP.Abstractions.Options;
using GitlabMCP.Profiles.Gate;

namespace GitlabMCP.Startup;

internal static class StartupRuntimeExtensions
{
    public static WebApplication UseGitLabStartupChecks(this WebApplication app)
    {
        ProfileGate.AssertCatalogIsComplete(app.Services);

        var startupMcpOptions = app.Services.GetRequiredService<IOptions<GitLabMcpOptions>>().Value;
        var startupGitLabOptions = app.Services.GetRequiredService<IOptions<GitLabClientOptions>>().Value;
        app.Logger.LogInformation(
            "GitlabMCP {Version} starting: profile={Profile} gitlab={GitLabBaseAddress}",
            startupMcpOptions.ResolveVersion(), startupMcpOptions.ResolveProfile(), startupGitLabOptions.BaseAddress);

        return app;
    }
}
