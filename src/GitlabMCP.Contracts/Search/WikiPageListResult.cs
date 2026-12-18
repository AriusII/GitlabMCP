namespace GitlabMCP.Contracts.Search;

public sealed record WikiPageListResult(IReadOnlyList<WikiPageSummary> Pages, bool Truncated);