namespace GitlabMCP.Contracts.Search;

/// <summary>
///     One file to create in a new multi-file snippet. An MCP tool *input* type only — never returned — so
///     it carries no GitLab-authored data of its own, but it still needs a <c>[JsonSerializable]</c> entry
///     because a bare tool parameter type is a root lookup against the resolver chain.
/// </summary>
public sealed record SnippetFileInput(
    string FilePath,
    string Content);