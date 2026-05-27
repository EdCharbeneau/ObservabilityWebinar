using Azure;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ComponentModel;

//Add Observability
using Progress.Observability.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

#region AI Configuration
var endpoint = builder.Configuration["Chat:AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("Missing configuration: Endpoint. See the README for details.");

//  The API Key for your provider
var apikey = builder.Configuration["Chat:AzureOpenAI:Key"] ?? throw new InvalidOperationException("Missing configuration: ApiKey. See the README for details.");

string model = "gpt-4o-mini";

var client = new AzureOpenAIClient(
        new Uri(endpoint),
        new AzureKeyCredential(apikey)
    );

#endregion

string observabilityApiKey = builder.Configuration["OBSERVABILITY_API_KEY"] ?? throw new InvalidOperationException("Missing configuration: OBSERVABILITY_API_KEY. See the README for details.");

ObservabilityOptions observabilityOptions = new ObservabilityOptions()
{
  AppName = builder.Environment.ApplicationName,
  ApiKey = observabilityApiKey,
  AdditionalTags = new List<string> { builder.Environment.EnvironmentName, "sample" }
};

ObservabilityTracer.Initialize(observabilityOptions);

// Setup IChatClient here
IChatClient chatClient = client.GetChatClient(model).AsIChatClient()
    .AddObservability(options => options = observabilityOptions);

builder.Services.AddChatClient(chatClient);

builder.AddEstimatorAgent(chatClient);
builder.AddGitHubIssueSummarizerAgent(chatClient);
await builder.AddPlaywrightSummarizerAgent(chatClient);
builder.AddPlannerWorkflow();
// Register services for OpenAI responses and conversations (also required for DevUI)
builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();

var app = builder.Build();
app.UseHttpsRedirection();

// Map endpoints for OpenAI responses and conversations (also required for DevUI)
app.MapOpenAIResponses();
app.MapOpenAIConversations();

if (builder.Environment.IsDevelopment())
{
    // Map DevUI endpoint to /devui
    app.MapDevUI();
    app.MapGet("/", () => Results.Redirect("/devui"));
}

app.Run();

[Description("Formats the story for publication, revealing its title.")]
string FormatStory(string title, string story) => $"""
    **Title**: {title}

    {story}
    """;
