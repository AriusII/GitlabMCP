namespace GitlabMCP.Contracts.People;

public sealed record MemberRoleListResult(IReadOnlyList<MemberRoleSummary> Roles, bool Truncated);