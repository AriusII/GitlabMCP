namespace GitlabMCP.Contracts.Search;

/// <summary>Slug is caller-supplied (echoed back, not GitLab-authored), so this result is returned bare.</summary>
public sealed record WikiPageDeleteResult(string Slug, bool Deleted);