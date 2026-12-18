namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     Bare record, same reasoning as <see cref="LabelDeleteResult" />
///     (<c>ILabelsClient.PromoteAsync</c> returns no body). Project-scoped only — there is no
///     group-to-higher-scope promotion.
/// </summary>
public sealed record LabelPromoteResult(string Name, bool Promoted);