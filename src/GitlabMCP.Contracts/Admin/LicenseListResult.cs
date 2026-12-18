namespace GitlabMCP.Contracts.Admin;

public sealed record LicenseListResult(IReadOnlyList<LicenseSummary> Licenses, bool Truncated);