using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class BacklogItemEndpoints
    {
        public static IEndpointRouteBuilder MapBacklogItemEndpoints(this IEndpointRouteBuilder app)
        {
            var baseBacklogSubRoute = app.MapGroup(RoutingConfig.BASE_BACKLOG_SUBRESOURCE_ROUTE)
                .RequireAuthorization()
                .WithTags("Backlog Items");

            // GET backlog items for a specific sprint
            baseBacklogSubRoute.MapGet($"/{RoutingConfig.BACKLOG_ITEM_ROUTE_ID}/backlog",
                BacklogItemHandler.GetBacklogItemsForSprintAsync)
                .WithSummary("Get a backlog item from a specific sprint")
                .WithDescription("Returns a backlog item from a specific sprint.");

            // POST create backlog item (Requires SprintId context)
            // Note: The handler uses SPRINT_ROUTE_ID in the path mapping for context.
            baseBacklogSubRoute.MapPost("",
                BacklogItemHandler.CreateBacklogItemAsync)
                .WithSummary("Create a backlog item")
                .WithDescription("Creates a backlog item.");

            var baseBacklogRoute = app.MapGroup(RoutingConfig.BASE_BACKLOG_ROUTE)
                .RequireAuthorization()
                .WithTags("Backlog Items");

            // GET all backlog items
            baseBacklogRoute.MapGet("", BacklogItemHandler.GetAllBacklogItemsAsync)
                .WithSummary("Get all backlog items")
                .WithDescription("Returns all backlog items.");

            // GET single backlog item
            baseBacklogRoute.MapGet($"/{RoutingConfig.BACKLOG_ITEM_ROUTE_ID}", BacklogItemHandler.GetBacklogItemAsync)
                .WithSummary("Get a backlog item")
                .WithDescription("Return a backlog item.");


            // PUT/PATCH update backlog item
            baseBacklogRoute.MapPatch($"/{RoutingConfig.BACKLOG_ITEM_ROUTE_ID}",
                BacklogItemHandler.UpdateBacklogItemAsync).WithName("UpdateBacklogItem")
                .WithSummary("Update a backlog item")
                .WithDescription("Updates a backlog item.");

            // DELETE backlog item
            baseBacklogRoute.MapDelete($"/{RoutingConfig.BACKLOG_ITEM_ROUTE_ID}",
                BacklogItemHandler.DeleteBacklogItemAsync)
                .WithSummary("Delete a backlog item")
                .WithDescription("Deletes a backlog item.");


            return app;
        }
    }
}
