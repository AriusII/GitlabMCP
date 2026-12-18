namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     Projection records for the "admin" domain (instance administration, webhooks, integrations, audit,
///     feature flags, license policies, background migrations). Every string here can originate from GitLab
///     (branding text, hook URLs, integration titles, audit event names, …) so every tool returning these
///     wraps via <see cref="GitLabContent" />.
///     Deliberately never projected, per CLAUDE.md rule 5: <c>GitLabIntegration.Properties</c> (a raw
///     property bag that legitimately holds third-party credentials -- Jira passwords, Slack webhook
///     tokens, Datadog API keys), <c>GitLabAuditEvent.Details</c> (an unbounded raw property bag whose
///     shape GitLab does not document per event type), and <c>GitLabHookUrlVariable.Value</c> /
///     <c>GitLabHookCustomHeader.Value</c> (GitLab itself never echoes these back non-null, but the member
///     is skipped by construction rather than trusted to stay null).
/// </summary>

// --- Instance appearance (IInstanceClient) ---
public sealed record InstanceAppearanceSummary(
    string? Title,
    string? Description,
    string? PwaName,
    string? PwaShortName,
    string? PwaDescription,
    string? LogoUrl,
    string? PwaIconUrl,
    string? HeaderLogoUrl,
    string? FaviconUrl,
    string? NewProjectGuidelines,
    string? MemberGuidelines,
    string? ProfileImageGuidelines,
    string? HeaderMessage,
    string? FooterMessage,
    string? MessageBackgroundColor,
    string? MessageFontColor,
    bool? EmailHeaderAndFooterEnabled,
    string? SiteName);

// --- Instance metadata, statistics and settings (IInstanceClient) ---

// --- Licenses (ILicensesClient) ---

// --- System hooks (ISystemHooksClient) ---

// --- Feature flags (IFeatureFlagsClient) ---

// --- License policies (ILicensesClient) ---

// --- Integrations (IIntegrationsClient) ---

// --- Background migrations (IBackgroundMigrationsClient) ---

// --- Audit events (IAuditEventsClient) ---

// --- Webhook delivery logs (IProjectHooksClient / IGroupHooksClient) ---

// --- Webhooks (IProjectHooksClient / IGroupHooksClient / ISystemHooksClient) ---

// ---- backlog-split/admin/part-3.json below ----

// --- Instance features (IFeaturesClient) -- GitLab's own Flipper development flags, distinct from a
// project's feature flags (IFeatureFlagsClient, below). Reading and writing them requires instance
// administrator access. ---

// --- Project feature flags (IFeatureFlagsClient) ---

// --- Integrations disable (IIntegrationsClient) ---

// --- Platform integrations (IPlatformIntegrationsClient) ---

// ---- backlog-split/admin/part-4.json below ----

// --- Feature flag user list writes (IFeatureFlagsClient) ---

// --- OAuth applications (IApplicationsClient) ---

// --- Broadcast messages (IBroadcastMessagesClient) ---

// --- Sidekiq admin (ISidekiqClient) ---

// ---- backlog-split/admin/part-5.json below ----

// --- Usage data / internal event tracking (IUsageDataClient) ---

// --- Admin migrations (IAdminMigrationsClient) ---

// --- Compliance settings (IComplianceSettingsClient) ---