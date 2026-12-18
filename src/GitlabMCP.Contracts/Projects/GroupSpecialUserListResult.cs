namespace GitlabMCP.Contracts.Projects;

public sealed record GroupSpecialUserListResult(IReadOnlyList<GroupSpecialUserSummary> Users, bool Truncated);