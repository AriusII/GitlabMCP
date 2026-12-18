namespace GitlabMCP.Contracts.People;

public sealed record UserListResult(IReadOnlyList<EnterpriseUserSummary> Users, bool Truncated);