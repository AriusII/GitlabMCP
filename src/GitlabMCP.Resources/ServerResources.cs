using GitlabMCP.Abstractions.Options;
using GitlabMCP.Contracts.Common;

namespace GitlabMCP.Resources;

/// <summary>
///     Server-authored structural resources (DEC-029) — never GitLab content, never wrapped via
///     <c>GitLabContent</c>. <c>gitlab-mcp://server/*</c> is this server's own metadata, not GitLab's, so
///     the untrusted-content envelope does not apply (<see cref="Contracts.GitLabContent" />'s own
///     docstring names this class as the reason that rule exists).
/// </summary>
[McpServerResourceType]
public sealed class ServerResources(IOptions<GitLabMcpOptions> mcpOptions, IOptions<GitLabClientOptions> clientOptions)
{
    [McpServerResource(Name = "server_info", UriTemplate = "gitlab-mcp://server/info", MimeType = "application/json")]
    [Description(
        "This server's own runtime metadata: the active profile and the GitLab instance it targets. Never GitLab content.")]
    public ReadResourceResult GetServerInfo()
    {
        var info = new ServerInfoResource(
            mcpOptions.Value.ResolveProfile().ToString(),
            mcpOptions.Value.ResolveVersion(),
            clientOptions.Value.BaseAddress.AbsoluteUri,
            DateTimeOffset.UtcNow);

        return ToResult("gitlab-mcp://server/info",
            JsonSerializer.Serialize(info, GitLabJson.Options.GetTypeInfo<ServerInfoResource>()));
    }

    [McpServerResource(Name = "server_profiles", UriTemplate = "gitlab-mcp://server/profiles",
        MimeType = "application/json")]
    [Description("Describes the four selectable server profiles and their capabilities scope.")]
    public static ReadResourceResult GetServerProfiles()
    {
        var profiles = new ServerProfilesResource(
        [
            new ProfileDescription("Maintainer", "Planning-oriented",
                "Planning workflows: ideas, roadmap, milestones, epics, issues and tasks, with read-mostly code context."),
            new ProfileDescription("Developer", "Delivery-oriented",
                "Delivery workflows: merge-request lifecycle, epics, issues, tasks, and related code/project operations."),
            new ProfileDescription("DevOps", "Operations-oriented",
                "Operations workflows: administration, settings, CI/CD, runners, Terraform, and infrastructure management."),
            new ProfileDescription("FullPermission", "Union",
                "Complete access across all profile capabilities, including instance administration.")
        ]);

        return ToResult("gitlab-mcp://server/profiles",
            JsonSerializer.Serialize(profiles, GitLabJson.Options.GetTypeInfo<ServerProfilesResource>()));
    }

    [McpServerResource(Name = "server_api_surfaces", UriTemplate = "gitlab-mcp://server/api-surfaces",
        MimeType = "application/json")]
    [Description("Describes the REST v4 and GraphQL resource surfaces exposed by this server.")]
    public static ReadResourceResult GetServerApiSurfaces()
    {
        var surfaces = new ServerApiSurfacesResource(
            Rest:
            [
                new ApiSurfaceDescription(
                    "GitLab REST v4",
                    "gitlab_",
                    "gitlab://",
                    "Project/group/user/code/CI administration and repository workflows via GitLab.Client REST clients.")
            ],
            GraphQl:
            [
                new ApiSurfaceDescription(
                    "GitLab GraphQL",
                    "gitlab_graphql_",
                    "gitlab://graphql/",
                    "Epic and work-item workflows where GitLab.Client uses GraphQL operations.")
            ]);

        return ToResult("gitlab-mcp://server/api-surfaces",
            JsonSerializer.Serialize(surfaces, GitLabJson.Options.GetTypeInfo<ServerApiSurfacesResource>()));
    }

    private static ReadResourceResult ToResult(string uri, string json)
    {
        return new ReadResourceResult
        {
            Contents = [new TextResourceContents { Uri = uri, MimeType = "application/json", Text = json }]
        };
    }
}