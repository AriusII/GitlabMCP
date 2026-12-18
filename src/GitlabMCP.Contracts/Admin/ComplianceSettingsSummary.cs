namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     The instance's centralized security policies (CSP) namespace setting. The sole field is a
///     server-computed id -- never wrapped.
/// </summary>
public sealed record ComplianceSettingsSummary(long? CspNamespaceId);