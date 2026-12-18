namespace GitlabMCP.Contracts.People;

/// <summary>
///     GitLab's delete-service-account endpoints return no body; every field here is the caller's own input
///     (<see cref="Scope" /> is one of the tool's own literals, "project" or "group"), so this is the rare
///     bare-record case (CLAUDE.md rule 4 / mcp-tool-authoring Step 4).
/// </summary>
public sealed record ServiceAccountDeletionResult(long UserId, string Scope, bool HardDelete);