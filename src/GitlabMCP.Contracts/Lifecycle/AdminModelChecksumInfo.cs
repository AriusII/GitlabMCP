namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AdminModelChecksumInfo(
    string? Checksum,
    string? LastChecksum,
    string? ChecksumState,
    string? ChecksumRetryCount,
    string? ChecksumRetryAt,
    string? ChecksumFailure);