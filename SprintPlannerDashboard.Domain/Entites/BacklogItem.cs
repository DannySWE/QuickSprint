using SprintPlannerDashboard.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PrintPlannerDashboard.Domain.Entites
{
    public class BacklogItem
    {
        [Key]
        public int Id { get; set; }
        public string PublicId { get; set; } = $"BACKLOG-{Guid.NewGuid():N}";
        [Required]
        [StringLength(100)]
        public string Title { get; set; }          // e.g., "Add PayPal Checkout"
        public string Status { get; set; } =  nameof(BacklogItemStatus.Available);
        [Required]
        [StringLength(500)]
        public string Description { get; set; }    // User story format
        public int StoryPoints { get; set; }       // e.g., 5 points
        public int CompletionPercentage { get; set; }

        // Parent relationship
        public int? SprintId { get; set; }
        public virtual Sprint Sprint { get; set; }
        // Parent relationship
        public int ProjectBoardId { get; set; }
        public virtual ProjectBoard ProjectBoard { get; set; }
        public virtual ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
