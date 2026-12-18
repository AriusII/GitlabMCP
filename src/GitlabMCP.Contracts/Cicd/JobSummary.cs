namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Job/artifact-entry projection records (domain "cicd"). Name/Stage/Ref/Status/FailureReason and the
///     triggering user's username are GitLab-authored or GitLab-controlled, so every tool returning one of
///     these wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record JobSummary(
    long Id,
    string? Status,
    string? Stage,
    string? Name,
    string? Ref,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    double? Duration,
    string? WebUrl,
    bool? AllowFailure,
    double? Coverage,
    string? FailureReason,
    string? TriggeredByUsername,
    long? PipelineId,
    string? CommitShortId,
    long? DownstreamPipelineId);