using Microsoft.AspNetCore.Mvc;
using PrintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Application.DTOs.ProjectBoardDtos;
using SprintPlannerDashboard.Application.Mappers;
using SprintPlannerDashboard.Server.Repositories;

namespace SprintPlannerDashboard.Server.Extensions.Handlers
{
    public static class ProjectBoardHandler
    {
        public static async Task<IResult> GetAllProjectBoardsAsync(
            [FromServices] SprintProjectBoardRepository sprintProjectBoardRepo,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            try
            {
                var projectBoards = await sprintProjectBoardRepo.GetAllWithNavigationProperties();
                var projectBoardsDto = projectBoards.Select(pb => ProjectBoardMapper.ToDto(pb));
                logger.LogInformation($"GetAllProjectBoardsAsync successful: project boards returned.");
                return TypedResults.Ok(projectBoardsDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetAllProjectBoardsAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> GetProjectBoardAsync(
            [FromRoute] string projectBoardPublicId,
            [FromServices] SprintProjectBoardRepository sprintProjectBoardRepo,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            if (string.IsNullOrEmpty(projectBoardPublicId))
            {
                logger.LogWarning($"GetProjectBoardAsync failed: projectBoardPublicId is empty or null.");
                return TypedResults.BadRequest("projectBoardPublicId is empty or null");
            }

            try
            {
                //make sure to return the navigation collections
                var projectBoard = await sprintProjectBoardRepo.GetByPublicIdAsync(projectBoardPublicId);
                var projectBoardDto = ProjectBoardMapper.ToDto(projectBoard);
                logger.LogInformation($"GetProjectBoardAsync successful: project board {projectBoardDto.Name} returned.");
                return TypedResults.Ok(projectBoardDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetProjectBoardAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> CreateProjectBoardAsync(
            [FromRoute] string projectPublicId,
            [FromBody] CreateProjectBoardDto createProjectBoardDto,
            [FromServices] SprintProjectBoardRepository sprintProjectBoardRepo,
            [FromServices] SprintProjectRepository sprintProjectRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            if (string.IsNullOrEmpty(projectPublicId))
            {
                logger.LogWarning($"CreateProjectBoardAsync failed: projectPublicId is empty or null.");
                return TypedResults.BadRequest("projectPublicId is empty or null");
            }
            if (createProjectBoardDto is null)
            {
                logger.LogWarning($"CreateProjectBoardAsync failed: createProjectBoardDto is null.");
                return TypedResults.BadRequest("createProjectBoardDto is null");
            }
            var selectedProject = await sprintProjectRepository.GetByPublicIdAsync(projectPublicId);
            if (selectedProject is null)
            {
                logger.LogWarning($"CreateProjectBoardAsync failed: selectedProject is null.");
                return TypedResults.BadRequest("selectedProject is null");
            }

            try
            {
                ProjectBoard sprintProjectBoard = new ProjectBoard()
                {
                    Name = createProjectBoardDto.Name,
                    ProjectId = selectedProject.Id,
                    Sprints = new List<Sprint>(),
                    ProductBacklog = new List<BacklogItem>(),
                };

                await sprintProjectBoardRepo.AddAsync(sprintProjectBoard);
                logger.LogInformation($"CreateProjectBoardAsync successful: project board {sprintProjectBoard.Name} created.");
                return TypedResults.Created();
            }
            catch (Exception ex)
            {
                logger.LogError($"CreateProjectBoardAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> UpdateProjectBoardAsync(
            [FromRoute] string projectPublicId,
            [FromRoute] string projectBoardPublicId,
            [FromBody] UpdateProjectBoardDto updateProjectBoardDto,
            [FromServices] SprintProjectBoardRepository sprintProjectBoardRepo,
            [FromServices] SprintProjectRepository sprintProjectRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            if (string.IsNullOrEmpty(projectPublicId))
            {
                logger.LogWarning($"UpdateProjectBoardAsync failed: projectPublicId is empty or null.");
                return TypedResults.BadRequest("projectPublicId is empty or null");
            }
            if (string.IsNullOrEmpty(projectBoardPublicId))
            {
                logger.LogWarning($"UpdateProjectBoardAsync failed: projectBoardPublicId is empty or null.");
                return TypedResults.BadRequest("projectBoardPublicId is empty or null");
            }
            if (updateProjectBoardDto is null)
            {
                logger.LogWarning($"UpdateProjectBoardAsync failed: updateProjectBoardDto is null.");
                return TypedResults.BadRequest("updateProjectBoardDto is null");
            }

            var selectedProject = await sprintProjectRepository.GetByPublicIdAsync(projectPublicId);
            var selectedProjectBoard = await sprintProjectBoardRepo.GetByPublicIdAsync(projectBoardPublicId);

            if (selectedProject is null)
            {
                logger.LogWarning($"UpdateProjectBoardAsync failed: selectedProject is null.");
                return TypedResults.BadRequest("selectedProject is null");
            }
            if (selectedProjectBoard is null)
            {
                logger.LogWarning($"UpdateProjectBoardAsync failed: selectedProjectBoard is null.");
                return TypedResults.BadRequest("selectedProjectBoard is null");
            }

            try
            {
                selectedProjectBoard.Name = updateProjectBoardDto.Name;
                //selectedProjectBoard.Columns = updateProjectBoardDto.Columns;
                //selectedProjectBoard.Sprints = updateProjectBoardDto.SprintDtos?.Select(s => SprintMapper.ToEntity(s)).ToList()!;

                await sprintProjectBoardRepo.UpdateAsync(selectedProjectBoard);
                logger.LogInformation($"UpdateProjectBoardAsync successful: project board {selectedProjectBoard.Name} updated.");
                return TypedResults.Ok();
            }
            catch (Exception ex)
            {
                logger.LogError($"UpdateProjectBoardAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static async Task<IResult> GetAllProjectBoardsFromProjectAsync(
            [FromRoute] string projectPublicId,
            [FromServices] SprintProjectRepository sprintProjectRepo,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            var project = await sprintProjectRepo.GetProjectWithProjectBoardsAsync(projectPublicId);

            if (project is null)
            {
                logger.LogWarning($"GetAllProjectBoardsFromProjectAsync failed: project is null.");
                return TypedResults.BadRequest("Project is null");
            }

            try
            {
                var projecBoardstDto = ProjectMapper.ToDto(project)?.Boards;
                logger.LogInformation($"GetAllProjectBoardsFromProjectAsync successful: project boards for {project.Name} returned.");
                return TypedResults.Ok(projecBoardstDto);
            }
            catch (Exception ex)
            {
                logger.LogError($"GetAllProjectBoardsFromProjectAsync failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }

        public static IResult DeleteProjectBoard(
            [FromRoute] string projectBoardPublicId,
            [FromServices] SprintProjectBoardRepository projectBoardRepository,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger(nameof(ProjectBoardHandler));

            if (string.IsNullOrEmpty(projectBoardPublicId))
            {
                logger.LogWarning($"DeleteProjectBoard failed: projectBoardPublicId is empty or null.");
                return TypedResults.BadRequest("projectBoardPublicId is empty or null");
            }

            var projectBoard = projectBoardRepository.GetByPublicId(projectBoardPublicId);

            if (projectBoard is null)
            {
                logger.LogWarning($"DeleteProjectBoard failed: projectBoard is null.");
                return TypedResults.BadRequest("projectBoard is null");
            }

            try
            {
                projectBoardRepository.Delete(projectBoard);
                logger.LogInformation($"DeleteProjectBoard successful: project board {projectBoard.Name} was deleted.");
                return TypedResults.NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError($"DeleteProjectBoard failed: {ex.Message}.");
                return TypedResults.Problem("An unexpected database error has occured.", ex.Message);
            }
        }
    }
}