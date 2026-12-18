namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Full projection of one board, including its lists — unlike <see cref="BoardSummary" />, which
///     only carries a count. Returned by <c>gitlab_get_board</c>.
/// </summary>
public sealed record BoardDetail(
    long Id,
    string? Name,
    int? Weight,
    bool? HideBacklogList,
    bool? HideClosedList,
    IReadOnlyList<BoardColumnSummary> Lists);