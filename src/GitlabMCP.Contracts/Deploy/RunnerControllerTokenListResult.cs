namespace GitlabMCP.Contracts.Deploy;

public sealed record RunnerControllerTokenListResult(
    IReadOnlyList<RunnerControllerTokenSummary> Tokens,
    bool Truncated);