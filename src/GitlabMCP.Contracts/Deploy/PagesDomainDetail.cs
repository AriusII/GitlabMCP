namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     A single project's Pages domain, as returned right after creation. Never carries the raw
///     certificate or private key text — only the certificate's subject and expiry.
/// </summary>
public sealed record PagesDomainDetail(
    string? Domain,
    string? Url,
    bool? Verified,
    string? VerificationCode,
    bool? AutoSslEnabled,
    DateTimeOffset? EnabledUntil,
    bool? CertificateExpired,
    string? CertificateSubject);