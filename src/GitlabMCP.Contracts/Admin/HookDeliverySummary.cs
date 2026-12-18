namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     One webhook delivery attempt. <c>RequestHeaders</c>/<c>RequestData</c>/<c>ResponseHeaders</c> are not
///     projected: headers can carry a caller-configured secret verbatim, and the request payload duplicates
///     whatever GitLab event triggered it. <see cref="ResponseBodyPreview" /> is capped at 500 characters.
/// </summary>
public sealed record HookDeliverySummary(
    long Id,
    string? Url,
    string? Trigger,
    string? ResponseStatus,
    string? ResponseBodyPreview,
    bool ResponseBodyTruncated,
    double? ExecutionDurationSeconds,
    string? InternalErrorMessage);