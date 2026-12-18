namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of a delete -- never wrapped.</summary>
public sealed record LicenseDeleteResult(bool Deleted);