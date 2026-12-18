namespace GitlabMCP.Contracts.Projects;

/// <summary>
///     <see cref="Value" /> is GitLab's opaque, caller-defined attribute value (DEC — reviewed exception to
///     the "no bare .Value" grep rule in mcp-untrusted-content Step 3: this tool's entire purpose is
///     reading/writing that value, it is not a credential field, and it is distinct from
///     <c>GitLabVariable.Value</c> / <c>*WithSecret.Token</c>, which remain forbidden).
/// </summary>
public sealed record CustomAttributeSummary(string Key, string? Value);