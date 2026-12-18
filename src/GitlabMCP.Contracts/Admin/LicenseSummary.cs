namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     <see cref="LicenseeName" />/<see cref="LicenseeCompany" /> are extracted from GitLab's untyped
///     <c>Licensee</c> object; the licensee's contact email is deliberately not projected. The license key
///     itself is never returned by GitLab and therefore never appears here. <see cref="ActiveUsers" /> is
///     null on entries that came from <c>gitlab_list_licenses</c> -- GitLab's listing endpoint omits it.
/// </summary>
public sealed record LicenseSummary(
    long Id,
    string? Plan,
    DateTimeOffset? CreatedAt,
    DateOnly? StartsAt,
    DateOnly? ExpiresAt,
    int? HistoricalMax,
    int? MaximumUserCount,
    string? LicenseeName,
    string? LicenseeCompany,
    bool? Expired,
    int? Overage,
    int? UserLimit,
    int? ActiveUsers);