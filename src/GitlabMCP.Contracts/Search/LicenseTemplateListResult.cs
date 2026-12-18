namespace GitlabMCP.Contracts.Search;

public sealed record LicenseTemplateListResult(IReadOnlyList<LicenseTemplateSummary> Templates, bool Truncated);