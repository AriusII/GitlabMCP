namespace GitlabMCP.Contracts.Projects;

public sealed record NamespaceStorageLimitExclusionSummary(
    long Id,
    long? NamespaceId,
    string? NamespaceName,
    string? Reason);