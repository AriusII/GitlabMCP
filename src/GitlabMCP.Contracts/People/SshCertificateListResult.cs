namespace GitlabMCP.Contracts.People;

public sealed record SshCertificateListResult(IReadOnlyList<SshCertificateSummary> Certificates, bool Truncated);