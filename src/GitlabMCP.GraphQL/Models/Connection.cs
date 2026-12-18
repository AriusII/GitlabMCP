namespace GitlabMCP.GraphQL.Models;

/// <summary>
///     Relay-style connection shape GitLab's GraphQL API uses for every paginated field. One generic wrapper, not one
///     per node type.
/// </summary>
public sealed record Connection<TNode>(IReadOnlyList<Edge<TNode>> Edges, PageInfo PageInfo, int? Count)
{
    public IEnumerable<TNode> Nodes => Edges.Select(static e => e.Node);
}