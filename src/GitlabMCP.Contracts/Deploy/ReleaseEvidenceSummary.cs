namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One compliance evidence snapshot collected for a release. <see cref="FilepathUrl" /> is a
///     GitLab-hosted URL, so every tool returning a record containing this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record ReleaseEvidenceSummary(string? Sha, string? FilepathUrl, DateTimeOffset? CollectedAt);