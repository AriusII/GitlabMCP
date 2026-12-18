namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of a feature flag user list delete -- never wrapped.</summary>
public sealed record FeatureFlagUserListDeleteResult(bool Deleted);