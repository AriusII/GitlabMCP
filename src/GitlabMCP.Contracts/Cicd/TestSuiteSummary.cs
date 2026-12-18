namespace GitlabMCP.Contracts.Cicd;

/// <summary>One test suite's roll-up within a pipeline's test report.</summary>
public sealed record TestSuiteSummary(
    string? Name,
    double? TotalTime,
    int? TotalCount,
    int? SuccessCount,
    int? FailedCount,
    int? SkippedCount,
    int? ErrorCount,
    string? SuiteError);