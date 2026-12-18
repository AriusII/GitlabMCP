namespace GitlabMCP.Contracts.Common;

/// <summary>One row of the server profile table exposed by <c>gitlab-mcp://server/profiles</c>.</summary>
public sealed record ProfileDescription(string Profile, string Persona, string Scope);