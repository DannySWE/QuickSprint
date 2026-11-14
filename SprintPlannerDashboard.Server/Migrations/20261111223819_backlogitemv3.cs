using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SprintPlannerDashboard.Server.Migrations
{
    /// <inheritdoc />
    public partial class backlogitemv3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BacklogItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "BacklogItems");
        }
    }
}
