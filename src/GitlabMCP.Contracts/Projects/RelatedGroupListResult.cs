namespace GitlabMCP.Contracts.Projects;

public sealed record RelatedGroupListResult(IReadOnlyList<RelatedGroupSummary> Groups, bool Truncated);