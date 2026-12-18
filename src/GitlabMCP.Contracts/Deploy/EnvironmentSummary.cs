namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Deployment environment projection. Name/description are caller-authored and round-tripped
///     through GitLab, so the tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record EnvironmentSummary(
    long Id,
    string? Name,
    string? Slug,
    string? ExternalUrl,
    string? State,
    string? Tier,
    string? Description);