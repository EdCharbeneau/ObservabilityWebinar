using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Workflows;

public static class PlannerWorkflow
{
    public static void AddPlannerWorkflow(this WebApplicationBuilder builder)
    {
        builder.AddWorkflow("planner", (sp, key) => AgentWorkflowBuilder.BuildSequential(
            workflowName: key,
            agents:
            [
                sp.GetRequiredKeyedService<AIAgent>("github"),
                sp.GetRequiredKeyedService<AIAgent>("estimator")
            ]
        )).AddAsAIAgent("planner");
    }
}
