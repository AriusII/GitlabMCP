namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record: both fields are server/caller-supplied scalars, no GitLab-authored string
///     involved (<c>IMilestonesClient.DeleteAsync</c>/<c>DeleteForGroupAsync</c> return no body).
/// </summary>
public sealed record MilestoneDeleteResult(long MilestoneId, bool Deleted);