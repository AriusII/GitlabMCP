namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     One failed or errored test case, returned only when the caller asks for
///     <c>includeFailedCases</c> — see <see cref="TestReportSummaryResult" />. <see cref="SystemOutput" />
///     and <see cref="StackTrace" /> are each capped per case (see
///     <c>TestReportMapper.MaxCapturedTextPreviewChars</c>) — a captured-output or stack-trace blob is
///     otherwise unbounded, and up to <c>maxFailedCases</c> (default 20, max 100) of these can be returned
///     in one call, so leaving both uncapped could fill the model's context window on their own;
///     <see cref="SystemOutputTruncated" />/<see cref="StackTraceTruncated" /> report whether each was cut.
/// </summary>
public sealed record TestCaseSummary(
    string? Status,
    string? Name,
    string? ClassName,
    string? File,
    double? ExecutionTime,
    string? SystemOutput,
    bool SystemOutputTruncated,
    string? StackTrace,
    bool StackTraceTruncated);