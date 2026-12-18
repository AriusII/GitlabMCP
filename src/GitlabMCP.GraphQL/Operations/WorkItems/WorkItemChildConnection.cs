using GitlabMCP.GraphQL.Models;

namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record WorkItemChildConnection(IReadOnlyList<WorkItemNode> Nodes, PageInfo PageInfo);