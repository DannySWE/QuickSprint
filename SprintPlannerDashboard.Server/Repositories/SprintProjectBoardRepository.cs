using Microsoft.EntityFrameworkCore;
using PrintPlannerDashboard.Domain.Entites;
using SprintPlannerDashboard.Server.Data;

namespace SprintPlannerDashboard.Server.Repositories
{
    public class SprintProjectBoardRepository(SprintPlannerDbContext dbContext):GenericRepository<ProjectBoard>(dbContext)
    {
        public async Task<ProjectBoard> GetByPublicIdAsync(string publicId)
        {
            try
            {
                return await Context.ProjectBoards
                    .Include(p => p.Sprints)
                        .ThenInclude(s => s.BacklogItems)
                    .Include(p => p.ProductBacklog)
                    //.ThenInclude(s => s.BacklogItems)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(p => p.PublicId == publicId) ?? null!;
            }
            catch (Exception ex)
            {
                var databaseErrorMessage = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine(databaseErrorMessage);
                throw;
            }
        }
        public ProjectBoard GetByPublicId(string publicId)
        {
            try
            {
                return Context.ProjectBoards
                    .Include(p => p.Sprints)
                        .ThenInclude(s => s.BacklogItems)
                    .Include(p => p.ProductBacklog)
                    //.ThenInclude(s => s.BacklogItems)
                    .AsSplitQuery()
                    .FirstOrDefault(p => p.PublicId == publicId) ?? null!;
            }
            catch (Exception ex)
            {
                var databaseErrorMessage = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine(databaseErrorMessage);
                throw;
            }
        }
        public async Task<ProjectBoard> GetProjectBoardWithBacklogitemsAndSprintsAsync(string projectBoardPublicId)
        {
            return await Context
                .ProjectBoards
                .Include(p => p.ProductBacklog)
                .Include(p => p.Sprints)
                    .ThenInclude(s => s.BacklogItems)
                .FirstAsync(p => p.PublicId == projectBoardPublicId);
        }

        public async Task<List<ProjectBoard>> GetAllWithNavigationProperties()
        {
            return await Context
                .ProjectBoards
                .Include(pb => pb.ProductBacklog)
                .Include(s => s.Sprints)
                    .ThenInclude(s => s.BacklogItems)
                .ToListAsync();
        }
        
    }
}
