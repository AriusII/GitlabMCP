namespace GitlabMCP.Contracts.Admin;

/// <summary><c>Kas*</c> fields are the nested GitLab Agent Server for Kubernetes status.</summary>
public sealed record MetadataSummary(
    string? Version,
    string? Revision,
    bool? Enterprise,
    bool? KasEnabled,
    string? KasVersion,
    string? KasExternalUrl);