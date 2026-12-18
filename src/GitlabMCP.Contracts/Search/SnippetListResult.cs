namespace GitlabMCP.Contracts.Search;

public sealed record SnippetListResult(IReadOnlyList<SnippetSummary> Snippets, bool Truncated);