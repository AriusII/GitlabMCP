namespace GitlabMCP.Contracts.Lifecycle;

/// <summary>
///     The underlying <c>SearchRunsAsync</c> library method types its response as a single run rather than a
///     page of them (see its own XML remarks), so at most one matching run is ever surfaced here even when
///     more exist — <c>Run</c> is null when nothing matched.
/// </summary>
public sealed record MlRunSearchResult(MlRunSummary? Run);