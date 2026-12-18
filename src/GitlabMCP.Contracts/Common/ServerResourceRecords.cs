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

/// <summary>One row of the server profile table exposed by <c>gitlab-mcp://server/profiles</c>.</summary>
public sealed record ProfileDescription(string Profile, string Persona, string Scope);

/// <summary>Server-authored description of all selectable profiles.</summary>
public sealed record ServerProfilesResource(IReadOnlyList<ProfileDescription> Profiles);

public sealed record ApiSurfaceDescription(
    string Name,
    string ResourceNamePrefix,
    string ResourceUriPrefix,
    string Purpose);

public sealed record ServerApiSurfacesResource(
    IReadOnlyList<ApiSurfaceDescription> Rest,
    IReadOnlyList<ApiSurfaceDescription> GraphQl);