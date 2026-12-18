using System.Text.Json;
using GitlabMCP.GraphQL.Operations.WorkItems;
using GitlabMCP.GraphQL.Serialization;

namespace GitlabMCP.Tests.GraphQL;

public sealed class WorkItemWidgetEntryTests
{
    [Fact]
    public void WidgetConnections_ParseLabelsAndAssignees()
    {
        const string json = """
                            [
                              {
                                "type": "LABELS",
                                "labels": {
                                  "nodes": [
                                    { "id": "gid://gitlab/Label/1", "title": "bug", "color": "#ff0000" }
                                  ]
                                }
                              },
                              {
                                "type": "ASSIGNEES",
                                "assignees": {
                                  "nodes": [
                                    { "id": "gid://gitlab/User/2", "username": "octocat", "name": "Octocat" }
                                  ]
                                }
                              }
                            ]
                            """;

        var widgets = JsonSerializer.Deserialize(json,
            GitLabGraphQlJsonContext.Default.IReadOnlyListWorkItemWidgetEntry);

        Assert.NotNull(widgets);
        Assert.Equal("bug", widgets[0].Labels!.Nodes![0].Title);
        Assert.Equal("octocat", widgets[1].Assignees!.Nodes![0].Username);
    }
}
