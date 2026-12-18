var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddKeyPerFile("/run/secrets", true, false);

builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

var externalBaseUrl = builder.Configuration["BASE_URL"];
var configuredBaseAddress = builder.Configuration["GitLab:BaseAddress"];
if (!string.IsNullOrWhiteSpace(externalBaseUrl))
    builder.Configuration["GitLab:BaseAddress"] = externalBaseUrl;
else if (string.IsNullOrWhiteSpace(configuredBaseAddress))
    builder.Configuration["GitLab:BaseAddress"] = "https://gitlab.com";

var externalToken = builder.Configuration["GITLAB_TOKEN"];
if (!string.IsNullOrWhiteSpace(externalToken))
    builder.Configuration["GitLab:AccessToken"] = externalToken;

builder.Services
    .AddOptionsWithValidateOnStart<GitLabMcpOptions, ValidateGitLabMcpOptions>()
    .Bind(builder.Configuration.GetSection(GitLabMcpOptions.SectionName));

builder.Services.AddSingleton<GitLabCircuitBreaker>();
builder.Services.AddTransient<GitLabResilienceHandler>();

builder.Services.AddGitLabClient(builder.Configuration)
    .AddHttpMessageHandler<GitLabResilienceHandler>();
builder.Services.TryAddEnumerable(
    ServiceDescriptor.Singleton<IValidateOptions<GitLabClientOptions>, ValidateGitLabClientOptions>());
builder.Services.AddOptions<GitLabClientOptions>().ValidateOnStart();
builder.Services.PostConfigure<GitLabClientOptions>(o =>
{
    o.AccessToken = o.AccessToken?.Trim() ?? string.Empty;
    o.AuthenticationMode = GitLabAuthenticationMode.PersonalAccessToken;

    if (o.BaseAddress is { IsAbsoluteUri: true } baseAddress)
        o.BaseAddress = GitLabBaseAddressNormalizer.Normalize(baseAddress);
});

builder.Services.AddTransient<GitLabAuthHandler>();
builder.Services.AddHttpClient<IGitLabGraphQlClient, GitLabGraphQlClient>((sp, client) =>
    {
        var gitlab = sp.GetRequiredService<IOptions<GitLabClientOptions>>().Value;
        client.BaseAddress = GitLabGraphQlEndpoint.Resolve(gitlab.BaseAddress);
        client.Timeout = gitlab.Timeout;
        client.DefaultRequestHeaders.UserAgent.ParseAdd(gitlab.UserAgent);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    })
    .AddHttpMessageHandler<GitLabAuthHandler>()
    .AddHttpMessageHandler<GitLabResilienceHandler>();
builder.Services.AddSingleton<GitLabWorkItemsClient>();

GitLabJson.Options.TypeInfoResolverChain.Insert(1, GitLabGraphQlJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, AdminJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, CicdJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, CodeJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, DeployJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, DiscussionJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, InfraJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, LifecycleJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, MergeRequestsJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, PackagesJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, PeopleJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, PlanningJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, ProjectsJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, SearchJsonContext.Default);
GitLabJson.Options.TypeInfoResolverChain.Insert(1, ResourcesJsonContext.Default);
GitLabJson.Seal();
builder.Services.AddSingleton(GitLabJson.Options);

builder.Services.AddHealthChecks();

builder.Services.AddMcpServer(options => { options.ServerInstructions = "GitlabMCP is starting."; })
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

var app = builder.Build();

ProfileGate.AssertCatalogIsComplete(app.Services);

var startupMcpOptions = app.Services.GetRequiredService<IOptions<GitLabMcpOptions>>().Value;
var startupGitLabOptions = app.Services.GetRequiredService<IOptions<GitLabClientOptions>>().Value;
app.Logger.LogInformation(
    "GitlabMCP {Version} starting: profile={Profile} gitlab={GitLabBaseAddress}",
    startupMcpOptions.ResolveVersion(), startupMcpOptions.ResolveProfile(), startupGitLabOptions.BaseAddress);

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = (context, report) =>
    {
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(
            report.Status == HealthStatus.Healthy ? """{"status":"Healthy"}""" : """{"status":"Unhealthy"}""");
    }
});
app.MapMcp();

app.Run();