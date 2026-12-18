namespace GitlabMCP.Contracts.Projects;

public sealed record NamespaceStorageLimitExclusionListResult(
    IReadOnlyList<NamespaceStorageLimitExclusionSummary> Exclusions,
    bool Truncated);