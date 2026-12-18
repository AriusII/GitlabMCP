namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A runner-controller fleet-management agent. Description is operator-authored free text, so
///     every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerControllerSummary(
    long Id,
    string? Description,
    string? State,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    bool? Connected);