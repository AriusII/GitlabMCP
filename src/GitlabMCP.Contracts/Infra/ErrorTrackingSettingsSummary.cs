namespace GitlabMCP.Contracts.Infra;

public sealed record ErrorTrackingSettingsSummary(
    bool? Active,
    string? ProjectName,
    string? SentryExternalUrl,
    string? ApiUrl,
    bool? Integrated);