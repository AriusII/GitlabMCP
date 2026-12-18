namespace GitlabMCP.Contracts.People;

public sealed record PersonalAccessTokenListResult(IReadOnlyList<PersonalAccessTokenSummary> Tokens, bool Truncated);