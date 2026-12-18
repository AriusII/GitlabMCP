namespace GitlabMCP.Startup;

internal static class HostConfigurationExtensions
{
    public static WebApplicationBuilder ConfigureGitLabConfiguration(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddKeyPerFile("/run/secrets", true, false);
        builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

        ApplyGitLabBaseAddressOverrides(builder.Configuration);
        ApplyGitLabTokenOverride(builder.Configuration);

        return builder;
    }

    private static void ApplyGitLabBaseAddressOverrides(IConfiguration configuration)
    {
        var externalBaseUrl = configuration["BASE_URL"];
        var configuredBaseAddress = configuration["GitLab:BaseAddress"];

        if (!string.IsNullOrWhiteSpace(externalBaseUrl))
            configuration["GitLab:BaseAddress"] = externalBaseUrl;
        else if (string.IsNullOrWhiteSpace(configuredBaseAddress))
            configuration["GitLab:BaseAddress"] = "https://gitlab.com";
    }

    private static void ApplyGitLabTokenOverride(IConfiguration configuration)
    {
        var externalToken = configuration["GITLAB_TOKEN"];
        if (!string.IsNullOrWhiteSpace(externalToken))
            configuration["GitLab:AccessToken"] = externalToken;
    }
}
