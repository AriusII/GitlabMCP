namespace GitlabMCP.Contracts.Search;

public sealed record ZoektIndexedNamespaceListResult(
    IReadOnlyList<ZoektIndexedNamespaceSummary> Namespaces,
    bool Truncated);