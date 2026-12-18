namespace GitlabMCP.Contracts.People;

public sealed record EnterpriseUserListResult(IReadOnlyList<EnterpriseUserSummary> Users, bool Truncated);