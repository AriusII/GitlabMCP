namespace GitlabMCP.Contracts.Deploy;

public sealed record FreezePeriodListResult(IReadOnlyList<FreezePeriodSummary> FreezePeriods, bool Truncated);