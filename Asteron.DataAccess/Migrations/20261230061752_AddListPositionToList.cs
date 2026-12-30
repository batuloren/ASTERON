using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asteron.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddListPositionToList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "List",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "List");
        }
    }
}
