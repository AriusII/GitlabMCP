using GitlabMCP.Abstractions.Options;
using GitlabMCP.Profiles.Gate;
using GitlabMCP.Tools.GraphQl;
using GitlabMCP.Tools.Rest;

namespace GitlabMCP.Startup;

internal static class McpRegistrationExtensions
{
    public static IServiceCollection AddGitLabMcpServer(this IServiceCollection services)
    {
        services.AddMcpServer(options => { options.ServerInstructions = "GitlabMCP is starting."; })
            .WithHttpTransport(transport =>
            {
                transport.Stateless = true;

                var previousConfigureSessionOptions = transport.ConfigureSessionOptions;
                transport.ConfigureSessionOptions = async (http, options, cancellationToken) =>
                {
                    if (previousConfigureSessionOptions is not null)
                        await previousConfigureSessionOptions(http, options, cancellationToken);

                    var mcpOptions = http.RequestServices.GetRequiredService<IOptions<GitLabMcpOptions>>().Value;
                    ProfileGate.Apply(options, mcpOptions.ResolveProfile());
                };
            })
            .WithGitLabErrorMapping()
            .WithTools<PingTools>(GitLabJson.Options)
            .WithTools<GraphQlEpicTools>(GitLabJson.Options)
            .WithTools<AdminTools>(GitLabJson.Options)
            .WithTools<CicdTools>(GitLabJson.Options)
            .WithTools<CodeTools>(GitLabJson.Options)
            .WithTools<DeployTools>(GitLabJson.Options)
            .WithTools<DiscussionTools>(GitLabJson.Options)
            .WithTools<InfraTools>(GitLabJson.Options)
            .WithTools<LifecycleTools>(GitLabJson.Options)
            .WithTools<MergeRequestsTools>(GitLabJson.Options)
            .WithTools<PackagesTools>(GitLabJson.Options)
            .WithTools<PeopleTools>(GitLabJson.Options)
            .WithTools<PlanningTools>(GitLabJson.Options)
            .WithTools<ProjectsTools>(GitLabJson.Options)
            .WithTools<SearchTools>(GitLabJson.Options)
            .WithPrompts<ProfilePrompts>(GitLabJson.Options)
            .WithPrompts<TaskPrompts>(GitLabJson.Options)
            .WithResources<ServerResources>()
            .WithResources<GitLabEntityResources>();

        return services;
    }
}
