namespace GitlabMCP.Contracts.Common;

/// <summary>Server-authored description of all selectable profiles.</summary>
public sealed record ServerProfilesResource(IReadOnlyList<ProfileDescription> Profiles);