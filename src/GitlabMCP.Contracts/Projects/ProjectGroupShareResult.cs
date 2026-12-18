namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     Bare record: <c>GitLabProjectGroupLink</c> carries only numeric ids, an access-level code and a date —
///     no GitLab-authored string anywhere in it, so this stays outside <c>GitLabContent.Wrap</c>.
/// </summary>
public sealed record ProjectGroupShareResult(
    long? LinkId,
    long? ProjectId,
    long? GroupId,
    int? GroupAccess,
    DateOnly? ExpiresAt,
    bool Unshared);