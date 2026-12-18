namespace GitlabMCP.GraphQL.Client;

public sealed class GitLabGraphQlForbiddenException(string message) : GitLabGraphQlException(message);