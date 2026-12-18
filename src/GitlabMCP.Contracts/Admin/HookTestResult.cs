namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation that a webhook test delivery was fired -- never wrapped.</summary>
public sealed record HookTestResult(bool Triggered);