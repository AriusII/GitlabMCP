namespace GitlabMCP.Contracts.Common;

/// <summary>
///     Server-authored, non-GitLab structural data for the "gitlab-mcp://server/info" resource (DEC-029).
///     Never wrapped via <see cref="GitLabContent" /> — nothing here originates from GitLab, so the
///     untrusted-content envelope would misrepresent it as untrusted input it is not.
/// </summary>
public sealed record ServerInfoResource(
    string Profile,
    string Version,
    string GitLabBaseAddress,
    DateTimeOffset ServerTimeUtc);