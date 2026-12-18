namespace GitlabMCP.Contracts.Search;

public sealed record SearchUserListResult(IReadOnlyList<SearchUserSummary> Users, bool Truncated);