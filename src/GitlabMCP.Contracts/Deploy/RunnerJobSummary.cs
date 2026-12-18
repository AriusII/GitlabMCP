namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A job a runner is processing or has processed. Name/ref/stage are GitLab-authored text, so
///     every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerJobSummary(
    long Id,
    string? Status,
    string? Stage,
    string? Name,
    string? Ref,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    double? Duration,
    string? WebUrl);