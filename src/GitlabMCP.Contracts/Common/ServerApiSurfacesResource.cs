namespace GitlabMCP.Contracts.Common;

public sealed record ServerApiSurfacesResource(
    IReadOnlyList<ApiSurfaceDescription> Rest,
    IReadOnlyList<ApiSurfaceDescription> GraphQl);