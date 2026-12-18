namespace GitlabMCP.Contracts.Search;

public sealed record ZoektNodeListResult(IReadOnlyList<ZoektNodeSummary> Nodes, bool Truncated);