using GitlabMCP.GraphQL.Models;

namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemNodeConnection(IReadOnlyList<WorkItemNode> Nodes, PageInfo PageInfo);