namespace GitlabMCP.GraphQL.Operations.WorkItems;

public sealed record CreateNoteInput(string NoteableId, string Body, bool? Internal);