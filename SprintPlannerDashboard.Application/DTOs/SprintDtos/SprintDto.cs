using SprintPlannerDashboard.Application.DTOs.BacklogItemDtos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SprintPlannerDashboard.Application.DTOs.SprintDtos
{
    public record SprintDto(int Id, string Name, string Goal, int ProjectBoardId,ICollection<BacklogItemDto> BacklogItems, string Status, string PublicId, DateTime StartDate, DateTime EndDate, int CapacityStoryPoints, int CommittedStoryPoints, int CompletedStoryPoints, DateTime CreatedAt, DateTime? UpdatedAt):BaseDto
    {
            
    }
}
