namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     One gate on an instance feature. <see cref="Value" /> is the gate's raw value rendered as text --
///     depending on <see cref="Key" /> it may be a bool, an integer percentage, or a comma-separated list of
///     qualifying actor ids -- via <c>JsonElement.ToString()</c>, which returns a bare string for a JSON
///     string value and the raw JSON text for every other kind.
/// </summary>
public sealed record FeatureGateSummary(string? Key, string? Value);