namespace GitlabMCP.Contracts.Discussion;

public sealed record NoteListResult(IReadOnlyList<NoteSummary> Notes, bool Truncated);