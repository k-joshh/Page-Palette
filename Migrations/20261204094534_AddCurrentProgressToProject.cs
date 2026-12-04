using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Page___Palette.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentProgressToProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentProgress",
                table: "CreativeProjects",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentProgress",
                table: "CreativeProjects");
        }
    }
}
