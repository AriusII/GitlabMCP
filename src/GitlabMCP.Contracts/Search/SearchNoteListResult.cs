namespace GitlabMCP.Contracts.Search;

public sealed record SearchNoteListResult(IReadOnlyList<SearchNoteSummary> Notes, bool Truncated);