using SprintPlannerDashboard.Application.DTOs.BacklogItemDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprintPlannerDashboard.Application.DTOs.SprintDtos
{
    public record UpdateSprintDto(string Name, string Goal, ICollection<BacklogItemDto> BacklogItems, string Status, DateTime StartDate, DateTime EndDate) :BaseDto
    {
    }
}
