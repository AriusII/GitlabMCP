namespace GitlabMCP.GraphQL.Models;

public sealed record Edge<TNode>(TNode Node, string Cursor);