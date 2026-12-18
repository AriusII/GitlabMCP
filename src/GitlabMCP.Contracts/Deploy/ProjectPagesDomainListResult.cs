namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One project-scoped Pages domain as returned by <c>gitlab_list_pages_domains</c> — the same
///     shape as <see cref="PagesDomainDetail" />, listed rather than singular. Domain/url/certificate subject
///     are GitLab-served text, so every tool returning this wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record ProjectPagesDomainListResult(IReadOnlyList<PagesDomainDetail> Domains, bool Truncated);