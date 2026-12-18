namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     One column of an issue board — a plain list, a label list, a milestone list or an
///     iteration list, distinguished by which of <see cref="LabelName" />/<see cref="MilestoneTitle" />/
///     <see cref="IterationTitle" /> is non-null.
/// </summary>
public sealed record BoardColumnSummary(
    long Id,
    int? Position,
    string? LabelName,
    string? MilestoneTitle,
    string? IterationTitle,
    string? LimitMetric,
    int? MaxIssueCount,
    int? MaxIssueWeight);