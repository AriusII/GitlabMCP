namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One machine (manager) registered behind a runner registration. Version/platform/architecture
///     are self-reported by the runner process and stored by GitLab, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerManagerSummary(
    long Id,
    string? SystemId,
    string? Version,
    string? Revision,
    string? Platform,
    string? Architecture,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ContactedAt,
    string? IpAddress,
    string? Status,
    string? JobExecutionStatus);