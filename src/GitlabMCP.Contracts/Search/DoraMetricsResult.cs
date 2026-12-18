namespace GitlabMCP.Contracts.Search;

/// <summary><see cref="Scope" /> and <see cref="Metric" /> are the caller's own validated input, echoed back for context.</summary>
public sealed record DoraMetricsResult(
    string Scope,
    string Metric,
    IReadOnlyList<DoraMetricPointSummary> Points,
    bool Truncated);