namespace GitlabMCP.Contracts.MergeRequests;

public sealed record MergeRequestPipelineListResult(IReadOnlyList<PipelineSummary> Pipelines, bool Truncated);