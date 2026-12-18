namespace GitlabMCP.Contracts.Admin;

public sealed record ProjectHookListResult(IReadOnlyList<HookSummary> Hooks, bool Truncated);