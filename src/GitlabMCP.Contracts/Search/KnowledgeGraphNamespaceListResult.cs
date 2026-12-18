namespace GitlabMCP.Contracts.Search;

public sealed record KnowledgeGraphNamespaceListResult(
    IReadOnlyList<KnowledgeGraphNamespaceSummary> Namespaces,
    bool Truncated);