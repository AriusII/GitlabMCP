namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     <see cref="TagName" /> is the caller-supplied identifier being confirmed, not GitLab-authored
///     text, so this is the rare all-scalar bare-record result (mcp-tool-authoring Step 4).
/// </summary>
public sealed record ReleaseDeleteResult(string TagName, bool Deleted);