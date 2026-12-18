namespace GitlabMCP.Contracts.Projects;

public sealed record NamespaceListResult(IReadOnlyList<NamespaceSummary> Namespaces, bool Truncated);