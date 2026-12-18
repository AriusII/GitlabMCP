namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     A Terraform state document, base64-encoded (it is JSON, but treated as opaque bytes rather than
///     re-parsed) — capped at <c>InfraTools.MaxTerraformStateBytes</c>; a document over that limit is
///     refused rather than truncated, because a partial state file cannot be safely inspected or re-applied.
/// </summary>
public sealed record TerraformStateDocument(
    string StateName,
    long? Serial,
    string? ContentType,
    long? ContentLengthBytes,
    string ContentBase64);