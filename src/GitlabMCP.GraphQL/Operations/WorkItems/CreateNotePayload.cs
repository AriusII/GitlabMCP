namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record CreateNotePayload(NoteNode? Note, IReadOnlyList<string> Errors);