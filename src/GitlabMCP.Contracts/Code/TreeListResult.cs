namespace GitlabMCP.Contracts.Code;

public sealed record TreeListResult(IReadOnlyList<TreeItemSummary> Items, bool Truncated);