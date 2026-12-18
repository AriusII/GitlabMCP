namespace GitlabMCP.Contracts.People;

public sealed record ResourceAccessTokenListResult(IReadOnlyList<ResourceAccessTokenSummary> Tokens, bool Truncated);