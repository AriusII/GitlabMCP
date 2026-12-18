namespace GitlabMCP.Contracts.Code;

/// <summary>Branch/tag/blame/file projection records (domain "code"). All GitLab-authored — wrap on every tool.</summary>
public sealed record BranchSummary(
    string? Name,
    string? CommitId,
    string? CommitTitle,
    bool? Merged,
    bool? Protected,
    bool? Default,
    string? WebUrl);