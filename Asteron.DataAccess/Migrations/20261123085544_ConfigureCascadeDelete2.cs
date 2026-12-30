using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asteron.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureCascadeDelete2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskCardAttachment_TaskCard_taskCardId",
                table: "TaskCardAttachment");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskCardAttachment_TaskCard_taskCardId",
                table: "TaskCardAttachment",
                column: "taskCardId",
                principalTable: "TaskCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskCardAttachment_TaskCard_taskCardId",
                table: "TaskCardAttachment");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskCardAttachment_TaskCard_taskCardId",
                table: "TaskCardAttachment",
                column: "taskCardId",
                principalTable: "TaskCard",
                principalColumn: "Id");
        }
    }
}
