using GitlabMCP.Abstractions.Profiles;
using GitlabMCP.Profiles.Contracts;

namespace GitlabMCP.Profiles.Catalog.Domains.Tools;

public static partial class ProfileCatalog
{
    private static IReadOnlyDictionary<string, ToolGrant> GraphQlRows()
    {
        return new Dictionary<string, ToolGrant>(StringComparer.Ordinal)
        {
            ["gitlab_graphql_list_epics"] = new(Grant.Planning, true),
            ["gitlab_graphql_get_epic"] = new(Grant.Planning, true),
            ["gitlab_graphql_create_epic"] = new(Grant.Planning, false),
            ["gitlab_graphql_update_epic"] = new(Grant.Planning, false),
            ["gitlab_graphql_delete_epic"] = new(Grant.Maintainer, false),
            ["gitlab_graphql_add_epic_note"] = new(Grant.Planning, false),
            ["gitlab_graphql_list_epic_children"] = new(Grant.Planning, true)
        };
    }
}