using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class ProjectTaskEndpoints
    {
        public static IEndpointRouteBuilder MapProjectTaskEndpoints(this IEndpointRouteBuilder app)
        {
            // 1. Sub-route for context-dependent operations (e.g., tasks belonging to a specific backlog item)
            var baseProjectSubRoute = app.MapGroup(RoutingConfig.BASE_TASK_SUBRESOURCE_ROUTE)
                .RequireAuthorization()
                .WithTags("Tasks");

            // POST create project task (Mirroring CreateBacklogItemAsync)
            // Note: The handler uses BACKLOG_ITEM_ROUTE_ID in the path mapping for context.
            baseProjectSubRoute.MapPost("",
                ProjectTaskHandler.CreateProjectTaskAsync)
                .WithSummary("Create tasks")
                .WithDescription("Creates a task.");

            // 2. Main route for collection operations (e.g., listing all tasks)
            var baseProjectRoute = app.MapGroup(RoutingConfig.BASE_TASK_ROUTE)
                .RequireAuthorization()
                .WithTags("Tasks");

            // GET all project tasks (Mirroring GetAllBacklogItemsAsync)
            baseProjectRoute.MapGet("", ProjectTaskHandler.GetAllProjectTasksAsync)
                .WithSummary("Get all tasks")
                .WithDescription("Returns all tasks.");

            // GET single project task (Mirroring GetBacklogItemAsync)
            baseProjectRoute.MapGet($"/{RoutingConfig.TASK_ROUTE_ID}", ProjectTaskHandler.GetProjectTaskAsync)
                .WithSummary("Get a tasks")
                .WithDescription("Returns a tasks.");

            // PUT/PATCH update project task (Mirroring UpdateBacklogItemAsync)
            baseProjectRoute.MapPatch($"/{RoutingConfig.TASK_ROUTE_ID}",
                ProjectTaskHandler.UpdateProjectTaskAsync)
                .WithSummary("Update a task")
                .WithDescription("Updates a task.");

            // DELETE project task (Mirroring DeleteBacklogItemAsync)
            baseProjectRoute.MapDelete($"/{RoutingConfig.TASK_ROUTE_ID}",
                ProjectTaskHandler.DeleteProjectTaskAsync)
                .WithSummary("Delete a task")
                .WithDescription("Deletes a task.");

            return app;
        }
    }
}
