namespace GitlabMCP.Contracts.Admin;

/// <summary>All-scalar confirmation of an integration disable -- never wrapped.</summary>
public sealed record IntegrationDisableResult(bool Disabled);