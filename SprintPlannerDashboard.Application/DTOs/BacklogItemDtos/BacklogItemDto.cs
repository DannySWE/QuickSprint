using SprintPlannerDashboard.Application.DTOs.ProjectTaskDtos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SprintPlannerDashboard.Application.DTOs.BacklogItemDtos
{
    public record BacklogItemDto(string PublicId, int CompletionPercentage, string Status, string Title, string Description, int StoryPoints, int? SprintId, int ProjectBoardId,ICollection<ProjectTaskDto> Tasks) : BaseDto
    {
       
    }
}
