using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SprintPlannerDashboard.Server.Migrations
{
    /// <inheritdoc />
    public partial class backlogItemEntityUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletionPercentage",
                table: "ProjectTasks");

            migrationBuilder.AddColumn<int>(
                name: "CompletionPercentage",
                table: "BacklogItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletionPercentage",
                table: "BacklogItems");

            migrationBuilder.AddColumn<int>(
                name: "CompletionPercentage",
                table: "ProjectTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
