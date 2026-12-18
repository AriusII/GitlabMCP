namespace GitlabMCP.Contracts.Search;

/// <summary>SnippetId is caller-supplied (echoed back, not GitLab-authored), so this result is returned bare.</summary>
public sealed record SnippetDeleteResult(long SnippetId, bool Deleted);