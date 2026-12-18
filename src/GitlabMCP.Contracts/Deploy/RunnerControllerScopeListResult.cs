namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerControllerScopeListResult(
    IReadOnlyList<RunnerControllerScopeSummary> Scopes,
    bool Truncated);