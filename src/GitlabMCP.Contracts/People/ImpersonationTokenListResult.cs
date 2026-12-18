namespace GitlabMCP.Contracts.People;

public sealed record ImpersonationTokenListResult(IReadOnlyList<ImpersonationTokenSummary> Tokens, bool Truncated);