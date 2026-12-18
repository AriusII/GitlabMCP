namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Confirms an environment (project scope) or deployment tier (group scope) was unprotected.
///     <see cref="Name" /> is the caller-supplied identifier being confirmed, not GitLab-authored text, so
///     this is the rare all-scalar bare-record result (mcp-tool-authoring Step 4) — matching the precedent
///     set by e.g. <c>LabelDeleteResult</c>/<c>WikiPageDeleteResult</c> elsewhere in this codebase.
/// </summary>
public sealed record EnvironmentUnprotectResult(string Name, bool Unprotected);