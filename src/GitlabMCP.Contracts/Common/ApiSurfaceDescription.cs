namespace GitlabMCP.Contracts.Common;

public sealed record ApiSurfaceDescription(
    string Name,
    string ResourceNamePrefix,
    string ResourceUriPrefix,
    string Purpose);