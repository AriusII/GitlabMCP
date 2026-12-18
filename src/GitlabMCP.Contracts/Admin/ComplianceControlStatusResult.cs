namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation that a compliance control status was reported -- never wrapped.</summary>
public sealed record ComplianceControlStatusResult(bool Reported);