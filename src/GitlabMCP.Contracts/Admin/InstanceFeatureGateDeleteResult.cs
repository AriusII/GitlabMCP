namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of an instance feature gate delete -- never wrapped.</summary>
public sealed record InstanceFeatureGateDeleteResult(bool Deleted);