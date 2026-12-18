namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One downloadable asset link attached to a release. Title/URL/type all originate on GitLab,
///     so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ReleaseLinkSummary(
    long Id,
    string? Name,
    string? Url,
    string? DirectAssetUrl,
    string? LinkType,
    bool? External);