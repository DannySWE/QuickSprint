using Microsoft.AspNetCore.Mvc;
using SprintPlannerDashboard.Application.DTOs.BacklogItemDtos;
using SprintPlannerDashboard.Server.Repositories;
using SprintPlannerDashboard.Application.Mappers;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using PrintPlannerDashboard.Domain.Entites;

namespace SprintPlannerDashboard.Server.Handlers
{
    public static class BacklogItemHandler
    {
        public static async Task<IResult> GetAllBacklogItemsAsync([FromServices] BacklogItemRepository backlogItemRepository)
        {
            try
            {
                // Assuming BacklogItemMapper.ToDto is available for mapping
                var backlogItems = await backlogItemRepository.GetAllAsync();
                var backlogItemDtos = backlogItems.Select(bi => BacklogItemMapper.ToDto(bi)).ToList();
                return TypedResults.Ok(backlogItemDtos);
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> CreateBacklogItemAsync(
            [FromRoute] string sprintPublicId, 
            [FromBody] CreateBacklogItemDto createBacklogItemDto, 
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository)
        {
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);

            if (createBacklogItemDto is null)
                return TypedResults.BadRequest("createBacklogItemDto is null");
            if (string.IsNullOrEmpty(sprintPublicId))
                return TypedResults.BadRequest("sprintPublicId is empty or null");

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
                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

            
        }

        public static async Task<IResult> GetBacklogItemAsync([FromRoute] string backlogItemPublicId, [FromServices] BacklogItemRepository backlogItemRepository)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);

            if (backlogItem is null)
                return TypedResults.BadRequest("backlogitem is null");

            try
            {
                var backlogItemDto = BacklogItemMapper.ToDto(backlogItem);
                return TypedResults.Ok(backlogItemDto);
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
           
        }

        public static async Task<IResult> UpdateBacklogItemAsync([FromRoute] string backlogItemPublicId,
            [FromBody] UpdateBacklogItemDto updateBacklogItemDto,
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(backlogItem.Sprint.PublicId);

            if (backlogItem is null)
                return TypedResults.BadRequest("backlogitem is null");
            if (selectedSprint is null)
                return TypedResults.BadRequest("sprint is null");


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
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

            
        }

        // Equivalent to DeleteSprintProject in SprintHandler.cs
        public static async Task<IResult> DeleteBacklogItemAsync(
            [FromRoute] string backlogItemPublicId,
            [FromServices] BacklogItemRepository backlogItemRepository,
            [FromServices] SprintRepository sprintRepository)
        {
            var backlogItem = await backlogItemRepository.GetByPublicIdAsync(backlogItemPublicId);
            var selectedSprint = await sprintRepository.GetByPublicIdAsync(backlogItem.Sprint.PublicId);

            if (backlogItem is null)
                return TypedResults.BadRequest("backlogitem is null");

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

                return TypedResults.NoContent();
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }

        }

        // Equivalent to GetBacklogItemsFromSprintAsync in SprintHandler.cs
        public static async Task<IResult> GetBacklogItemsForSprintAsync([FromRoute] string sprintPublicId, [FromServices] SprintRepository sprintRepository)
        {
            var sprint = await sprintRepository.GetByPublicIdAsync(sprintPublicId);

            if (sprint is null)
                return TypedResults.BadRequest("sprint is null");
            try
            {
                var backlogItemsDto = sprint.BacklogItems.Select(bi => BacklogItemMapper.ToDto(bi)).ToList();
                return TypedResults.Ok(backlogItemsDto);
            }
            catch (Exception ex)
            {
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
            
        }
    }
}
