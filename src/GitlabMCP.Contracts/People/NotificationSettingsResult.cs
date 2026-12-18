namespace GitlabMCP.Contracts.People;

/// <summary>
///     <c>GitLabNotificationSettings</c> spreads 24 grantable event flags across one bool property each;
///     <see cref="EnabledEvents" /> collapses them to the ones actually turned on, via
///     <c>PeopleMapper.EnabledNotificationEvents</c>, the same pattern <see cref="MemberRoleSummary" /> uses
///     for member-role abilities.
/// </summary>
public sealed record NotificationSettingsResult(
    string? Level,
    string? NotificationEmail,
    IReadOnlyList<string> EnabledEvents);