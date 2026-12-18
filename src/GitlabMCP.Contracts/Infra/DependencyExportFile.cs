namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     A finished dependency-list/SBOM export's raw file, base64-encoded — capped at
///     <c>InfraTools.MaxDependencyExportBytes</c>; a file over that limit is refused rather than truncated,
///     same reasoning as <see cref="TerraformStateDocument" /> and <see cref="AttestationBundle" />.
/// </summary>
public sealed record DependencyExportFile(
    string? ContentType,
    long? ContentLengthBytes,
    string? FileName,
    string ContentBase64);