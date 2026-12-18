namespace GitlabMCP.Contracts.Search;

/// <summary>
///     One file change to apply to an existing multi-file snippet via <c>gitlab_update_snippet</c>. An MCP
///     tool *input* type only — never returned — so it carries no GitLab-authored data of its own, but it
///     still needs a <c>[JsonSerializable]</c> entry because a bare tool parameter type is a root lookup
///     against the resolver chain.
/// </summary>
public sealed record UpdateSnippetFileInput(
    string Action,
    string FilePath,
    string? PreviousPath = null,
    string? Content = null);