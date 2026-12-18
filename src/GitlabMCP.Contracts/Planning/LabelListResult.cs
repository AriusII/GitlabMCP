namespace GitlabMCP.Contracts.Planning;

public sealed record LabelListResult(IReadOnlyList<LabelSummary> Labels, bool Truncated);