using Microsoft.EntityFrameworkCore;
using PrintPlannerDashboard.Domain.Entites;

namespace SprintPlannerDashboard.Server.Data
{
    public class SprintPlannerDbContext(DbContextOptions<SprintPlannerDbContext> options) : DbContext(options)
    {
        public DbSet<BacklogItem> BacklogItems { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectBoard> ProjectBoards { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<Sprint> Sprints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //// 1. Configure the relationship between ProjectBoard and BacklogItem
            //modelBuilder.Entity<BacklogItem>()
            //    .HasOne(bi => bi.ProjectBoard)
            //    .WithMany(pb => pb.ProductBacklog)
            //    .HasForeignKey(bi => bi.ProjectBoardId)
            //    .OnDelete(DeleteBehavior.Cascade); // Deleting a board deletes its backlog items

            //// 2. Configure the relationship between Sprint and BacklogItem
            //modelBuilder.Entity<BacklogItem>()
            //    .HasOne(bi => bi.Sprint)
            //    .WithMany(s => s.BacklogItems)
            //    .HasForeignKey(bi => bi.SprintId)
            //    .OnDelete(DeleteBehavior.Restrict); // FIX: Stop the cascade loop here!

            //// 3. Configure the relationship between ProjectBoard and Sprint
            //modelBuilder.Entity<Sprint>()
            //    .HasOne(s => s.ProjectBoard)
            //    .WithMany(pb => pb.Sprints)
            //    .HasForeignKey(s => s.ProjectBoardId)
            //    .OnDelete(DeleteBehavior.NoAction); // FIX: Extra protection against cycle paths
        }

    }
}
