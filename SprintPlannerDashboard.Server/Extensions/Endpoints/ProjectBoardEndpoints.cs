using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class ProjectBoardEndpoints
    {
        public static IEndpointRouteBuilder MapProjectBoardEndpoints(this IEndpointRouteBuilder app)
        {
            // Scope A: Project-dependent routes (Sub-resources)
            var projectContextGroup = app.MapGroup(RoutingConfig.BASE_PROJECTBOARD_SUBRESOURCE_ROUTE)
                .RequireAuthorization()
                .WithTags("Project Boards");

            projectContextGroup.MapPatch($"/{RoutingConfig.PROJECTBOARD_ROUTE_ID}", ProjectBoardHandler.UpdateProjectBoardAsync)
                .WithSummary("Update Project Board")
                .WithDescription("Updates a Project Board.");

            // POST /api/projects/{projectPublicId}/projectboards
            projectContextGroup.MapPost("", ProjectBoardHandler.CreateProjectBoardAsync)
                .WithSummary("Create a Project Board")
                .WithDescription("Creates a Project Board.");

            // Move this from ProjectEndpoints to here to keep Board logic together
            projectContextGroup.MapGet("", ProjectBoardHandler.GetAllProjectBoardsFromProjectAsync)
                .WithSummary("Get all project boards from specific Project")
                .WithDescription("Returns all project boards from a specific project.");


            // Scope B: Global or Direct Board interactions (when you already have the Board ID)
            var boardContextGroup = app.MapGroup(RoutingConfig.BASE_PROJECTBOARD_ROUTE)
                .RequireAuthorization()
                .WithTags("Project Boards");

            boardContextGroup.MapGet("", ProjectBoardHandler.GetAllProjectBoardsAsync)
                .WithSummary("Get all project boards")
                .WithDescription("Returns all project boards.");
            boardContextGroup.MapGet($"/{RoutingConfig.PROJECTBOARD_ROUTE_ID}", ProjectBoardHandler.GetProjectBoardAsync)
                .WithSummary("Get a project board")
                .WithDescription("Returns a project board.");
            boardContextGroup.MapDelete($"/{RoutingConfig.PROJECTBOARD_ROUTE_ID}", ProjectBoardHandler.DeleteProjectBoard)
                .WithSummary("Delete a project board")
                .WithDescription("Deletes a project board.");

            return app;
        }
    }
}
