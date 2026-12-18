namespace GitlabMCP.Contracts.Projects;

public sealed record TopicListResult(IReadOnlyList<TopicSummary> Topics, bool Truncated);