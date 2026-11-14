using SprintPlannerDashboard.Application.DTOs.BacklogItemDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SprintPlannerDashboard.Application.DTOs.SprintDtos
{
    public record CreateSprintDto(string Name, string Goal, string Status, DateTime StartDate, DateTime EndDate) : BaseDto
    {
    }
}
