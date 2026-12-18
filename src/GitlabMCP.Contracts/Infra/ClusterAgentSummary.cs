namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentSummary(
    long Id,
    string? Name,
    ClusterAgentConfigProjectSummary? ConfigProject,
    DateTimeOffset? CreatedAt,
    long? CreatedByUserId,
    bool? IsReceptive);