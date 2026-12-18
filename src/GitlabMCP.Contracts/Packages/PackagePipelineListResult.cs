namespace GitlabMCP.Contracts.Packages;

public sealed record PackagePipelineListResult(IReadOnlyList<PackagePipelineSummary> Pipelines, bool Truncated);