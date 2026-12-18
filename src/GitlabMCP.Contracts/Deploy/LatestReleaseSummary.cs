namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     The project's latest release, resolved without knowing its tag name in advance. Parsed out
///     of GitLab's undocumented permalink JSON body (see <c>IReleasesClient.GetLatestReleaseAsync</c>'s own
///     remarks) rather than the library's typed <see cref="ReleaseSummary" /> shape. Every field originates
///     on GitLab, so every tool returning a record containing this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record LatestReleaseSummary(
    string? TagName,
    string? Name,
    string? Description,
    DateTimeOffset? ReleasedAt,
    string? AuthorUsername,
    bool? UpcomingRelease,
    string? WebUrl);