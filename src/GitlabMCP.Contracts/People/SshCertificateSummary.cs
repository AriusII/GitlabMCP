namespace GitlabMCP.Contracts.People;

public sealed record SshCertificateSummary(long Id, string? Title, string? Key, DateTimeOffset? CreatedAt);