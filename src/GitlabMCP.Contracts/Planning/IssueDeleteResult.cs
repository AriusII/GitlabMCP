namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record: both fields are server/caller-supplied scalars, no GitLab-authored string
///     involved (<c>IIssuesClient.DeleteAsync</c> returns no body).
/// </summary>
public sealed record IssueDeleteResult(long Iid, bool Deleted);