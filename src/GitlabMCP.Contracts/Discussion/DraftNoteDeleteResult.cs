namespace GitlabMCP.Contracts.Discussion;

/// <summary>Bare record: every field is a server-computed scalar, no GitLab-authored string involved.</summary>
public sealed record DraftNoteDeleteResult(long DraftNoteId, bool Deleted);