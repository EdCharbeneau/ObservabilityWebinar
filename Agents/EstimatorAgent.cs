using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Progress.Observability.Extensions.AI;

public static class EstimatorAgent
{
    public static void AddEstimatorAgent(this WebApplicationBuilder builder, IChatClient chatClient)
    {
        builder.AddAIAgent("estimator", (sp, key) => new ChatClientAgent(
            chatClient,
            instructions:
            """
            Goal: Produce a detailed time estimate and task breakdown for fixing the reported bug.
            Input: issue_summary (from Agent 1), codebase_context (optional string describing framework/language; default: Angular/Edge extension)
            Instructions:
            - Provide a concise rationale for the estimate referencing likely activities: investigation, implementation, code review, cross-browser testing, QA verification, and documentation.
            - For each activity, give a time range in hours (e.g., Investigation: 2–4 hours).
            - Sum the ranges to produce a total_estimate_min and total_estimate_max.
            - State key assumptions that could change the estimate (e.g., unfamiliar code, flaky repro, need for design review).
            Output format: Plain text with a short table-like list: activity — min–max hours; then totals and assumptions.
            Only return the table and nothing else.
            """,
            name: key,
            description: "Agent that estimates time to fix a bug based on issue summary and code context.")
            );
    }
}
