namespace GitlabMCP.Contracts.Infra;

public sealed record SbomScanResult(
    long Id,
    string? DownloadUrl,
    bool? Throttled,
    int? ProjectThrottlingResetsIn,
    string? AdvisoryDbState);