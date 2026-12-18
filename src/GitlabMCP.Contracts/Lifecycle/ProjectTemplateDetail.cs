namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ProjectTemplateDetail(
    string? Key,
    string? Name,
    string? Nickname,
    string? Description,
    string? Content,
    IReadOnlyList<string> Conditions,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> Limitations,
    bool Truncated);