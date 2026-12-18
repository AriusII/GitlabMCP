namespace GitlabMCP.Contracts.Code;

/// <summary>Bare record: <see cref="Deleted" /> is a server-computed bool, no GitLab-authored string involved.</summary>
public sealed record MergedBranchesDeleteResult(bool Deleted);