namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     Instance-wide Pages domain view (metadata + certificate expiry only, never the certificate
///     itself). Domain/url are GitLab-stored text, so every tool returning this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record PagesDomainSummary(
    string? Domain,
    string? Url,
    long? ProjectId,
    bool? Verified,
    string? VerificationCode,
    bool? AutoSslEnabled,
    DateTimeOffset? EnabledUntil,
    bool? CertificateExpired,
    DateTimeOffset? CertificateExpiration);