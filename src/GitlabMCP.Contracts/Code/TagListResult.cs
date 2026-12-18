namespace GitlabMCP.Contracts.Code;

public sealed record TagListResult(IReadOnlyList<TagSummary> Tags, bool Truncated);