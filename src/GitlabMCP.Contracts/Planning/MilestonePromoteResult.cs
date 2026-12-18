namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record, same reasoning as <see cref="MilestoneDeleteResult" />
///     (<c>IMilestonesClient.PromoteAsync</c> returns no body). Project-scoped only — there is no
///     group-to-higher-scope promotion.
/// </summary>
public sealed record MilestonePromoteResult(long MilestoneId, bool Promoted);