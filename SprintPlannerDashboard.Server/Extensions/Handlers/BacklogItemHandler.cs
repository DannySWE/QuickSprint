using Microsoft.AspNetCore.Mvc;
using PrintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Application.DTOs.BacklogItemDtos;
using SprintPlannerDashboard.Application.Mappers;
using SprintPlannerDashboard.Server.Migrations;
using SprintPlannerDashboard.Server.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class BacklogItemHandler
    {
        public static async Task<IResult> GetAllBacklogItemsAsync(
            [FromServices] BacklogItemRepository backlogItemRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            try
            {
                var backlogItems = await backlogItemRepository.GetAllAsync();
                var backlogItemDtos = backlogItems.Select(bi => BacklogItemMapper.ToDto(bi)).ToList();
                logger.LogInformation($"GetAllBacklogItemsAsync successful: backlog items returned.");
                return TypedResults.Ok(backlogItemDtos);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetAllBacklogItemsAsync failed: {ex.Message}");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> CreateBacklogItemAsync(
            [FromRoute] string sprintPublicId, 
            [FromBody] CreateBacklogItemDto createBacklogItemDto, 
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            if (createBacklogItemDto is null)
            {
                logger.LogWarning($"CreateBacklogItemAsync failed: createBacklogItemDto is null.");
                return TypedResults.BadRequest("createBacklogItemDto is null");
            }
            if (string.IsNullOrEmpty(sprintPublicId))
            {
                logger.LogWarning($"CreateBacklogItemAsync failed: sprintPublicId is null or empty.");
                return TypedResults.BadRequest("sprintPublicId is empty or null");
            }

            try
            {
                var backlogItem = BacklogItemMapper.ToEntity(createBacklogItemDto);
                if(backlogItem is null)
                    return TypedResults.BadRequest("backlogItem is null");
                backlogItem.SprintId = selectedSprint.Id;
                backlogItem.ProjectBoardId = selectedSprint.ProjectBoardId;
            
                await backlogItemRepository.AddAsync(backlogItem);

                if (selectedSprint.BacklogItems.Count > 0)
                {
                    selectedSprint.CapacityStoryPoints = +selectedSprint.BacklogItems.Sum(bi => bi.StoryPoints);
                    selectedSprint.CommittedStoryPoints = +selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Committed")
                            return bi.StoryPoints;

                        return 0;
                    });
                    selectedSprint.CompletedStoryPoints = selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Complete")
                            return bi.StoryPoints;

                        return 0;
                    });

                }

                await sprintRepository.UpdateAsync(selectedSprint);
                logger.LogInformation($"CreateBacklogItemAsync successful: backlog item {backlogItem.Title} created.");
                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                logger.LogError($"CreateBacklogItemAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

            
        }

        public static async Task<IResult> GetBacklogItemAsync(
            [FromRoute] string backlogItemPublicId,
            [FromServices] BacklogItemRepository backlogItemRepository,
            ILoggerFactory loggerFactory)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            if (backlogItem is null)
            {
                logger.LogWarning($"GetBacklogItemAsync failed: backlogItem is null.");
                return TypedResults.BadRequest("backlogitem is null");
            }

            try
            {
                var backlogItemDto = BacklogItemMapper.ToDto(backlogItem);
                logger.LogInformation($"GetBacklogItemAsync successful: backlog item {backlogItemDto.Title} returned.");
                return TypedResults.Ok(backlogItemDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetBacklogItemAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
           
        }

        public static async Task<IResult> UpdateBacklogItemAsync(
            [FromRoute] string backlogItemPublicId,
            [FromBody] UpdateBacklogItemDto updateBacklogItemDto,
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(backlogItem.Sprint.PublicId);
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            if (backlogItem is null)
            {
                logger.LogWarning($"UpdateBacklogItemAsync failed: backlogItem is null.");
                return TypedResults.BadRequest("backlogitem is null");
            }
            if (selectedSprint is null)
            {
                logger.LogWarning($"UpdateBacklogItemAsync failed: selectedSprint is null.");
                return TypedResults.BadRequest("sprint is null");
            }


            try
            {
                // Mapping properties from DTO to Entity
                backlogItem.Title = updateBacklogItemDto.Title;
                backlogItem.Description = updateBacklogItemDto.Description;
                backlogItem.StoryPoints = updateBacklogItemDto.StoryPoints;
                backlogItem.Status = updateBacklogItemDto.Status;
                // Add mapping for any other fields updated via DTO...

                await backlogItemRepository.UpdateAsync(backlogItem);

                if (selectedSprint.BacklogItems.Count > 0)
                {
                    selectedSprint.CapacityStoryPoints = +selectedSprint.BacklogItems.Sum(bi => bi.StoryPoints);
                    selectedSprint.CommittedStoryPoints = +selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Committed")
                            return bi.StoryPoints;

                        return 0;
                    });
                    selectedSprint.CompletedStoryPoints = selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Complete")
                            return bi.StoryPoints;

                        return 0;
                    });

                }

                await sprintRepository.UpdateAsync(selectedSprint);
                logger.LogInformation($"UpdateBacklogItemAsync successful: backlog item {backlogItem.Title} updated.");
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError($"UpdateBacklogItemAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

            
        }

        // Equivalent to DeleteSprintProject in SprintHandler.cs
        public static async Task<IResult> DeleteBacklogItemAsync(
            [FromRoute] string backlogItemPublicId,
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(backlogItem.Sprint.PublicId);
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            if (backlogItem is null)
            {
                logger.LogWarning($"DeleteBacklogItemAsync failed: backlogItem is null.");
                return TypedResults.BadRequest("backlogitem is null");
            }

            try
            {

                backlogItemRepository.Delete(backlogItem);

                if (selectedSprint.BacklogItems.Count > 0)
                {
                    selectedSprint.CapacityStoryPoints = +selectedSprint.BacklogItems.Sum(bi => bi.StoryPoints);
                    selectedSprint.CommittedStoryPoints = +selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Committed")
                            return bi.StoryPoints;

                        return 0;
                    });
                    selectedSprint.CompletedStoryPoints = selectedSprint.BacklogItems.Sum(bi =>
                    {
                        if (bi.Status == "Complete")
                            return bi.StoryPoints;

                        return 0;
                    });

                }

                await sprintRepository.UpdateAsync(selectedSprint);
                logger.LogInformation($"DeleteBacklogItemAsync successful: backlogItem {backlogItem.Title} was deleted.");
                return TypedResults.NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError($"DeleteBacklogItemAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

        }

        // Equivalent to GetBacklogItemsFromSprintAsync in SprintHandler.cs
        public static async Task<IResult> GetBacklogItemsForSprintAsync(
            [FromRoute] string sprintPublicId,
            [FromServices] SprintRepository sprintRepository,
            ILoggerFactory loggerFactory)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);
            var logger = loggerFactory.CreateLogger(nameof(BacklogItemHandler));

            if (sprint is null)
            {
                logger.LogWarning($"GetBacklogItemsForSprintAsync failed: sprint is null.");
                return TypedResults.BadRequest("sprint is null");
            }
            try
            {
                var backlogItemsDto = sprint.BacklogItems.Select(bi => BacklogItemMapper.ToDto(bi)).ToList();
                logger.LogInformation($"GetBacklogItemsForSprintAsync successful: backlogitems for {sprint.Name} was returned.");
                return TypedResults.Ok(backlogItemsDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"DeleteBacklogItemAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
            
        }
    }
}
