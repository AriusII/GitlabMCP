namespace GitlabMCP.Contracts.Projects;

public sealed record ProjectUploadLinkResult(long Id, string? Alt, string? Url, string? FullPath, string? Markdown);