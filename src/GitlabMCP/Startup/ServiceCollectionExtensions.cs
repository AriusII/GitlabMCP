namespace GitlabMCP.Startup;

internal static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddGitLabOptions(IConfiguration configuration)
        {
            services
                .AddOptionsWithValidateOnStart<GitLabMcpOptions, ValidateGitLabMcpOptions>()
                .Bind(configuration.GetSection(GitLabMcpOptions.SectionName));

            services.TryAddEnumerable(
                ServiceDescriptor.Singleton<IValidateOptions<GitLabClientOptions>, ValidateGitLabClientOptions>());
            services.AddOptions<GitLabClientOptions>().ValidateOnStart();

            services.PostConfigure<GitLabClientOptions>(o =>
            {
                o.AccessToken = o.AccessToken?.Trim() ?? string.Empty;
                o.AuthenticationMode = GitLabAuthenticationMode.PersonalAccessToken;

                if (o.BaseAddress is { IsAbsoluteUri: true } baseAddress)
                    o.BaseAddress = GitLabBaseAddressNormalizer.Normalize(baseAddress);
            });

            return services;
        }

        public IServiceCollection AddGitLabHttpClients(IConfiguration configuration)
        {
            services.AddSingleton<GitLabCircuitBreaker>();
            services.AddTransient<GitLabResilienceHandler>();

            services.AddGitLabClient(configuration)
                .AddHttpMessageHandler<GitLabResilienceHandler>();

            services.AddTransient<GitLabAuthHandler>();
            services.AddHttpClient<IGitLabGraphQlClient, GitLabGraphQlClient>((sp, client) =>
                {
                    var gitlab = sp.GetRequiredService<IOptions<GitLabClientOptions>>().Value;
                    client.BaseAddress = GitLabGraphQlEndpoint.Resolve(gitlab.BaseAddress);
                    client.Timeout = gitlab.Timeout;
                    client.DefaultRequestHeaders.UserAgent.ParseAdd(gitlab.UserAgent);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                })
                .AddHttpMessageHandler<GitLabAuthHandler>()
                .AddHttpMessageHandler<GitLabResilienceHandler>();
            services.AddSingleton<GitLabWorkItemsClient>();

            return services;
        }

        public IServiceCollection AddGitLabSerialization()
        {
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

            services.AddSingleton(GitLabJson.Options);
            return services;
        }
    }
}