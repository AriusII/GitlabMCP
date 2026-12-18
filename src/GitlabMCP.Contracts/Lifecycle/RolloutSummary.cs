namespace GitlabMCP.Contracts.Lifecycle;

public sealed record RolloutSummary(
    long? Id,
    long? Iid,
    string? State,
    string? WorkflowRef,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt);