namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A controller token's metadata only — GitLab never returns the secret on creation; rotate it
///     separately to obtain one. <see cref="Description" /> is caller-supplied free text round-tripped
///     through GitLab, so the tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record RunnerControllerTokenSummary(
    long Id,
    long? RunnerControllerId,
    string? Description,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? LastUsedAt);