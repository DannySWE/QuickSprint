using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class SprintEndPoints
    {
        public static IEndpointRouteBuilder MapSprintEndpoints(this IEndpointRouteBuilder app)
        {
            var baseSprintSubRoute = app.MapGroup(RoutingConfig.BASE_SPRINT_SUBRESOURCE_ROUTE)
                .RequireAuthorization()
                .WithTags("Sprints");

            baseSprintSubRoute.MapPost("", SprintHandler.CreateSprintAsync)
                .WithSummary("Create a sprint")
                .WithDescription("Creates a sprint.");


            var baseSprintRoute = app.MapGroup(RoutingConfig.BASE_SPRINT_ROUTE)
                .RequireAuthorization()
                .WithTags("Sprints");

            // GET all sprints from 
            baseSprintRoute.MapGet("", SprintHandler.GetAllSprintsAsync)
                .WithSummary("Get all sprints")
                .WithDescription("Returns all sprints.");

            // GET single sprint
            baseSprintRoute.MapGet($"/{RoutingConfig.SPRINT_ROUTE_ID}", SprintHandler.GetSprintAsync)
                .WithSummary("Get a sprints")
                .WithDescription("Returns a sprint.");

            // PUT/PATCH update sprint
            baseSprintRoute.MapPatch($"/{RoutingConfig.SPRINT_ROUTE_ID}", SprintHandler.UpdateAsync)
                .WithSummary("Update a sprints")
                .WithDescription("Updates a sprint.");

            // DELETE sprint
            baseSprintRoute.MapDelete($"/{RoutingConfig.SPRINT_ROUTE_ID}", SprintHandler.DeleteAsync)
                .WithSummary("Delete a sprints")
                .WithDescription("Deletes a sprint.");

            // GET backlog items for a sprint
            //REMOVE THIS
            baseSprintRoute.MapGet($"{RoutingConfig.SPRINT_ROUTE_ID}/backlog", SprintHandler.GetBacklogItemsFromSprintAsync)
                .WithSummary("Get all backlog items for a sprint")
                .WithDescription("Returns all backlog items for a sprint.");

            return app;
        }
    }
}
