namespace GitlabMCP.Contracts.Admin;

public sealed record SystemHookListResult(IReadOnlyList<HookSummary> Hooks, bool Truncated);