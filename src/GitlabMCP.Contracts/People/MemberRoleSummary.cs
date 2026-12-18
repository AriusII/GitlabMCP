namespace GitlabMCP.Contracts.People;

/// <summary>
///     <c>GitLabMemberRole</c> spreads its ~40 grantable abilities across one bool property per ability;
///     <see cref="EnabledAbilities" /> collapses them to the ones actually turned on, via
///     <c>PeopleMapper.EnabledAbilities</c>, instead of shipping ~40 mostly-false fields per role.
/// </summary>
public sealed record MemberRoleSummary(
    long Id,
    long? GroupId,
    string? Name,
    string? Description,
    int? BaseAccessLevel,
    IReadOnlyList<string> EnabledAbilities);