namespace GitlabMCP.Contracts.Discussion;

public sealed record DraftNoteListResult(IReadOnlyList<DraftNoteSummary> DraftNotes, bool Truncated);