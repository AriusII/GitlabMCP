namespace GitlabMCP.Contracts.People;

public sealed record ServiceAccountListResult(IReadOnlyList<ServiceAccountSummary> Accounts, bool Truncated);