namespace GitlabMCP.Contracts.Deploy;

/// <summary>Confirms a freeze period was deleted. All-scalar bare-record result.</summary>
public sealed record FreezePeriodDeleteResult(long FreezePeriodId, bool Deleted);