namespace GitlabMCP.GraphQL.Client;

public sealed class GitLabGraphQlNotFoundException(string message) : GitLabGraphQlException(message);