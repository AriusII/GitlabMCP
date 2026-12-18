namespace GitlabMCP.Contracts.Search;

public sealed record SearchProjectListResult(IReadOnlyList<SearchProjectSummary> Projects, bool Truncated);