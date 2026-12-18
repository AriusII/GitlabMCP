namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Release projection (DEC-011=C). Title/description/author/milestone titles all originate on
///     GitLab, so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ReleaseSummary(
    string? TagName,
    string? Name,
    string? Description,
    DateTimeOffset? ReleasedAt,
    string? AuthorUsername,
    bool? UpcomingRelease,
    IReadOnlyList<string> MilestoneTitles,
    string? WebUrl);