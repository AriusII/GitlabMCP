namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Pipeline projection records (domain "cicd"). Ref/Sha/Status/Source/Name and the triggering user's
///     username are all GitLab-authored or GitLab-controlled text, so every tool returning one of these
///     wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record PipelineSummary(
    long Id,
    long? Iid,
    long? ProjectId,
    string? Sha,
    string? Ref,
    string? Status,
    string? Source,
    string? Name,
    string? WebUrl,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    double? Duration,
    double? Coverage,
    string? TriggeredByUsername);