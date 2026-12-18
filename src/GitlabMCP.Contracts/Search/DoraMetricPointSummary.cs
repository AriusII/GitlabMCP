namespace GitlabMCP.Contracts.Search;

/// <summary>
///     One point parsed out of the untyped JSON array GitLab's DORA metrics endpoints return (the library
///     types the whole response as <c>JsonElement</c> — no declared schema). <see cref="Date" /> is
///     GitLab-computed text, so the tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record DoraMetricPointSummary(string? Date, double? Value);