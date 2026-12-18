namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of a webhook delete -- never wrapped.</summary>
public sealed record HookDeleteResult(bool Deleted);