namespace GitlabMCP.Contracts.Infra;

public sealed record AlertMetricImageDeleteResult(long AlertIid, long MetricImageId, bool Deleted);