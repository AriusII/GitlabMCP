namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record, same reasoning as <see cref="BoardDeleteResult" />
///     (<c>IBoardsClient.DeleteListForProjectAsync</c>/<c>DeleteListForGroupAsync</c> return no body).
/// </summary>
public sealed record BoardListDeleteResult(long BoardId, long ListId, bool Deleted);