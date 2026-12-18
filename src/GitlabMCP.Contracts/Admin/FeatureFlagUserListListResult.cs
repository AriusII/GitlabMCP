namespace GitlabMCP.Contracts.Admin;

public sealed record FeatureFlagUserListListResult(IReadOnlyList<FeatureFlagUserListSummary> UserLists, bool Truncated);