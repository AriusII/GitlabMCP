namespace GitlabMCP.Contracts.Projects;

public sealed record BadgeSummary(
    long Id,
    string? Name,
    string? LinkUrl,
    string? ImageUrl,
    string? RenderedLinkUrl,
    string? RenderedImageUrl,
    string? Kind);