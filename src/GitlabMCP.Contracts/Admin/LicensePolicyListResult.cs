namespace GitlabMCP.Contracts.Admin;

public sealed record LicensePolicyListResult(IReadOnlyList<LicensePolicySummary> Policies, bool Truncated);