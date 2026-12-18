namespace GitlabMCP.Contracts.Cicd;

public sealed record PipelineListResult(IReadOnlyList<PipelineSummary> Pipelines, bool Truncated);