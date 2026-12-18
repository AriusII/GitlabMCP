namespace GitlabMCP.Contracts.Planning;

public sealed record ResourceGroupListResult(IReadOnlyList<ResourceGroupSummary> ResourceGroups, bool Truncated);