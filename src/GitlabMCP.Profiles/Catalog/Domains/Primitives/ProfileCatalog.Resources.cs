using GitlabMCP.Abstractions.Profiles;
using GitlabMCP.Profiles.Contracts;

namespace GitlabMCP.Profiles.Catalog.Domains.Primitives;

public static partial class ProfileCatalog
{
    private static IReadOnlyDictionary<string, PrimitiveGrant> ResourceRows()
    {
        return new Dictionary<string, PrimitiveGrant>(StringComparer.Ordinal)
        {
            ["server_info"] = new(Grant.Full),
            ["server_profiles"] = new(Grant.Full),
            ["server_api_surfaces"] = new(Grant.Full),
            ["gitlab_issue"] = new(Grant.Planning),
            ["gitlab_merge_request"] = new(Grant.Developer),
            ["gitlab_graphql_epic"] = new(Grant.Planning),
            ["gitlab_file"] = new(Grant.Planning),
            ["gitlab_wiki_page"] = new(Grant.Planning),
            ["gitlab_pipeline"] = new(Grant.Delivery),
            ["gitlab_release"] = new(Grant.Everyone)
        };
    }
}