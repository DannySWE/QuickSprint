using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Configuration;
using PrintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Application.DTOs.ProjectDtos;
using SprintPlannerDashboard.Application.Mappers;
using SprintPlannerDashboard.Domain.Interfaces;
using SprintPlannerDashboard.Server.Data;
using SprintPlannerDashboard.Server.Repositories;
using System.Diagnostics;
using System.Security.Claims;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class SprintProjectHandler
    {
        public static async Task<IResult> GetAllProjectAsync(
            [FromServices] SprintProjectRepository sprintProjectRepository,
            ClaimsPrincipal claimsPrincipal,
            ILoggerFactory loggerFactory
            )
        {
            var userId = claimsPrincipal.FindFirstValue("UserID");
            var userName = claimsPrincipal.FindFirstValue("UserName");
            var logger = loggerFactory.CreateLogger(nameof(SprintProjectHandler));

            if(string.IsNullOrEmpty(claimsPrincipal.FindFirstValue("UserID")))
            {
                logger.LogWarning("GetAllProjectAsync failed: UserID claim is missing or empty.");
                return TypedResults.BadRequest(new { message = "UserID claim is null or empty" });
            }

            logger.LogInformation("User getting all projects is authenticated: {IsAuthenticated}", claimsPrincipal.Identity?.IsAuthenticated);
            logger.LogInformation("User Id Claim: {userName}", userName);

            try
            {
                var projects = await sprintProjectRepository.GetAllWithNavigationProperties();
                var userProjects = projects.Where(p => p.ProjectOwnerId == userId).ToList();
                var projectsDto = userProjects.Select(p => ProjectMapper.ToDto(p));
                return TypedResults.Ok(projectsDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database error while fetching projects for UserID: {UserId}", userId);
                return TypedResults.Problem(
                    title: "Database Error",
                    detail: $"TraceId: {Activity.Current?.TraceId}",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
        public static async Task<IResult> CreateSprintProjectAsync(
            [FromBody]CreateProjectDto createProjectDto,
            SprintProjectRepository sprintProjectRepo,
            ClaimsPrincipal claimsPrincipal,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintProjectHandler));
            var userId = claimsPrincipal.FindFirstValue("UserID");
            var userName = claimsPrincipal.FindFirstValue("UserName");

            if (string.IsNullOrEmpty(claimsPrincipal.FindFirstValue("UserID")))
            {
                logger.LogWarning("CreateSprintProjectAsync failed: UserID claim is missing or empty.");
                return TypedResults.BadRequest(new { message = "UserID claim is null or empty" });
            }

            if (createProjectDto is null || string.IsNullOrEmpty(userId))
            {
                logger.LogWarning("CreateSprintProjectAsync failed: CreateProjectDto or UserId claim is null or empty.");
                return TypedResults.BadRequest(new { message = "createProjectDto or UserId claim is null or empty." });
            }

            logger.LogInformation("User {userName} is creating the project: {Name}", userName, createProjectDto.Name);

            try
            {
                Project sprintProject = ProjectMapper.ToEntity(createProjectDto)!;
                sprintProject.ProjectOwnerId = userId;

                await sprintProjectRepo.AddAsync(sprintProject);
                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database error while creating projects for UserID: {UserId}", userId);
                return TypedResults.Problem(
                    title: "Database Error",
                    detail: "An unexpected database error has occurred.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        public static async Task<IResult> GetSprintProjectAsync(
            [FromRoute]string projectPublicId,
            [FromServices]SprintProjectRepository sprintProjectRepo,
            ClaimsPrincipal claimsPrincipal,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintProjectHandler));
            var userId = claimsPrincipal.FindFirstValue("UserID");
            var userName = claimsPrincipal.FindFirstValue("UserName");
            var project = await sprintProjectRepo.GetProjectWithProjectBoardsAsync(projectPublicId);

            logger.LogInformation("{userName} is fetching project: {Name}.", userName, project.Name);

            if (project is null)
            {
                logger.LogWarning("GetSprintProjectAsync failed: project is null.");
                return TypedResults.BadRequest(new { message = "Project is null" });
            }
            if (string.IsNullOrEmpty(userId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: userId is null or empty.");
                return TypedResults.BadRequest(new {message = "UserID claim is empty or  null"});
            }
            if (string.IsNullOrEmpty(projectPublicId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: projectPublicId is null or empty.");
                return TypedResults.BadRequest(new { message = "projectPublicId is empty or  null" });
            }
            if(project.ProjectOwnerId != userId)
            {
                logger.LogWarning("GetSprintProjectAsync failed: ProjectOwnerId does not match UserID.");
                return TypedResults.BadRequest(new { message = "ProjectOwnerId does not match UserID" });
            }

            try
            {
                var projectDto = ProjectMapper.ToDto(project);
                return TypedResults.Ok<ProjectDto>(projectDto);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database error while fetching projects for UserID: {UserId}", userId);
                return TypedResults.Problem(
                    title: "Database Error",
                    detail: "An unexpected database error has occurred.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
                
        }

        public static async Task<IResult> UpdateSprintProjectAsync(
            [FromRoute] string projectPublicId,
            [FromBody] UpdateProjectDto updateProjectDto,
            [FromServices] SprintProjectRepository sprintProjectRepo,
            ClaimsPrincipal claimsPrincipal,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintProjectHandler));
            var userId = claimsPrincipal.FindFirstValue("UserID");
            var userName = claimsPrincipal.FindFirstValue("UserName");
            var project = await sprintProjectRepo.GetByPublicIdAsync(projectPublicId);

            logger.LogInformation("{userName} is updating project: {Name}.", userName, project.Name);

            if (project is null)
            {
                logger.LogWarning("GetSprintProjectAsync failed: project is null.");
                return TypedResults.BadRequest(new { message = "Project is null" });
            }
            if (string.IsNullOrEmpty(userId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: userId is null or empty.");
                return TypedResults.BadRequest(new { message = "UserID claim is empty or  null" });
            }
            if (string.IsNullOrEmpty(projectPublicId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: projectPublicId is null or empty.");
                return TypedResults.BadRequest(new { message = "projectPublicId is empty or  null" });
            }
            if (project.ProjectOwnerId != userId)
            {
                logger.LogWarning("GetSprintProjectAsync failed: ProjectOwnerId does not match UserID.");
                return TypedResults.BadRequest(new { message = "ProjectOwnerId does not match UserID" });
            }

            try
            {
                project.Name = updateProjectDto.Name;

                await sprintProjectRepo.UpdateAsync(project);

                var updatedProject = ProjectMapper.ToDto(project);

                return TypedResults.Ok(updatedProject);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database error while updating projects for UserID: {UserId}", userId);
                return TypedResults.Problem(
                    title: "Database Error",
                    detail: "An unexpected database error has occurred.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

               
        }

        public static async Task<IResult> DeleteSprintProject(
            [FromRoute] string projectPublicId,
            SprintProjectRepository sprintProjectRepository,
            ClaimsPrincipal claimsPrincipal,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintProjectHandler));
            var userId = claimsPrincipal.FindFirstValue("UserID");
            var userName = claimsPrincipal.FindFirstValue("UserName");
            var project = await sprintProjectRepository.GetByPublicIdAsync(projectPublicId);

            logger.LogInformation("{userName} is deleting project: {Name}.", userName, project.Name);

            if (project is null)
            {
                logger.LogWarning("GetSprintProjectAsync failed: project is null.");
                return TypedResults.BadRequest(new { message = "Project is null" });
            }
            if (string.IsNullOrEmpty(userId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: userId is null or empty.");
                return TypedResults.BadRequest(new { message = "UserID claim is empty or  null" });
            }
            if (string.IsNullOrEmpty(projectPublicId))
            {
                logger.LogWarning("GetSprintProjectAsync failed: projectPublicId is null or empty.");
                return TypedResults.BadRequest(new { message = "projectPublicId is empty or  null" });
            }
            if (project.ProjectOwnerId != userId)
            {
                logger.LogWarning("GetSprintProjectAsync failed: ProjectOwnerId does not match UserID.");
                return TypedResults.BadRequest(new { message = "ProjectOwnerId does not match UserID" });
            }

            sprintProjectRepository.Delete(project);
            return TypedResults.NoContent();
        }

        
    }
}
