namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Result of <c>gitlab_unpublish_pages</c>. Carries no GitLab-authored text at all (just a confirmation
///     flag), so this is the bare, unwrapped payload per CLAUDE.md rule 4.
/// </summary>
public sealed record PagesUnpublishResult(bool Unpublished);