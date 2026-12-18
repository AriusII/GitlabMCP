namespace GitlabMCP.GraphQL.Client;

public sealed class GitLabGraphQlServerException(string message) : GitLabGraphQlException(message);