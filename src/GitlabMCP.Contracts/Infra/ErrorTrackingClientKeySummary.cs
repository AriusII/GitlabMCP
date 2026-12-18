namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     <see cref="PublicKey" /> and <see cref="SentryDsn" /> are, by design, the public half of the
///     project/client-key pair error-reporting clients embed to know where to send errors — not a
///     credential in the closed-list sense (CLAUDE.md rule 5): they authorize submitting error events, not
///     reading or acting on anything.
/// </summary>
public sealed record ErrorTrackingClientKeySummary(
    long Id,
    bool? Active,
    string? PublicKey,
    string? SentryDsn);