using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.VisualBasic;
using PrintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Application.DTOs.ProjectDtos;
using SprintPlannerDashboard.Application.DTOs.SprintDtos;
using SprintPlannerDashboard.Application.Mappers;
using SprintPlannerDashboard.Domain.Interfaces;
using SprintPlannerDashboard.Server.Data;
using SprintPlannerDashboard.Server.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class SprintHandler
    {
        // Equivalent to GetAllProjectAsync in SprintProjectHandler.cs
        public static async Task<IResult> GetAllSprintsAsync(
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));
            logger.LogInformation("GetAllSprintsAsync method reached.");

            try
            {
                var sprints = await sprintRepository.GetAllAsync();
                logger.LogInformation($"GetAllSprintsAsync sprints: {sprints.ToList()}");
                return TypedResults.Ok(await sprintRepository.GetAllAsync());
            }
            catch (Exception ex)
            {
                logger.LogError($"GetAllSprintsAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> CreateSprintAsync(
            [FromRoute] string projectBoardPublicId,
            [FromBody] CreateSprintDto createSprintDto, 
            [FromServices] SprintRepository sprintRepository, 
            [FromServices]SprintProjectBoardRepository sprintProjectBoardRepository,
            ILoggerFactory loggerFactory)
        {
            var selectedProjectBoard = await sprintProjectBoardRepository.GetByPublicIdAsync(projectBoardPublicId);
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));

            if (createSprintDto is null)
            {
                logger.LogWarning($"CreateSprintAsync failed: createSprintDto is null.");
                return TypedResults.BadRequest("createSprintDto is null");
            }
            if (selectedProjectBoard is null)
            {
                logger.LogWarning($"CreateSprintAsync failed: selectedProjectBoard is null.");
                return TypedResults.BadRequest("selectedProjectBoard is null");
            }

            try
            {
                Sprint sprint = SprintMapper.ToEntity(createSprintDto);
                sprint.ProjectBoardId = selectedProjectBoard.Id;
                logger.LogInformation($"CreateSprintAsync successful: Name: {sprint.Name}.");
                await sprintRepository.AddAsync(sprint);

                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                logger.LogError($"CreateSprintAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

            
        }

        // Equivalent to GetSprintProjectAsync in SprintProjectHandler.cs
        public static async Task<IResult> GetSprintAsync(
            [FromRoute] string sprintPublicId,
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));


            if (sprint is null)
            {
                logger.LogWarning($"GetSprintAsync failed: sprint was null.");
                return TypedResults.BadRequest("sprint is null");
            }

            try
            {
                var sprintDto = SprintMapper.ToDto(sprint);
                logger.LogInformation($"GetSprintAsync successful: sprint {sprintDto.Name} was returned.");
                return TypedResults.Ok(sprintDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetSprintAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
            
        }

        // Equivalent to UpdateSprintProjectAsync in SprintProjectHandler.cs
        public static async Task<IResult> UpdateAsync(
            [FromRoute] string sprintPublicId, 
            [FromBody] UpdateSprintDto updateSprintDto, 
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));

            if (sprint is null)
            {
                logger.LogWarning($"UpdateAsync failed: sprint is null");
                return TypedResults.BadRequest("sprint is null");
            }

            try
            {
                sprint.Name = updateSprintDto.Name;
                sprint.Goal = updateSprintDto.Goal;
                sprint.Status = updateSprintDto.Status;
                sprint.StartDate = updateSprintDto.StartDate;
                sprint.EndDate = updateSprintDto.EndDate;

                sprint.UpdatedAt = DateTime.UtcNow;

                await sprintRepository.UpdateAsync(sprint);
                logger.LogInformation($"UpdateAsync successful: {sprint.Name}");
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError($"UpdateAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
           
        }

        public static async Task<IResult> DeleteAsync(
            [FromRoute] string sprintPublicId,
            [FromServices]SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));

            if (sprint is null)
            {
                logger.LogWarning($"DeleteAsync failed: sprint is null");
                return TypedResults.BadRequest("sprint is null");
            }

            sprintRepository.Delete(sprint);
            logger.LogInformation($"DeleteAsync successful: {sprint.Name} deleted");
            return TypedResults.NoContent();
        }

        public static async Task<IResult> GetBacklogItemsFromSprintAsync(
            [FromRoute] string sprintPublicId, 
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(SprintHandler));

            if (sprint is  null)
            {
                logger.LogWarning($"GetBacklogItemsFromSprintAsync failed: sprint is null");
                return TypedResults.BadRequest("sprint is null");
            }

            try
            {
                var backlogItemsDto = sprint.BacklogItems.Select(bi => BacklogItemMapper.ToDto(bi)).ToList();
                logger.LogInformation($"GetBacklogItemsFromSprintAsync successful: sprints backlog items returned.");
                return TypedResults.Ok(backlogItemsDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetBacklogItemsFromSprintAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
            
        }
    }
}
