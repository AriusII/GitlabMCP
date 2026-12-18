namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     A project or group Debian (APT) repository distribution/codename (<c>GitLabDebianDistribution</c>).
///     Codename, suite and description are GitLab-authored (set by whoever configured the distribution), so
///     every tool returning this wraps via <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record DebianDistributionSummary(
    long Id,
    string? Codename,
    string? Suite,
    string? Origin,
    string? Label,
    string? Version,
    string? Description,
    IReadOnlyList<string> Components,
    IReadOnlyList<string> Architectures);