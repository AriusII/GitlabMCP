namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ProjectTemplateListResult(IReadOnlyList<ProjectTemplateSummary> Templates, bool Truncated);