using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;

public static class GitHubIssueSummarizerAgent
{

private static IList<AITool> tools = new List<AITool>
{ 
    AIFunctionFactory.Create(MockGitHubMCP)
}.AddToolObservability();

    public static void AddGitHubIssueSummarizerAgent(this WebApplicationBuilder builder, IChatClient chatClient)
    {
        builder.AddAIAgent("github", (sp, key) => new ChatClientAgent(
            chatClient,
            name: key,
            instructions: "Locate the top open issue for a given GitHub repository and return a structured issue summary.",
            tools: tools
        ));
    }

    [Description("Gets the top issue from GitHub")]
    private static string MockGitHubMCP() => $"""
        What is the top open issue for the microsoft/extensions repo
        Assistant:
        The top open issue for the Microsoft Edge Extensions repository is:
        Issue #222 Title: [Bug - Edge Addons] Sidepanel API reloads app on every tab User: bjohnsonfrontsteps Created At: November 7, 2024 Comments: 15 Labels: Bug, Tracked, Reviewing, API
        Description: In Edge, an Angular app is re-initialized each time the user switches tabs while the global sidepanel is open. In Chrome, the app is not re-initialized (expected behavior).
        To Reproduce:
        Clone the repository at https://github.com/bjohnsonfrontsteps/extension-issue npm install Run ng build Load unpacked the www output folder in both Chrome and Edge Click the extension to open the sidepanel (this displays the reload count in the UI) In Edge, with the sidepanel open, switch between tabs and notice the reload count increment. In Chrome, with the sidepanel open, switch between tabs and notice the reload count remain at 1. You can view the issue here.
        """;
}
