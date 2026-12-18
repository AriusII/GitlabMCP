namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     The raw attestation bundle, base64-encoded (it is not JSON/text) — capped at
///     <c>InfraTools.MaxAttestationBytes</c>; a bundle over that limit is refused rather than truncated,
///     because a partial signature/provenance bundle verifies as neither valid nor cleanly invalid.
/// </summary>
public sealed record AttestationBundle(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);