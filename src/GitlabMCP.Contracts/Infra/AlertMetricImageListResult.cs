namespace GitlabMCP.Contracts.Infra;

public sealed record AlertMetricImageListResult(IReadOnlyList<AlertMetricImageSummary> Images, bool Truncated);