namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's state-move endpoint returns no body; every field here is either the caller's own validated
///     input or a literal the server produced — no GitLab-authored string, so this is the rare bare-record
///     (unwrapped) case (CLAUDE.md rule 4 / mcp-tool-authoring Step 4).
/// </summary>
public sealed record GroupMemberStateUpdateResult(long UserId, string NewState);