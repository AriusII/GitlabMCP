namespace GitlabMCP.Prompts;

[McpServerPromptType]
public sealed class ProfilePrompts
{
    [McpServerPrompt(Name = "gitlab_maintainer_guide")]
    [Description("How to use planning tools: issues, milestones, iterations, labels, boards, and GraphQL epics.")]
    public static string MaintainerGuide()
    {
        return
            "Use gitlab_list_issues / gitlab_graphql_get_epic / gitlab_graphql_list_epics to survey open work before creating "
            + "anything new. Prefer updating an existing issue or epic over creating a duplicate. Epics and "
            + "issues both support labels, milestones and iterations — set them so the board and roadmap stay "
            + "accurate. In Maintainer profile, merge and CI mutation tools are intentionally not exposed; "
            + "switch profile when you need code or pipeline execution actions.";
    }

    [McpServerPrompt(Name = "gitlab_developer_guide")]
    [Description(
        "How to use this server's merge-request and code tools: branches, commits, files, reviews, pipelines.")]
    public static string DeveloperGuide()
    {
        return "Check gitlab_list_merge_request_pipelines before merging — a red pipeline should block a merge "
               + "even if the diff looks correct. Use gitlab_create_branch from the target branch's latest commit, "
               + "never blind. Read existing discussions on a merge request before adding a note, to avoid "
               + "repeating a reviewer's point. Epics and issues are read/write here too, for linking code to the "
               + "work it implements.";
    }

    [McpServerPrompt(Name = "gitlab_devops_guide")]
    [Description(
        "How to use this server's CI/CD and infrastructure tools: pipelines, runners, variables, registries, environments.")]
    public static string DevOpsGuide()
    {
        return "Prefer gitlab_validate_ci_config before gitlab_create_pipeline when a .gitlab-ci.yml change is "
               + "involved — a syntax error caught before triggering a pipeline saves a wasted runner minute. "
               + "Treat every CI variable as a potential secret even when it is not marked protected. Issues and "
               + "merge requests are readable here for context only; use a Developer-profile session to act on them.";
    }

    [McpServerPrompt(Name = "gitlab_api_surface_guide")]
    [Description("How to choose between REST v4 tools and GraphQL tools in this server.")]
    public static string ApiSurfaceGuide()
    {
        return "Use gitlab_* tools for GitLab REST v4 operations (projects, merge requests, pipelines, repos, and "
               + "administration). Use gitlab_graphql_* tools for GraphQL epic/work-item operations. Keep IDs in "
               + "their native shape: REST uses project/group ids and iids; GraphQL mutations typically require "
               + "global node IDs (gid://gitlab/...).";
    }
}