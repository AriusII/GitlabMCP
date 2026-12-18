namespace GitlabMCP.Contracts.Code;

/// <summary>One entry from <c>gitlab_list_repository_tree</c> — a file or a subdirectory at a given ref.</summary>
public sealed record TreeItemSummary(
    string? Id,
    string? Name,
    string? Type,
    string? Path,
    string? Mode);