namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of an OAuth application delete -- never wrapped.</summary>
public sealed record OAuthApplicationDeleteResult(bool Deleted);