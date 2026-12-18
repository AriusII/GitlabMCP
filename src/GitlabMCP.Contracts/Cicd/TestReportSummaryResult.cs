namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Result of <c>gitlab_get_pipeline_test_report</c>. <see cref="Suites" /> is always the per-suite
///     roll-up; <see cref="FailedCases" /> is populated only when the tool's <c>includeFailedCases</c>
///     parameter is true, bounded by its <c>maxFailedCases</c> parameter, and
///     <see cref="FailedCasesTruncated" /> reports whether more failed/errored cases existed than were
///     returned.
/// </summary>
public sealed record TestReportSummaryResult(
    TestReportTotalSummary? Total,
    IReadOnlyList<TestSuiteSummary> Suites,
    IReadOnlyList<TestCaseSummary> FailedCases,
    bool FailedCasesTruncated);