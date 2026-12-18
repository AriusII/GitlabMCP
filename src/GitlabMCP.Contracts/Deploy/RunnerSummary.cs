namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Runner projection. Description/tags/maintenance note are operator-authored free text stored
///     by GitLab, so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerSummary(
    long Id,
    string? Description,
    string? RunnerType,
    string? Status,
    bool? Paused,
    bool? Online,
    bool? IsShared,
    bool? Locked,
    IReadOnlyList<string> TagList,
    string? AccessLevel,
    string? Version,
    string? IpAddress,
    DateTimeOffset? ContactedAt,
    string? MaintenanceNote);