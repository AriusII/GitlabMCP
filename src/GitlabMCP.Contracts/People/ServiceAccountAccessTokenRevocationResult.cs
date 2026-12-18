namespace GitlabMCP.Contracts.People;

public sealed record ServiceAccountAccessTokenRevocationResult(long UserId, long TokenId);