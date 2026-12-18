namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     A project's package protection rule (<c>GitLabPackageProtectionRule</c>) — which package name pattern,
///     by format, only roles at or above the stated levels may push or delete. The pattern is
///     caller/maintainer-authored text round-tripped through GitLab, so every tool returning this wraps via
///     <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record PackageProtectionRuleSummary(
    long Id,
    long? ProjectId,
    string? PackageNamePattern,
    string? PackageType,
    string? MinimumAccessLevelForPush,
    string? MinimumAccessLevelForDelete);