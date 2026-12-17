using Microsoft.AspNetCore.Authorization;
using SprintPlannerDashboard.Server.Config;
using SprintPlannerDashboard.Server.Extensions.Handlers;

namespace SprintPlannerDashboard.Server.Extensions.Endpoints
{
    public static class UserEndpoints
    {
        public static IEndpointRouteBuilder MapUserAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var userEndpoints = app.MapGroup(RoutingConfig.BASE_USER_ROUTE)
                .AllowAnonymous()
                .WithTags("Auth");
            var adminEndpoints = app.MapGroup(RoutingConfig.ADMIN_ROUTE)
                .AllowAnonymous()
                .WithTags("Auth");

            userEndpoints.MapPost("/register", SprintPlannerUserHandler.RegisterUser)
                .WithSummary("Register a user account")
                .WithDescription("Creates a user account.");
            userEndpoints.MapPost("/login", SprintPlannerUserHandler.LoginUser)
                .WithSummary("Log in to a user account")
                .WithDescription("Authenticates a JWT and logs in to a user account.");
            userEndpoints.MapDelete("/delete", SprintPlannerUserHandler.DeleteUser)
                .WithSummary("Delete a user account")
                .WithDescription("Deletes a user account.");

            userEndpoints.MapGet("/userprofile", SprintPlannerUserHandler.GetUserProfile)
                .RequireAuthorization()
                .WithSummary("Get a users profile")
                .WithDescription("Return a users profile.");

            userEndpoints.MapPost("/refresh", SprintPlannerUserHandler.Refresh)
                .RequireAuthorization();
            //adminEndpoints.MapGet("adminonly", AuthorizationHandler.AdminOnly).RequireAuthorization("RequireAdmin");

            return app;
        }

    }
}
