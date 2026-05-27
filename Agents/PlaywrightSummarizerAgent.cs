using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Progress.Observability.Extensions.AI;
using System.Diagnostics;

public static class PlaywrightSummarizerAgent
{
    public static async Task AddPlaywrightSummarizerAgent(this WebApplicationBuilder builder, IChatClient chatClient)
    {
        var playwrightTools = await CreatePlaywrightMcpTools();
        builder.AddAIAgent("playwright", (sp, key) => new ChatClientAgent(
            chatClient,
            name: key,
            instructions: "Open {{requested_page}} and create a summary of the main page content. Use the MCP tools to interact with the web page.",
            tools: playwrightTools
        )
        .AsBuilder()
        .UseOpenTelemetry(sourceName: "Progress.Observability.AgentMonitoring")
        .Build()
        );
    }

    private static async Task<IList<AITool>> CreatePlaywrightMcpTools()
    {
        try
        {
            var playwrightTransport = new StdioClientTransport(new StdioClientTransportOptions
            {
                Name = "Playwright",
                Command = "npx",
                Arguments = ["@playwright/mcp@latest", "--headless"],
            });
            
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var playwrightClient = await McpClient.CreateAsync(playwrightTransport, cancellationToken: cts.Token);
            var playwrightTools = await playwrightClient.ListToolsAsync();
            return new List<AITool>(playwrightTools).AddToolObservability();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to initialize Playwright MCP tools: {ex.Message}");
            return new List<AITool>();
        }
    }
}
