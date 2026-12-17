using Microsoft.IdentityModel.Tokens;
using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class ProjectEndpoints
    {
        public static IEndpointRouteBuilder MapSprintProjectEndpoints(this IEndpointRouteBuilder app)
        {
            // Base group: /api/projects
            var group = app.MapGroup(RoutingConfig.BASE_PROJECT_ROUTE)
                .RequireAuthorization()
                .WithTags("Projects");

            group.MapGet("", SprintProjectHandler.GetAllProjectAsync)
                .WithSummary("Get all projects")
                .WithDescription("Returns all projects that belong to the user.");
            group.MapPost("", SprintProjectHandler.CreateSprintProjectAsync).WithName("CreateProject").RequireAuthorization()
                .WithSummary("Create Project")
                .WithDescription("Creates a project for a logged in user.");
            group.MapGet($"/{RoutingConfig.PROJECT_ROUTE_ID}", SprintProjectHandler.GetSprintProjectAsync).WithName("GetProject")
                .WithSummary("Get a Project")
                .WithDescription("Returns a project that belong to the user.");
            group.MapPatch($"/{RoutingConfig.PROJECT_ROUTE_ID}", SprintProjectHandler.UpdateSprintProjectAsync).WithName("UpdateProject")
                .WithSummary("Update a project")
                .WithDescription("Updates a project.");
            group.MapDelete($"/{RoutingConfig.PROJECT_ROUTE_ID}", SprintProjectHandler.DeleteSprintProject).WithName("DeleteProject")
                .WithSummary("Delete a project")
                .WithDescription("Deletes a users project.");

            return app;
        }
        
    }
}
