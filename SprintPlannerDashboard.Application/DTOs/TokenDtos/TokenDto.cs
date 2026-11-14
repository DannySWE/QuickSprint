using System;
using System.Collections.Generic;
using System.Text;

namespace SprintPlannerDashboard.Application.DTOs.TokenDtos
{
    public record TokenDto(string AccessToken, string RefreshToken, DateTime RefreshTokenExpiryTime);
}
