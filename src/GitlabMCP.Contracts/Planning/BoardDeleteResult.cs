namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record: both fields are server/caller-supplied scalars, no GitLab-authored string
///     involved (<c>IBoardsClient.DeleteForProjectAsync</c>/<c>DeleteForGroupAsync</c> return no body).
/// </summary>
public sealed record BoardDeleteResult(long BoardId, bool Deleted);