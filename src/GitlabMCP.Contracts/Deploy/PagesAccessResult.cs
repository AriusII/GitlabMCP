namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Result of <c>gitlab_check_pages_access</c>. GitLab answers this check with an empty 200 or throws
///     (<c>GitLabForbiddenException</c>/<c>GitLabNotFoundException</c>) rather than returning a body, so
///     <see cref="CanView" /> is derived by the tool from which of those happened. Carries no GitLab-authored
///     text at all, so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record PagesAccessResult(bool CanView);