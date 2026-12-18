using System.ComponentModel;
using System.Reflection;
using GitlabMCP.Profiles;
using GitlabMCP.Profiles.Catalog.Domains.Tools;
using GitlabMCP.Tools;
using GitlabMCP.Tools.GraphQl;
using ModelContextProtocol.Server;

namespace GitlabMCP.Tests.Profiles;

public sealed class GraphQlToolCatalogTests
{
    [Fact]
    public void GraphQlToolNames_ExactlyMatchGraphQlProfileGrants()
    {
        var toolNames = GetToolMethods()
            .Select(method => method.GetCustomAttribute<McpServerToolAttribute>()!.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        var profileGrantNames = ProfileCatalog.ToolGrants.Keys
            .Where(name => name.StartsWith("gitlab_graphql_", StringComparison.Ordinal))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.NotEmpty(toolNames);
        Assert.Equal(toolNames, profileGrantNames);
    }

    [Fact]
    public void GraphQlToolDescriptions_AreClearlyMarked()
    {
        var methodsWithoutGraphQlDescription = GetToolMethods()
            .Where(method =>
            {
                var description = method.GetCustomAttribute<DescriptionAttribute>()?.Description;
                return string.IsNullOrWhiteSpace(description)
                       || !description.StartsWith("GraphQL:", StringComparison.Ordinal)
                       || string.Equals(description.Trim(), "GraphQL:", StringComparison.Ordinal)
                       || !description.Contains("epic", StringComparison.OrdinalIgnoreCase);
            })
            .Select(method => method.Name)
            .ToList();

        Assert.Empty(methodsWithoutGraphQlDescription);
    }

    private static IEnumerable<MethodInfo> GetToolMethods()
    {
        return typeof(GraphQlEpicTools)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttribute<McpServerToolAttribute>() is not null);
    }
}
