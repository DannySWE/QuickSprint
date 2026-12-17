using Microsoft.AspNetCore.Mvc;
using SprintPlannerDashboard.Application.DTOs.ProjectTaskDtos;
using SprintPlannerDashboard.Server.Repositories;
using SprintPlannerDashboard.Application.Mappers;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using PrintPlannerDashboard.Domain.Entites;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class ProjectTaskHandler
    {
        // Equivalent to GetAllBacklogItemsAsync
        public static async Task<IResult> GetAllProjectTasksAsync(
            [FromServices] ProjectTaskRepository projectTaskRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            try
            {
                // Assuming ProjectTaskMapper.ToDto is available for mapping
                var projectTasks = await projectTaskRepository.GetAllAsync(); // Assuming repository has GetAllAsync or similar
                var projectTaskDtos = projectTasks.Select(pt => ProjectTaskMapper.ToDto(pt)).ToList();
                logger.LogInformation($"GetAllProjectTasksAsync successful: project tasks returned.");
                return TypedResults.Ok(projectTaskDtos);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetAllProjectTasksAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        // Equivalent to CreateBacklogItemAsync
        public static async Task<IResult> CreateProjectTaskAsync(
            [FromRoute] string backlogItemPublicId, // Assuming we need a related ID, maybe BacklogItemId
            [FromBody] CreateProjectTaskDto createProjectTaskDto,
            [FromServices] ProjectTaskRepository projectTaskRepository,
            [FromServices] BacklogItemRepository backlogItemRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            if (string.IsNullOrEmpty(backlogItemPublicId))
            {
                logger.LogWarning($"CreateProjectTaskAsync failed: backlogItemPublicId is empty or null.");
                return TypedResults.BadRequest("backlogItemPublicId is empty or null");
            }
            if (createProjectTaskDto is null)
            {
                logger.LogWarning($"CreateProjectTaskAsync failed: createProjectTaskDto is null.");
                return TypedResults.BadRequest("createProjectTaskDto is null");
            }

            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId); // Assuming we get the parent ID via the route parameter

            if (backlogItem is null)
            {
                logger.LogWarning($"CreateProjectTaskAsync failed: backlogItem is null.");
                return TypedResults.BadRequest("backlogItem is null");
            }

            try
            {
                ProjectTask projectTask = ProjectTaskMapper.ToEntityFromCreateDto(createProjectTaskDto);
                projectTask.BacklogItemId = backlogItem.Id;

                await projectTaskRepository.AddAsync(projectTask);
                logger.LogInformation($"CreateProjectTaskAsync successful: project task created for backlog item {backlogItem.Title}.");
                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                logger.LogError($"CreateProjectTaskAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        // Equivalent to GetBacklogItemAsync
        public static async Task<IResult> GetProjectTaskAsync(
            [FromRoute] Guid projectTaskId,
            [FromServices] ProjectTaskRepository projectTaskRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            if (projectTaskId == Guid.Empty)
            {
                logger.LogWarning($"GetProjectTaskAsync failed: projectTaskId is empty.");
                return TypedResults.BadRequest("projectTaskId is empty");
            }

            var projectTask = await projectTaskRepository.GetByIdAsync(projectTaskId);

            if (projectTask is null)
            {
                logger.LogWarning($"GetProjectTaskAsync failed: projectTask is null.");
                return TypedResults.BadRequest("projectTask is null");
            }

            try
            {
                var projectTaskDto = ProjectTaskMapper.ToDto(projectTask);
                logger.LogInformation($"GetProjectTaskAsync successful: project task {projectTaskDto.Title} returned.");
                return TypedResults.Ok(projectTaskDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetProjectTaskAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        // Equivalent to UpdateBacklogItemAsync
        public static async Task<IResult> UpdateProjectTaskAsync(
            [FromRoute] Guid projectTaskId,
            [FromBody] UpdateProjectTaskDto updateProjectTaskDto,
            [FromServices] ProjectTaskRepository projectTaskRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            if (projectTaskId == Guid.Empty)
            {
                logger.LogWarning($"UpdateProjectTaskAsync failed: projectTaskId is empty.");
                return TypedResults.BadRequest("projectTaskId is empty");
            }
            if (updateProjectTaskDto is null)
            {
                logger.LogWarning($"UpdateProjectTaskAsync failed: updateProjectTaskDto is null.");
                return TypedResults.BadRequest("updateProjectTaskDto is null");
            }

            var projectTask = await projectTaskRepository.GetByIdAsync(projectTaskId);

            if (projectTask is null)
            {
                logger.LogWarning($"UpdateProjectTaskAsync failed: projectTask is null.");
                return TypedResults.BadRequest("projectTask is null");
            }

            try
            {
                projectTask.Title = updateProjectTaskDto.Title;
                projectTask.InProgress = updateProjectTaskDto.InProgress;
                projectTask.EstimatedHoursForCompletion = updateProjectTaskDto.EstimatedHoursForCompletion;

                await projectTaskRepository.UpdateAsync(projectTask);
                logger.LogInformation($"UpdateProjectTaskAsync successful: project task {projectTask.Title} updated.");
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError($"UpdateProjectTaskAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        // Equivalent to DeleteBacklogItemAsync
        public static async Task<IResult> DeleteProjectTaskAsync(
            [FromRoute] Guid projectTaskId,
            [FromServices] ProjectTaskRepository projectTaskRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            if (projectTaskId == Guid.Empty)
            {
                logger.LogWarning($"DeleteProjectTaskAsync failed: projectTaskId is empty.");
                return TypedResults.BadRequest("projectTaskId is empty");
            }

            var projectTask = await projectTaskRepository.GetByIdAsync(projectTaskId);

            if (projectTask is null)
            {
                logger.LogWarning($"DeleteProjectTaskAsync failed: projectTask is null.");
                return TypedResults.BadRequest("projectTask is null");
            }

            try
            {
                projectTaskRepository.Delete(projectTask);
                logger.LogInformation($"DeleteProjectTaskAsync successful: project task {projectTask.Title} was deleted.");
                return TypedResults.NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError($"DeleteProjectTaskAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        // Equivalent to GetBacklogItemsForSprintAsync
        public static async Task<IResult> GetProjectTasksForBacklogItemIdAsync(
            [FromRoute] string backlogItemIdPublicId,
            [FromServices] BacklogItemRepository backlogItemRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectTaskHandler));

            if (string.IsNullOrEmpty(backlogItemIdPublicId))
            {
                logger.LogWarning($"GetProjectTasksForBacklogItemIdAsync failed: backlogItemIdPublicId is empty or null.");
                return TypedResults.BadRequest("backlogItemIdPublicId is empty or null");
            }

            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemIdPublicId);

            if (backlogItem is null)
            {
                logger.LogWarning($"GetProjectTasksForBacklogItemIdAsync failed: backlogItem is null.");
                return TypedResults.BadRequest("backlogItem is null");
            }

            try
            {
                var projectTasks = backlogItem.Tasks.ToList();
                var projectTaskDtos = projectTasks.Select(pt => ProjectTaskMapper.ToDto(pt)).ToList();
                logger.LogInformation($"GetProjectTasksForBacklogItemIdAsync successful: project tasks for backlog item {backlogItem.Title} returned.");
                return TypedResults.Ok(projectTaskDtos);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetProjectTasksForBacklogItemIdAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }
    }
}