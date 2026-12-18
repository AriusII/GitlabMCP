namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlModelListResult(IReadOnlyList<MlModelSummary> Models, bool Truncated);