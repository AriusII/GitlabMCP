namespace GitlabMCP.Contracts.Code;

/// <summary>Bare record: <see cref="Unprotected" /> is a server-computed bool, no GitLab-authored string involved.</summary>
public sealed record BranchUnprotectResult(bool Unprotected);