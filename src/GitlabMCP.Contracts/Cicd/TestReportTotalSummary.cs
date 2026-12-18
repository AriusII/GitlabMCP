namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     Test report projection records (domain "cicd"), used by <c>gitlab_get_pipeline_test_report</c>.
///     Test/suite names, failure output and stack traces are GitLab-authored/CI-log-authored text, so the
///     tool wraps via <see cref="GitLabContent" />.
/// </summary>
public sealed record TestReportTotalSummary(
    double? Time,
    int? Count,
    int? Success,
    int? Failed,
    int? Skipped,
    int? Error,
    string? SuiteError);