namespace GitlabMCP.Contracts.Infra;

/// <summary>The config project's identity only — name and path, not the full project projection another domain owns.</summary>
public sealed record ClusterAgentConfigProjectSummary(
    long Id,
    string? Name,
    string? PathWithNamespace);