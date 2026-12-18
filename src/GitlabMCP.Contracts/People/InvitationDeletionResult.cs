namespace GitlabMCP.Contracts.People;

/// <summary>
///     Deleting an invitation returns no body; <see cref="Email" /> is the caller's own input, not
///     GitLab-authored text, so this is the rare bare-record case (mcp-tool-authoring Step 4).
/// </summary>
public sealed record InvitationDeletionResult(string Email);