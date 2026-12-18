namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A project's Pages configuration (<c>gitlab_get_pages_settings</c>,
///     <c>gitlab_update_pages_settings</c>) — where the site is served, how it is secured, and what is
///     currently deployed. Every GitLab.Client member is nullable because the pinned spec declares this
///     response with no schema at all; that nullability survives unchanged here. Wraps via
///     <see cref="GitLabContent" /> — <see cref="Url" />/<see cref="PrimaryDomain" /> are GitLab-served text.
/// </summary>
public sealed record PagesSettingsSummary(
    string? Url,
    bool? UniqueDomainEnabled,
    bool? ForceHttps,
    string? PrimaryDomain,
    IReadOnlyList<PagesDeploymentSummary> Deployments);