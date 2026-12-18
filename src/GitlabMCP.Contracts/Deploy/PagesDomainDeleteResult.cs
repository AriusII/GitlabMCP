namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     <see cref="Domain" /> is the caller-supplied hostname being confirmed, not GitLab-authored
///     text, so this is the rare all-scalar bare-record result (mcp-tool-authoring Step 4).
/// </summary>
public sealed record PagesDomainDeleteResult(string Domain, bool Deleted);