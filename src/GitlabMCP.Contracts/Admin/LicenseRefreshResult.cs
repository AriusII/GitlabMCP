namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar result of a billable-user recalculation -- never wrapped.</summary>
public sealed record LicenseRefreshResult(bool Success);