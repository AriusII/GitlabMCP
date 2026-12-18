namespace GitlabMCP.Contracts.Admin;

public sealed record GroupHookListResult(IReadOnlyList<HookSummary> Hooks, bool Truncated);