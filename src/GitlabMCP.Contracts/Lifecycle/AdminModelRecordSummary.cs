namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AdminModelRecordSummary(
    string? ModelClass,
    string? RecordIdentifierJson,
    DateTimeOffset? CreatedAt,
    long? FileSizeBytes,
    AdminModelChecksumInfo? ChecksumInformation);