namespace GitlabMCP.Contracts.People;

/// <summary>
///     Every field is a bool preference flag GitLab returns as a plain member, never free text, so this is
///     the rare bare-record (unwrapped) case (CLAUDE.md rule 4 / mcp-tool-authoring Step 4).
/// </summary>
public sealed record UserPreferencesResult(
    bool? ViewDiffsFileByFile,
    bool? ShowWhitespaceInDiffs,
    bool? PassUserIdentitiesToCiJwt,
    bool? PolicyAdvancedEditor);