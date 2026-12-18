namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     A resource group plus its live occupancy: which job currently holds it (null when idle —
///     nothing holds a resource group most of the time) and which jobs are queued behind it, in the order
///     the process mode will release them.
/// </summary>
public sealed record ResourceGroupDetail(
    long Id,
    string? Key,
    string? ProcessMode,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    JobSummary? CurrentJob,
    IReadOnlyList<JobSummary> UpcomingJobs,
    bool UpcomingJobsTruncated);